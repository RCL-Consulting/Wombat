using System.Security.Claims;
using AngleSharp.Dom;
using Bunit;
using Bunit.TestDoubles;
using FluentAssertions;
using MediatR;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Wombat.Application.Common;
using Wombat.Application.Features.Activities.Commands.SaveActivityTypeDraft;
using Wombat.Application.Features.Activities.Dtos;
using Wombat.Application.Features.Activities.Queries.GetActivityTypeEditor;
using Wombat.Application.Features.Activities.Queries.ListActivityTypesAdmin;
using Wombat.Application.Features.Activities.Services;
using Wombat.Domain.Activities;
using Wombat.Domain.Identity;
using Wombat.Web.Components.Pages.Admin.ActivityTypes;
using Wombat.Web.Components.Shared;
using Wombat.Web.Services;
using Wombat.Web.Tests.Activities;

namespace Wombat.Web.Tests.Admin;

/// <summary>
/// New from an existing type (flow 21, T420, lane D; Q9, Q18, Q21, T15–T17, S12; boards R3-F01, F05–F11, F13, R2-F02–F04,
/// F11b, F12): the list's dialog, the copy's page at <c>/new?from=‹id›</c>, and Copy to a new type in a type's header.
/// </summary>
public sealed class ActivityTypeCopyPageTests : TestContext
{
    private const string Kgk = "Kgosi Kgari Teaching Hospital";

    // ---- the list's dialog ----

    [Fact]
    public void TheListsHeader_OffersNewFromAnExistingType_BesideNewActivityType()
    {
        SignIn(WombatRoles.InstitutionalAdmin);
        var cut = RenderList(Rows());

        var actions = cut.Find(".header-container .actions-cell");
        actions.Children[0].TextContent.Trim().Should().Be("New activity type");
        var trigger = cut.Find("#copy-from-trigger");
        trigger.TextContent.Should().Be("New from an existing type…");
        trigger.ClassList.Should().Contain(["btn", "btn-outline"]);
        trigger.GetAttribute("aria-haspopup").Should().Be("dialog");
        trigger.HasAttribute("aria-disabled").Should().BeFalse();
    }

    [Fact]
    public void TheDialog_OffersOnlyPublishedTypesNoReleaseWrites_ByOwner_TheCallersFirst()
    {
        SignIn(WombatRoles.InstitutionalAdmin);
        var cut = RenderList(Rows());

        var select = cut.Find("select#copy-which");
        select.GetAttribute("aria-required").Should().Be("true");
        select.GetAttribute("aria-describedby").Should().Be("copy-which-help");
        select.QuerySelector("option")!.TextContent.Should().Be("Choose a type");
        var groups = select.QuerySelectorAll("optgroup").ToList();
        groups.Select(group => group.GetAttribute("label")).Should().Equal(Kgk, "CPSA", "DEMO-C");
        groups[0].QuerySelectorAll("option").Select(Text).Should().Equal("KGK Teaching Session Log");
        groups[1].QuerySelectorAll("option").Select(Text).Should().Equal("Case-Based Discussion (Paediatrics)", "DOPS (Paediatrics)", "Mini-CEX (Paediatrics)");
        groups[2].QuerySelectorAll("option").Select(Text).Should().Equal("ACAT", "Mini-CEX");
        cut.Markup.Should().NotContain("KGK QI Project</option>", "an unpublished type is not offered");
        cut.Markup.Should().NotContain("Multi-Source Feedback (Paediatrics)</option>", "a type a release writes is not offered");
        cut.Find("#copy-which-help").TextContent.Should().Be("The published types you can read. A type a Wombat release writes is not offered.");
        cut.Find("dialog h2").TextContent.Should().Be("New from an existing type");
        cut.Find("dialog h2 + p").TextContent.Should().Be(
            "Its published version is copied into a new draft in Kgosi Kgari Teaching Hospital: the form, the workflow and the credit rules. Nothing is saved until you press Save draft.");
    }

