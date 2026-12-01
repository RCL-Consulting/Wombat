using Bunit;
using FluentAssertions;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Wombat.Web.Components.Shared;

namespace Wombat.Web.Tests.Shared;

/// <summary>
/// T352 (A7): a page's loading status is on the page from the first render and EMPTY in it, its words after, so a screen
/// reader announces them when they come. Until T352 the Activity inbox's and Home's statuses were born holding their
/// words, in the prerendered HTML and in the first interactive render, and several pairs did not announce them.
/// </summary>
public sealed class LoadingStatusTests : TestContext
{
    private const string Words = "Loading the Activity inbox.";

    /// <summary>
    /// The first render, as the prerender sends it: the static renderer runs no OnAfterRender, so this is the markup the
    /// browser first holds.
    /// </summary>
    [Fact]
    public async Task TheFirstRender_IsAnEmptyStatus_WhileThePageReads()
    {
        await using var renderer = new HtmlRenderer(new ServiceCollection().BuildServiceProvider(), NullLoggerFactory.Instance);

        var html = await renderer.Dispatcher.InvokeAsync(async () =>
        {
            var output = await renderer.RenderComponentAsync<LoadingStatus>(ParameterView.FromDictionary(
                new Dictionary<string, object?> { [nameof(LoadingStatus.Loading)] = true, [nameof(LoadingStatus.Words)] = Words }));
            return output.ToHtmlString();
        });

        html.Should().Be("""<p class="visually-hidden" role="status"></p>""");
    }

    [Fact]
    public void AfterTheFirstRender_ItSaysSo_WhileThePageReads_AndIsEmptyOnceItHasRead()
    {
        var cut = RenderComponent<LoadingStatus>(parameters => parameters
            .Add(status => status.Loading, true)
            .Add(status => status.Words, Words));

        // Drawn empty (the first render, above), then filled once drawn.
        cut.WaitForAssertion(() => cut.Find("p[role=status]").TextContent.Should().Be(Words));

        cut.SetParametersAndRender(parameters => parameters.Add(status => status.Loading, false));
        cut.Find("p[role=status]").TextContent.Should().BeEmpty();
    }

    [Fact]
    public void AReadThatAnswersBeforeTheFirstRender_NeverSaysItWasLoading()
    {
        var cut = RenderComponent<LoadingStatus>(parameters => parameters
            .Add(status => status.Loading, false)
            .Add(status => status.Words, Words));

        cut.Find("p[role=status]").TextContent.Should().BeEmpty();
    }
}
