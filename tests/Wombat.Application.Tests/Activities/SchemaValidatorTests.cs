using FluentAssertions;
using Wombat.Application.Features.Activities.Dtos;
using Wombat.Domain.Activities.Schema;
using Wombat.Infrastructure.Activities;

namespace Wombat.Application.Tests.Activities;

public sealed class SchemaValidatorTests
{
    private readonly SchemaValidator _validator = new();

    [Fact]
    public void Validate_WhenRequiredFieldMissingOnSubmit_ReturnsRequiredError()
    {
        var schema = FormSchemaParser.Parse("""
            {
              "version": 1,
              "sections": [
                {
                  "key": "details",
                  "title": "Details",
                  "fields": [
                    { "key": "title", "type": "text", "label": "Title", "required": true }
                  ]
                }
              ]
            }
            """);

        var errors = _validator.Validate(schema, "{}", SchemaValidationMode.Submit);

        errors.Should().ContainSingle(error => error.FieldKey == "title" && error.Rule == "required");
    }

    [Fact]
    public void Validate_WhenNumericValueViolatesMinMax_ReturnsRangeErrors()
    {
        var schema = FormSchemaParser.Parse("""
            {
              "version": 1,
              "sections": [
                {
                  "key": "details",
                  "title": "Details",
                  "fields": [
                    {
                      "key": "score",
                      "type": "number",
                      "label": "Score",
                      "required": true,
                      "validation": { "min": 1, "max": 5 }
                    }
                  ]
                }
              ]
            }
            """);

        var lowErrors = _validator.Validate(schema, """{ "score": 0 }""", SchemaValidationMode.Submit);
        var highErrors = _validator.Validate(schema, """{ "score": 6 }""", SchemaValidationMode.Submit);

        lowErrors.Should().ContainSingle(error => error.FieldKey == "score" && error.Rule == "min");
        highErrors.Should().ContainSingle(error => error.FieldKey == "score" && error.Rule == "max");
    }

    [Fact]
    public void Validate_WhenFieldIsHidden_DoesNotTreatItAsRequired()
    {
        var schema = FormSchemaParser.Parse("""
            {
              "version": 1,
              "sections": [
                {
                  "key": "details",
                  "title": "Details",
                  "fields": [
                    { "key": "kind", "type": "choice", "label": "Kind", "required": true, "options": ["basic", "advanced"] },
                    {
                      "key": "details",
                      "type": "text",
                      "label": "Details",
                      "required": true,
                      "show_if": { "field": "kind", "operator": "equals", "value": "advanced" }
                    }
                  ]
                }
              ]
            }
            """);

        var errors = _validator.Validate(schema, """{ "kind": "basic" }""", SchemaValidationMode.Submit);

        errors.Should().BeEmpty();
    }

    [Fact]
    public void Validate_WhenScaleValueFallsOutsideDeclaredScale_ReturnsScaleError()
    {
        var schema = FormSchemaParser.Parse("""
            {
              "version": 1,
              "sections": [
                {
                  "key": "details",
                  "title": "Details",
                  "fields": [
                    {
                      "key": "entrustment",
                      "type": "scale",
                      "label": "Entrustment",
                      "required": true,
                      "options": ["1", "2", "3", "4", "5"]
                    }
                  ]
                }
              ]
            }
            """);

        var errors = _validator.Validate(schema, """{ "entrustment": 7 }""", SchemaValidationMode.Submit);

        errors.Should().ContainSingle(error => error.FieldKey == "entrustment" && error.Rule == "scale");
    }