    [Fact]
    public void ACollegeAdminsDialog_NamesTheCollege_WithThe()
    {
        SignIn(WombatRoles.CollegeAdmin);
        var cut = RenderList(Rows() with { CallerCollegeName = "College of Paediatricians of South Africa" });

        cut.Find("dialog h2 + p").TextContent.Should().StartWith(
            "Its published version is copied into a new draft in the College of Paediatricians of South Africa: ");
        cut.Find(".page-subtitle").TextContent.Should().Be(
            "The forms registrars file and assessors complete. You can change the types the College of Paediatricians of South Africa sets; the others you can read.");
    }

    [Fact]
    public async Task Copy_WithNoTypeChosen_IsRefusedUnderTheField_TheDialogOpen()
    {
        SignIn(WombatRoles.InstitutionalAdmin);
        var cut = RenderList(Rows());

        await cut.InvokeAsync(() => cut.FindAll("dialog .btn-primary").Single().Click());

        var select = cut.Find("#copy-which");
        select.GetAttribute("aria-invalid").Should().Be("true");
        select.GetAttribute("aria-describedby").Should().Be("copy-which-refusal copy-which-help");
        cut.Find("#copy-which-refusal").TextContent.Should().Be("Choose a type to copy.");
        Services.GetRequiredService<NavigationManager>().Uri.Should().NotContain("from=");
        JSInterop.Invocations.Should().NotContain(call => call.Identifier == "wombatDialog.close", "the dialog stays open");
        JSInterop.Invocations.Last(call => call.Identifier == "wombat.focusById").Arguments[0].Should().Be("copy-which");
    }

    [Fact]
    public async Task Copy_WithATypeChosen_GoesToTheNewDraftsAddress()
    {
        SignIn(WombatRoles.InstitutionalAdmin);
        var cut = RenderList(Rows());

        cut.Find("#copy-which").Change("23");
        await cut.InvokeAsync(() => cut.FindAll("dialog .btn-primary").Single().Click());

        Services.GetRequiredService<NavigationManager>().Uri.Should().EndWith("/admin/activity-types/new?from=23");
    }

    [Fact]
    public void NothingToCopy_TheTriggerIsUnavailable_WithItsReason()
    {
        SignIn(WombatRoles.InstitutionalAdmin);
        var cut = RenderList(new ActivityTypeAdminListDto(
            [Row(40, "kgk_qi_project", "KGK QI Project", ActivityScope.Institution, Kgk, canWrite: true, version: 0)], CanCreate: true));

        var trigger = cut.Find("#copy-from-trigger");
        trigger.GetAttribute("aria-disabled").Should().Be("true");
        trigger.GetAttribute("aria-describedby").Should().Be("copy-from-reason");
        cut.Find("#copy-from-reason").TextContent.Should().Be("Nothing is published that you can copy.");
        cut.FindAll("dialog").Should().BeEmpty();
    }

    [Fact]
    public void ACallerWhoMayNotCreate_IsOfferedNeither()
    {
        SignIn(WombatRoles.InstitutionalAdmin);
        var cut = RenderList(Rows() with { CanCreate = false });

        cut.FindAll("#copy-from-trigger").Should().BeEmpty();
    }

    // ---- the copy's page ----

