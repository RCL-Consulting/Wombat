using System.Text.Json;
using FluentAssertions;
using Wombat.Application.Features.Activities.Dtos;
using Wombat.Domain.Activities.Schema;
using Wombat.Infrastructure.Activities;

namespace Wombat.Infrastructure.Tests.Activities;

/// <summary>
/// T421 on the seed corpus: every seed's <c>show_if</c> names a canonical operator (so the closed set reseeds nothing),
/// and <c>procedure_log</c>'s <c>complication_details</c>, the one seeded condition, behaves as it did before; its value is
/// dropped at the save while it is hidden (T425).
/// </summary>
public sealed class SeedShowIfTests
{
    [Fact]
    public void EverySeedsShowIf_NamesACanonicalOperator()
    {
        var operators = new List<(string Seed, string Operator)>();
        foreach (var directory in Directory.EnumerateDirectories(SeedsFolder()))
        {
            var path = Path.Combine(directory, "schema.json");
            if (!File.Exists(path))
            {
                continue;
            }

            using var document = JsonDocument.Parse(File.ReadAllText(path));
            Collect(document.RootElement, Path.GetFileName(directory), operators);
        }

        operators.Should().NotBeEmpty("procedure_log declares one");
        operators.Should().OnlyContain(entry => ShowIf.OperatorNames.Contains(entry.Operator));
    }

    [Theory]
    [InlineData("""{ "complication": "none" }""", false)]
    [InlineData("""{ "complication": "minor" }""", true)]
    [InlineData("""{ "complication": "major" }""", true)]
    [InlineData("{}", true)]
    public void ProcedureLogsComplicationDetails_ShowsUnlessTheComplicationIsNone(string data, bool shows)
    {
        var schema = FormSchemaParser.Parse(File.ReadAllText(Path.Combine(SeedsFolder(), "procedure_log", "schema.json")));
        var details = schema.Sections.SelectMany(section => section.Fields).Single(field => field.Key == "complication_details");

        details.ShowIf.Should().Be(new VisibilityCondition("complication", VisibilityOperator.NotEqualTo, "none"));

        using var stored = JsonDocument.Parse(data);
        ShowIf.Holds(details.ShowIf, stored.RootElement).Should().Be(shows);

        // The server asks the same evaluator: a hidden field is not validated, even when a move insists on it.
        var errors = new SchemaValidator().Validate(schema, data, SchemaValidationMode.Draft, ["complication_details"]);
        errors.Any(error => error.FieldKey == "complication_details").Should().Be(shows);
    }

    [Theory]
    [InlineData("none", false)]
    [InlineData("minor", true)]
    public void ProcedureLogsComplicationDetails_IsDroppedAtTheSave_WhenNoComplicationHidesIt(string complication, bool kept)
    {
        // T425 on the seed: the data a save stores (ShowIf.WithoutHidden) holds the details only while they show.
        var schema = FormSchemaParser.Parse(File.ReadAllText(Path.Combine(SeedsFolder(), "procedure_log", "schema.json")));
        var data = JsonSerializer.Serialize(new Dictionary<string, string>
        {
            ["complication"] = complication,
            ["complication_details"] = "Bleeding at the site"
        });

        using var stored = JsonDocument.Parse(ShowIf.WithoutHidden(schema, data));

        stored.RootElement.TryGetProperty("complication_details", out _).Should().Be(kept);
        stored.RootElement.GetProperty("complication").GetString().Should().Be(complication);
    }

    private static void Collect(JsonElement element, string seed, List<(string Seed, string Operator)> operators)
    {
        switch (element.ValueKind)
        {
            case JsonValueKind.Object:
                foreach (var property in element.EnumerateObject())
                {
                    if (property.Name == "show_if" && property.Value.TryGetProperty("operator", out var @operator))
                    {
                        operators.Add((seed, @operator.GetString()!));
                    }

                    Collect(property.Value, seed, operators);
                }

                break;
            case JsonValueKind.Array:
                foreach (var item in element.EnumerateArray())
                {
                    Collect(item, seed, operators);
                }

                break;
        }
    }

    private static string SeedsFolder() => Path.Combine(AppContext.BaseDirectory, "Activities", "Seeds");
}