    /// <summary>
    /// T191: a labelled option stores its value, so the value is what validates. The label is words for the reader; an
    /// activity that stored "PICU" instead of <c>picu</c> would miss every <c>show_if</c> and every export grouping.
    /// </summary>
    [Fact]
    public void Validate_ALabelledOption_AcceptsItsValue_AndRefusesItsLabel()
    {
        var schema = FormSchemaParser.Parse("""
            {
              "version": 1,
              "sections": [
                {
                  "key": "details",
                  "title": "Details",
                  "fields": [
                    {
                      "key": "setting", "type": "choice", "label": "Setting", "required": true,
                      "options": [ { "value": "picu", "label": "PICU" }, "ward" ]
                    },
                    {
                      "key": "documents", "type": "multichoice", "label": "Documents",
                      "options": [ { "value": "admission_notes", "label": "Admission notes" } ]
                    },
                    {
                      "key": "level", "type": "scale", "label": "Level",
                      "options": [ { "value": "1", "label": "Observe only" }, "2" ]
                    }
                  ]
                }
              ]
            }
            """);

        _validator.Validate(
                schema,
                """{ "setting": "picu", "documents": ["admission_notes"], "level": 1 }""",
                SchemaValidationMode.Submit)
            .Should().BeEmpty();

        _validator.Validate(
                schema,
                """{ "setting": "PICU", "documents": ["Admission notes"], "level": 3 }""",
                SchemaValidationMode.Submit)
            .Select(error => (error.FieldKey, error.Rule))
            .Should().BeEquivalentTo([("setting", "options"), ("documents", "options"), ("level", "scale")]);
    }

    /// <summary>
    /// T417: each field is held to the JSON type it is stored as. Text that reads as its field's type never reaches here
    /// (the write path retypes it, FormDataTypes); what does is refused, on the field, in words.
    /// </summary>
    [Theory]
    [InlineData("number", "\"6\"", "A numeric value is required.")]
    [InlineData("scale", "\"4\"", "A numeric value is required.")]
    [InlineData("epa", "\"7\"", "An integer value is required.")]
    [InlineData("epa", "7.5", "An integer value is required.")]
    [InlineData("user", "12", "A string value is required.")]
    [InlineData("choice", "1", "A string value is required.")]
    [InlineData("checkbox", "\"true\"", "A boolean value is required.")]
    [InlineData("date", "20260310", "A valid date is required.")]
    [InlineData("multichoice", "\"a\"", "An array value is required.")]
    public void Validate_AValueNotInItsFieldsStoredType_IsRefusedOnTheField(string key, string value, string message)
    {
        var errors = _validator.Validate(TypedSchema, $$"""{ "{{key}}": {{value}} }""", SchemaValidationMode.Draft);

        errors.Should().ContainSingle().Which.Should().Be(new ActivityValidationErrorDto(key, message, "type"));
    }

    [Theory]
    [InlineData("number", "6")]
    [InlineData("number", "6.5")]
    [InlineData("scale", "4")]
    [InlineData("epa", "7")]
    [InlineData("user", "\"assessor-1\"")]
    [InlineData("choice", "\"1\"")]
    [InlineData("checkbox", "true")]
    [InlineData("date", "\"2026-03-10\"")]
    [InlineData("multichoice", "[\"a\"]")]
    public void Validate_AValueInItsFieldsStoredType_IsAccepted(string key, string value)
        => _validator.Validate(TypedSchema, $$"""{ "{{key}}": {{value}} }""", SchemaValidationMode.Draft).Should().BeEmpty();

    private static readonly FormSchema TypedSchema = FormSchemaParser.Parse("""
        {
          "version": 1,
          "sections": [
            {
              "key": "all",
              "title": "All",
              "fields": [
                { "key": "number", "type": "number", "label": "Number" },
                { "key": "scale", "type": "scale", "label": "Scale", "options": ["1", "2", "3", "4", "5"] },
                { "key": "epa", "type": "epa", "label": "EPA" },
                { "key": "user", "type": "user", "label": "Person" },
                { "key": "choice", "type": "choice", "label": "Choice", "options": ["1", "2"] },
                { "key": "checkbox", "type": "checkbox", "label": "Checkbox" },
                { "key": "date", "type": "date", "label": "Date" },
                { "key": "multichoice", "type": "multichoice", "label": "Multi", "options": ["a", "b"] }
              ]
            }
          ]
        }
        """);
}