    [Fact]
    public void TheCopy_OpensOnDetails_WithItsNotice_ItsName_AndThisToolIsAsked()
    {
        SignIn(WombatRoles.InstitutionalAdmin);
        var sender = new CopySender(Copy());
        var cut = RenderCopy(sender, 23);

        sender.Reads.Single().CopyFromId.Should().Be(23);
        sender.Reads.Single().ActivityTypeId.Should().BeNull();
        cut.Find("h1").TextContent.Should().Be("New activity type");
        cut.Find("#activity-type-copy").TextContent.Trim().Should().Be("A copy of KGK Teaching Session Log, version 1. Nothing is saved until you press Save draft.");
        cut.Find("#activity-type-copy").GetAttribute("role").Should().BeNullOrEmpty("standing text");
        BuilderKit.TabNamed(cut, "Details").GetAttribute("aria-selected").Should().Be("true");
        cut.Find("#type-key").GetAttribute("value").Should().BeNullOrEmpty();
        cut.Find("#type-name").GetAttribute("value").Should().Be("KGK Teaching Session Log (copy)");

        var tool = cut.Find("#type-wba-tool");
        tool.GetAttribute("aria-required").Should().Be("true");
        tool.QuerySelectorAll("option").Select(Text).Should().Equal("Choose what this type is", "Not a WBA instrument", "Mini-CEX");
        tool.QuerySelector("option[selected]")?.TextContent.Should().Be("Choose what this type is");
        cut.Find("#type-wba-tool-help").TextContent.Should().Be(
            "Not copied: choose what this type is. KGK Teaching Session Log is not a WBA instrument. " + ActivityTypeEditWords.ToolHelp);
        cut.Find("#type-wba-tool-help").TextContent.Should().NotContain("(T179)");
        cut.FindAll("#copy-to-new-type").Should().BeEmpty("a new type offers no copy of itself");
    }

    [Fact]
    public void ThisToolIs_LeftUnchosen_IsRefusedAtItsSelect_NothingSent()
    {
        SignIn(WombatRoles.InstitutionalAdmin);
        var sender = new CopySender(Copy());
        var cut = RenderCopy(sender, 23);
        cut.Find("#type-key").Change("kgk_case_presentation_log");

        BuilderKit.Button(cut, "Save draft").Click();

        sender.Saves.Should().BeEmpty();
        cut.Find("#refusal-summary").TextContent.Should().Contain("Details: Choose what this type is.");
        var tool = cut.Find("#type-wba-tool");
        tool.GetAttribute("aria-invalid").Should().Be("true");
        tool.GetAttribute("aria-describedby").Should().Be("type-wba-tool-refusal type-wba-tool-help");
        cut.Find("#type-wba-tool-refusal").TextContent.Should().Be("Choose what this type is.");
        BuilderKit.TabNamed(cut, "Details").TextContent.Should().Contain("1");
    }

    [Fact]
    public void NotAWbaInstrument_Chosen_SavesWithNoInstrument_AndTheCopysDraft()
    {
        SignIn(WombatRoles.InstitutionalAdmin);
        var sender = new CopySender(Copy());
        var cut = RenderCopy(sender, 23);
        cut.Find("#type-key").Change("kgk_case_presentation_log");
        cut.Find("#type-name").Change("KGK Case Presentation Log");
        cut.Find("#type-wba-tool").Change(string.Empty);

        BuilderKit.Button(cut, "Save draft").Click();

        var save = sender.Saves.Single();
        save.ActivityTypeId.Should().BeNull("the first save creates the type");
        save.Key.Should().Be("kgk_case_presentation_log");
        save.Name.Should().Be("KGK Case Presentation Log");
        save.WbaToolKey.Should().BeNull();
        save.DraftSchemaJson.Should().Contain("supervisor_user_id");
    }

    [Fact]
    public void ASourceTheChooserWouldNotOffer_IsUnavailable()
    {
        SignIn(WombatRoles.InstitutionalAdmin);
        var cut = RenderCopy(new CopySender(null), 30);

        cut.Find("h1").TextContent.Should().Be("Activity type unavailable");
        cut.FindAll(".tab-bar").Should().BeEmpty();
    }

    [Fact]
    public void AChangedFrom_ReadsThePageAgain()
    {
        SignIn(WombatRoles.InstitutionalAdmin);
        var sender = new CopySender(Copy());
        var cut = RenderCopy(sender, 23);

        Services.GetRequiredService<NavigationManager>().NavigateTo("/admin/activity-types/new?from=11");
        cut.SetParametersAndRender(parameters => parameters.Add(page => page.ActivityTypeId, null));

        cut.WaitForAssertion(() => sender.Reads.Select(read => read.CopyFromId).Should().Equal(23, 11));
    }

