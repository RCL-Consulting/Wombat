using System.Reflection;
using Bunit;
using Bunit.TestDoubles;
using FluentAssertions;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.Extensions.DependencyInjection;
using Wombat.Web.Components;
using Wombat.Web.Navigation;

namespace Wombat.Web.Tests.Navigation;

/// <summary>
/// T408: a malformed value in a page's address (<c>?page=abc</c>, <c>?from=1.5</c>, <c>?filed=yes</c>) answered 500.
/// Blazor converts a <c>[SupplyParameterFromQuery]</c> value to the property's type itself and throws on one it cannot
/// parse, so the render throws. Every such property is a string now, read through <see cref="QueryValue" />, which reads a
/// value that does not parse as absent.
/// </summary>
public sealed class QueryParameterTypeTests : TestContext
{
    [Fact]
    public void EveryPageTakesItsAddressValuesAsStrings()
    {
        var typed = typeof(App).Assembly.GetTypes()
            .SelectMany(type => type.GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly))
            .Where(property => property.GetCustomAttribute<SupplyParameterFromQueryAttribute>() is not null)
            .ToList();

        typed.Should().NotBeEmpty("guard: the pages that read their address are found");
        typed.Where(property => property.PropertyType != typeof(string))
            .Select(property => $"{property.DeclaringType!.Name}.{property.Name} ({property.PropertyType.Name})")
            .Should().BeEmpty("a typed query parameter throws on a value it cannot parse, and the page answers 500 (T408)");
    }

    [Fact]
    public void ATypedQueryParameter_ThrowsOnAMalformedValue_WhichIsWhyNoPageHasOne()
    {
        // The defect, reproduced: the framework's own conversion, not the page's code, throws.
        Services.GetRequiredService<FakeNavigationManager>().NavigateTo("/typed?n=abc");

        var render = () => RenderComponent<TypedPage>();

        render.Should().Throw<InvalidOperationException>().WithMessage("*abc*");
    }

    [Fact]
    public void AStringQueryParameter_ReadThroughQueryValue_IgnoresAMalformedValue()
    {
        Services.GetRequiredService<FakeNavigationManager>().NavigateTo("/typed?n=abc");

        var cut = RenderComponent<StringPage>();

        cut.Markup.Should().Be("none");
    }

    [Theory]
    [InlineData("12", 12)]
    [InlineData("-3", -3)]
    [InlineData("abc", null)]
    [InlineData("1.5", null)]
    [InlineData("99999999999", null)]
    [InlineData(" 7", null)]
    [InlineData("", null)]
    [InlineData(null, null)]
    public void QueryValue_Int_ReadsInvariantWholeNumbers_ElseNull(string? value, int? expected)
        => QueryValue.Int(value).Should().Be(expected);

    [Theory]
    [InlineData("true", true)]
    [InlineData("False", false)]
    [InlineData("yes", null)]
    [InlineData(null, null)]
    public void QueryValue_Bool_ReadsTrueOrFalse_ElseNull(string? value, bool? expected)
        => QueryValue.Bool(value).Should().Be(expected);

    [Fact]
    public void QueryValue_Guid_ReadsAnId_ElseNull()
    {
        var id = Guid.NewGuid();
        QueryValue.Guid(id.ToString()).Should().Be(id);
        QueryValue.Guid("not-an-id").Should().BeNull();
    }

    private sealed class TypedPage : ComponentBase
    {
        [SupplyParameterFromQuery(Name = "n")] public int? N { get; set; }

        protected override void BuildRenderTree(RenderTreeBuilder builder) => builder.AddContent(0, N?.ToString() ?? "none");
    }

    private sealed class StringPage : ComponentBase
    {
        [SupplyParameterFromQuery(Name = "n")] public string? NText { get; set; }

        protected override void BuildRenderTree(RenderTreeBuilder builder)
            => builder.AddContent(0, QueryValue.Int(NText)?.ToString() ?? "none");
    }
}