    [Fact]
    public void ACopysFirstSave_ReadsItsNewTypeOnce_AndKeepsDetails()
    {
        // T420's render sweep: a copy's first save arrives at /‹id›?created. The navigation sets the parameters twice:
        // the query's supplier (?from gone, the id not yet set), then the router. The first read a blank new type beside
        // the router's read of the saved one; whichever ended last decided the page, on Form one first save in two (seen
        // at 1280 on the scratch database). bUnit's NavigateTo is the query supplier's pass; the two SetParameters are
        // the router's, the second while the first read is still out.
        SignIn(WombatRoles.InstitutionalAdmin);
        var sender = new CopySender(Copy());
        var cut = RenderCopy(sender, 23);
        var gate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        sender.Gate = gate.Task;
        sender.Saved = BuilderKit.Kgk() with { Id = 27, Name = "KGK Teaching Session Log (copy)" };

        Services.GetRequiredService<NavigationManager>().NavigateTo("/admin/activity-types/27?created");
        cut.SetParametersAndRender(parameters => parameters.Add(page => page.ActivityTypeId, 27));
        cut.SetParametersAndRender(parameters => parameters.Add(page => page.ActivityTypeId, 27));
        gate.SetResult();

        cut.WaitForAssertion(() => cut.Find("[role=tab][aria-selected=true]").TextContent.Should().StartWith("Details"));
        cut.Markup.Should().Contain("Draft saved.");
        sender.Reads.Select(read => (read.ActivityTypeId, read.CopyFromId)).Should().Equal(
            [(null, 23), (27, null)], "one read an address: never a blank new type's between them");
    }

    // ---- Copy to a new type ----

    [Fact]
    public void APublishedType_OffersCopyToANewType_AReadersToo()
    {
        SignIn(WombatRoles.InstitutionalAdmin);
        var cut = BuilderKit.Render(this, new BuilderSender(BuilderKit.Kgk(hasDraft: false, publishedVersion: 1, canWrite: false)));

        var link = cut.Find("#copy-to-new-type");
        link.TagName.Should().Be("A");
        link.ClassList.Should().Contain(["btn", "btn-outline"]);
        link.TextContent.Should().Be("Copy to a new type");
        link.GetAttribute("href").Should().Be("/admin/activity-types/new?from=23");
        link.HasAttribute("aria-haspopup").Should().BeFalse("nothing is unsaved: it goes straight there");
        cut.FindAll(".header-container .actions-cell .btn").Should().ContainSingle("a reader's one header action");
    }

    [Fact]
    public void CopyToANewType_ArrivesWithTheFocusOnTheHeading()
    {
        // T420's render sweep: from /23 to /new?from=23 the page is the same component, so the router's FocusOnNavigate
        // (which focuses the h1 only when the page's type changes) did nothing, and the pressed link went: the focus fell
        // to the body. The page now focuses its heading after such an arrival.
        SignIn(WombatRoles.InstitutionalAdmin);
        var sender = new CopySender(Copy());
        sender.Saved = BuilderKit.Kgk(hasDraft: false, publishedVersion: 1);
        Services.AddSingleton<IScopedSender>(sender);
        Services.AddSingleton<IActivityReferenceDataService>(new StubActivityReferenceDataService());
        var navigation = Services.GetRequiredService<NavigationManager>();
        navigation.NavigateTo("/admin/activity-types/23");
        var cut = RenderComponent<ActivityTypeEdit>(parameters => parameters.Add(page => page.ActivityTypeId, 23));
        cut.WaitForState(() => cut.FindAll(".tab-bar").Count > 0);
        var before = JSInterop.Invocations.Count(call => call.Identifier == PageFocus.FocusHeadingIdentifier);

        navigation.NavigateTo("/admin/activity-types/new?from=23");
        cut.SetParametersAndRender(parameters => parameters.Add(page => page.ActivityTypeId, null));

        cut.WaitForAssertion(() => cut.Find("h1").TextContent.Should().Be("New activity type"));
        cut.WaitForAssertion(() => JSInterop.Invocations.Count(call => call.Identifier == PageFocus.FocusHeadingIdentifier).Should().Be(before + 1));
    }

    [Fact]
    public void AnUnpublishedType_OrASystemManagedOne_OffersNoCopy()
    {
        SignIn(WombatRoles.InstitutionalAdmin);
        var draftOnly = BuilderKit.Render(this, new BuilderSender(BuilderKit.Kgk()));
        draftOnly.FindAll("#copy-to-new-type").Should().BeEmpty();

        var msf = new ActivityTypeCopyPageTests();
        msf.SignIn(WombatRoles.CollegeAdmin);
        var msfCut = BuilderKit.Render(msf, new BuilderSender(BuilderKit.Kgk(hasDraft: false, publishedVersion: 1, canWrite: false) with
        {
            SystemManaged = true,
            CanEditWording = true,
            WrittenBy = "the MSF release"
        }));
        msfCut.FindAll("#copy-to-new-type").Should().BeEmpty("R2-F11b: a type a release writes is never copied");
        msf.Dispose();
    }

    [Fact]
    public void WithUnsavedEdits_CopyToANewType_AsksFirst()
    {
        SignIn(WombatRoles.InstitutionalAdmin);
        var cut = BuilderKit.Render(this, new BuilderSender(BuilderKit.Kgk(hasDraft: false, publishedVersion: 1)));
        BuilderKit.Tab(cut, "Details");
        cut.Find("#type-name").Change("Renamed");

        var link = cut.Find("#copy-to-new-type");
        link.GetAttribute("aria-haspopup").Should().Be("dialog");
        link.Click();

        JSInterop.Invocations.Should().Contain(call => call.Identifier == "wombatDialog.showModal");
        Services.GetRequiredService<NavigationManager>().Uri.Should().NotContain("from=");
        cut.Markup.Should().Contain("Copy KGK Teaching Session Log without your edits?");
    }

    // ---- helpers ----

    private void SignIn(string role)
    {
        var auth = this.AddTestAuthorization();
        auth.SetAuthorized("caller@test");
        auth.SetRoles(role);
        auth.SetClaims(new Claim(ClaimTypes.NameIdentifier, "prof-mbatha"));
        JSInterop.Mode = JSRuntimeMode.Loose;
    }

    private IRenderedComponent<ActivityTypesList> RenderList(ActivityTypeAdminListDto list)
    {
        Services.AddSingleton<IScopedSender>(new ListSender(list));
        var cut = RenderComponent<ActivityTypesList>();
        cut.WaitForState(() => cut.FindAll("p.loading-line").Count == 0);
        return cut;
    }

    private IRenderedComponent<ActivityTypeEdit> RenderCopy(CopySender sender, int from)
    {
        Services.AddSingleton<IScopedSender>(sender);
        Services.AddSingleton<IActivityReferenceDataService>(new StubActivityReferenceDataService());
        Services.GetRequiredService<NavigationManager>().NavigateTo($"/admin/activity-types/new?from={from}");
        var cut = RenderComponent<ActivityTypeEdit>(parameters => parameters.Add(page => page.ActivityTypeId, null));
        cut.WaitForState(() => cut.FindAll(".tab-bar, .state-panel-copy").Count > 0);
        return cut;
    }

    /// <summary>KGK Teaching Session Log's copy as the editor query gives it to Prof Mbatha (R3-F05).</summary>
    private static ActivityTypeEditorDto Copy() => BuilderKit.New(BuilderKit.InstitutionScopes) with
    {
        Name = "KGK Teaching Session Log (copy)",
        CopiedFrom = new ActivityTypeCopySourceDto(23, "KGK Teaching Session Log", Kgk, null) { Version = 1 }
    };

    private static ActivityTypeAdminListDto Rows() => new(
    [
        Row(23, "kgk_teaching_log", "KGK Teaching Session Log", ActivityScope.Institution, Kgk, canWrite: true),
        Row(40, "kgk_qi_project", "KGK QI Project", ActivityScope.Institution, Kgk, canWrite: true, version: 0),
        Row(11, "mini_cex_cpsa", "Mini-CEX (Paediatrics)", ActivityScope.Speciality, "Paediatrics", canWrite: false, owner: "CPSA"),
        Row(12, "dops_cpsa", "DOPS (Paediatrics)", ActivityScope.Speciality, "Paediatrics", canWrite: false, owner: "CPSA"),
        Row(13, "cbd_cpsa", "Case-Based Discussion (Paediatrics)", ActivityScope.Speciality, "Paediatrics", canWrite: false, owner: "CPSA"),
        Row(30, "msf_cpsa", "Multi-Source Feedback (Paediatrics)", ActivityScope.Speciality, "Paediatrics", canWrite: false, owner: "CPSA", systemManaged: true),
        Row(1, "acat", "ACAT", ActivityScope.Speciality, "General Medicine", canWrite: false, owner: "DEMO-C"),
        Row(2, "mini_cex", "Mini-CEX", ActivityScope.Speciality, "General Medicine", canWrite: false, owner: "DEMO-C")
    ], CanCreate: true);

    private static ActivityTypeAdminListItemDto Row(
        int id, string key, string name, ActivityScope scope, string target, bool canWrite, string? owner = null, int version = 1,
        bool systemManaged = false)
        => new(id, key, name, null, scope, 7, version, true, false, null, canWrite, target)
        {
            Owner = owner is null
                ? new ActivityTypeOwnerDto(ActivityTypeOwnerKind.Institution, target)
                : new ActivityTypeOwnerDto(ActivityTypeOwnerKind.College, owner),
            SystemManaged = systemManaged,
            WrittenBy = systemManaged ? "the MSF release" : null
        };

    private static string Text(IElement element) => element.TextContent.Trim();

    private sealed class ListSender(ActivityTypeAdminListDto list) : IScopedSender
    {
        public Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
            => request is ListActivityTypesAdminQuery
                ? Task.FromResult((TResponse)(object)list)
                : throw new NotSupportedException($"Unhandled request: {request.GetType().Name}");

        public Task Send(IRequest request, CancellationToken cancellationToken = default) => throw new NotSupportedException();
    }

    /// <summary>The builder's sender, recording each editor read (the copy's <c>CopyFromId</c>).</summary>
    private sealed class CopySender(ActivityTypeEditorDto? editor) : IScopedSender
    {
        private readonly BuilderSender _inner = new(editor);

        public List<GetActivityTypeEditorQuery> Reads { get; } = [];

        public List<SaveActivityTypeDraftCommand> Saves => _inner.Saves;

        /// <summary>While set, a read waits for it: a read still out when the page's parameters are set again.</summary>
        public Task? Gate { get; set; }

        /// <summary>Once set, what a read of a saved type's id returns: the copy after its first save.</summary>
        public ActivityTypeEditorDto? Saved { get; set; }

        public async Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
        {
            if (request is GetActivityTypeEditorQuery read)
            {
                Reads.Add(read);
                if (Gate is { } gate)
                {
                    await gate;
                }

                if (read.ActivityTypeId is not null && Saved is { } saved)
                {
                    return (TResponse)(object)saved;
                }
            }

            return await _inner.Send(request, cancellationToken);
        }

        public Task Send(IRequest request, CancellationToken cancellationToken = default) => _inner.Send(request, cancellationToken);
    }
}
