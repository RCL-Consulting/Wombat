using AngleSharp.Dom;
using Bunit;
using FluentAssertions;
using Wombat.Application.Common;
using Wombat.Domain.Activities;
using Wombat.Domain.Activities.Workflow;
using Wombat.Domain.Identity;
using Wombat.Web.Components.Pages.Admin.ActivityTypes;

namespace Wombat.Web.Tests.Admin;

/// <summary>
/// Flow 21 (T420, lane C; Q1, Q2, Q7, Q8, Q19; T6, T8, T9, T14, T19, T20; A2, A3, A8; N12; boards R3-D01 to D22, R3-G03): the
/// workflow editor on the Workflow tab. The States and Moves tables with their editors in place; Final clearing and
/// restoring a rule; the key rename cascade; the "Fill with" chips and their replace line; From without final states; Add
/// and Delete; one editor open at a time; Step 1.28 played through the editor; the refusals at their places.
/// </summary>
public sealed class WorkflowEditorTests : TestContext
{
    /// <summary>The built default draft (R3-D01): Draft, Submitted (final), Submit by the registrar.</summary>
    private const string DefaultDraft = """
        { "version": 1, "initial_state": "draft",
          "states": [ { "key": "draft", "label": "Draft" }, { "key": "submitted", "label": "Submitted", "terminal": true } ],
          "transitions": [ { "key": "submit", "from": "draft", "to": "submitted", "actor": "subject", "validation": "all" } ] }
        """;

    public WorkflowEditorTests() => BuilderKit.SignIn(this, WombatRoles.InstitutionalAdmin);

    private (IRenderedComponent<ActivityTypeEdit> Cut, BuilderSender Sender) Open(string workflow = DefaultDraft, bool canWrite = true, string? schema = null)
    {
        var sender = new BuilderSender(BuilderKit.Kgk(canWrite: canWrite, draftSchema: schema) with { DraftWorkflowJson = workflow });
        var cut = BuilderKit.Render(this, sender);
        BuilderKit.Tab(cut, "Workflow");
        return (cut, sender);
    }

    private static string Text(IElement element) => string.Join(' ', element.TextContent.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

    private static IReadOnlyList<string> Cells(IElement row) => row.QuerySelectorAll("th, td").Select(Text).ToList();

    [Fact]
    public void TheDefaultDraft_ReadsAsTwoTables_TheDiagram_AndEditAsJsonClosed_R3D01()
    {
        var (cut, _) = Open();

        Text(cut.Find(".workflow-readout > p")).Should().Be("Draft, where a new one starts · Submitted, final");
        cut.Find("#wf-start").GetAttribute("aria-required").Should().Be("true");
        cut.FindAll("#wf-start option").Select(Text).Should().Equal("Choose a state", "Draft", "Submitted");
        cut.Find("#wf-start option[selected]").TextContent.Should().Be("Draft");

        var tables = cut.FindAll(".workflow-readout table");
        tables.Select(table => Text(table.QuerySelector("caption")!)).Should().Equal("States", "Moves");
        tables.Should().OnlyContain(table => table.ClassList.Contains("clinic-table--stack-wide"));
        Cells(tables.ElementAt(0).QuerySelectorAll("tbody tr").ElementAt(0)).Should().Equal("Draftdraft", "Where a new one starts", "The registrar, or whoever filed it (the usual).", "EditDelete");
        Cells(tables.ElementAt(0).QuerySelectorAll("tbody tr").ElementAt(1)).Should().Equal("Submittedsubmitted", "Final", "Nobody: it is final.", "EditDelete");
        Cells(tables.ElementAt(1).QuerySelectorAll("tbody tr").ElementAt(0)).Should().Equal("Submitsubmit", "Draft", "Submitted", "The registrar", "The whole form", "No", "—", "EditDelete");

        BuilderKit.Named(cut, "Edit state Draft").GetAttribute("aria-expanded").Should().Be("false");
        BuilderKit.Named(cut, "Edit state Draft").HasAttribute("aria-controls").Should().BeFalse();
        BuilderKit.Named(cut, "Delete move Submit").Should().NotBeNull();

        var svgs = cut.FindAll("figure.workflow-diagram svg[role=img]");
        svgs.Should().HaveCount(2, "left to right and top to bottom; the stylesheet shows one");
        svgs.Select(svg => svg.GetAttribute("aria-label")).Should().AllBe("Workflow: Draft to Submitted");
        cut.Find("figure.workflow-diagram").ClassList.Should().Contain("wd-fit-2");
        Text(cut.Find("figure.workflow-diagram figcaption")).Should().Be(
            "Drawn by Wombat from the states and moves above, and never saved. The tables are the same workflow in words.");

        cut.Find("#wf-json-toggle").GetAttribute("aria-expanded").Should().Be("false");
        cut.FindAll("#wf-json").Should().BeEmpty();
    }

    [Fact]
    public void Step128_ThroughTheEditor_SavesKgksWorkflow()
    {
        var (cut, sender) = Open();

        // Edit state Submitted: key logged (renamed in Submit and the start), label Logged; Final stays ticked (R3-D02).
        BuilderKit.Named(cut, "Edit state Submitted").Click();
        BuilderKit.FocusedIds(this).Last().Should().Be("se-submitted-key");
        cut.Find("#se-submitted").GetAttribute("aria-labelledby").Should().Be("h4-se-submitted");
        cut.Find("#h4-se-submitted").TextContent.Should().Be("State Submitted");
        cut.FindAll("#se-submitted-who").Should().BeEmpty("a final state has no Who input (T8)");
        cut.Find("#se-submitted-key").Change("logged");
        cut.Find("#se-logged-label").Change("Logged");
        Text(cut.FindAll(".workflow-readout table").ElementAt(1).QuerySelectorAll("tbody tr").ElementAt(0)).Should().Contain("Logged", "T9: Submit's To follows");

        // Add state: "New state", state_1, its editor open, Key focused (R3-D03); then cancelled, Cancelled.
        BuilderKit.Button(cut, "Add state").Click();
        BuilderKit.FocusedIds(this).Last().Should().Be("se-state_1-key");
        cut.Find("#se-state_1-label").GetAttribute("value").Should().Be("New state");
        cut.FindAll("tr.is-editing").Should().HaveCount(2, "one editor open at a time (N12): its row and its editor's");
        cut.Find("#se-state_1-key").Change("cancelled");
        cut.Find("#se-cancelled-label").Change("Cancelled");

        // Edit move Submit: key log; the chip fills Who moves it (R3-D04).
        BuilderKit.Named(cut, "Edit move Submit").Click();
        cut.FindAll("#se-cancelled").Should().BeEmpty("opening a move closed the state's editor");
        cut.Find("#me-submit-key").Change("log");
        cut.Find("#me-log-from").QuerySelectorAll("label").Select(Text).Should().Equal("Draft", "Cancelled");
        Text(cut.Find("#me-log-from-help")).Should().Be("A final state is not offered: nothing moves on from it.");
        BuilderKit.Named(cut, "Fill Who moves it with: The registrar, or whoever filed it").Click();
        BuilderKit.FocusedIds(this).Last().Should().Be("me-log-who");
        cut.Find("#me-log-who").GetAttribute("value").Should().Be("subject|creator");
        Text(cut.Find("#me-log-who-reads")).Should().Be("Reads: The registrar, or whoever filed it. It replaced: subject.");

        // Add move: move_1; cancel, Draft to Cancelled, a chip, formats only (R3-D05).
        BuilderKit.Button(cut, "Add move").Click();
        BuilderKit.FocusedIds(this).Last().Should().Be("me-move_1-key");
        cut.Find("#me-move_1-key").Change("cancel");
        cut.Find("#me-cancel-from-draft").Change(true);
        cut.Find("#me-cancel-to").Change("cancelled");
        BuilderKit.Named(cut, "Fill Who moves it with: The registrar, or whoever filed it").Click();
        cut.Find("#me-cancel-checks-draft").Change(true);

        var moves = cut.FindAll(".workflow-readout table").ElementAt(1).QuerySelectorAll("tbody tr").ToList();
        Cells(moves[1]).Take(7).Should().Equal("Cancelcancel", "Draft", "Cancelled", "The registrar, or whoever filed it", "Formats only", "No", "—");

        BuilderKit.Button(cut, "Save draft").Click();

        var saved = sender.Saves.Should().ContainSingle().Subject.DraftWorkflowJson;
        WorkflowParser.Serialize(WorkflowParser.Parse(saved)).Should().Be(WorkflowParser.Serialize(WorkflowParser.Parse(WorkflowDiagramLayoutTests.Kgk)),
            "the editor writes Step 1.28's workflow");
    }

    [Fact]
    public void Final_ClearsAStatesRule_SaysSo_AndUntickingRestoresIt_A2()
    {
        var (cut, _) = Open(MiniCex(), schema: MiniCexSchema);
        BuilderKit.Named(cut, "Edit state Requested").Click();
        cut.Find("#se-requested-who").GetAttribute("value").Should().Be("field:assessor_user_id");

        cut.Find("#se-requested-final").Change(true);

        cut.FindAll("#se-requested-who").Should().BeEmpty();
        Text(cut.Find("#se-requested-final-cleared")).Should().Be(
            "Final removes its rule, field:assessor_user_id: nobody writes the form in a final state. Untick Final before you save to keep it.");
        cut.Find("#se-requested-final").GetAttribute("aria-describedby").Should().Be("se-requested-final-help se-requested-final-cleared");
        cut.Find("#se-requested-final-cleared").GetAttribute("role").Should().Be("status", "said as Final is ticked (the review)");

        cut.Find("#se-requested-final").Change(false);

        cut.Find("#se-requested-who").GetAttribute("value").Should().Be("field:assessor_user_id");
        cut.FindAll("#se-requested-final-cleared").Should().BeEmpty();
    }

    [Fact]
    public void AStatesWho_ReadsTheUsualWhenBlank_AndNobodyWhenNoMoveLeaves_T8()
    {
        var (cut, _) = Open(MiniCex(), schema: MiniCexSchema);
        var states = cut.FindAll(".workflow-readout table").ElementAt(0).QuerySelectorAll("tbody tr").ToList();
        states.Select(row => Text(row.QuerySelector("td[data-label='Who may write the form in it']")!)).Should().Equal(
            "The registrar, or whoever filed it (the usual).", "The person Assessor names", "Nobody: it is final.",
            "Nobody: no move leaves it.", "Nobody: no move leaves it.");

        BuilderKit.Named(cut, "Edit state Draft").Click();
        Text(cut.Find("#se-draft-who-reads")).Should().Be("The registrar, or whoever filed it (the usual).");
        cut.Find("label[for=se-draft-who]").TextContent.Trim().Should().Be("Who may write the form in this state");
        cut.Find("#se-draft-who").GetAttribute("aria-describedby").Should().Contain("se-draft-who-help");
        Text(cut.Find("#se-draft-who-help")).Should().EndWith("Each section's and field's own rule still applies: a person must meet both.");
    }

    [Fact]
    public void AMovesWhoHelp_EndsAtForBoth_Q19_AndTheChipsAreNamedByTheirGroup_N9()
    {
        var (cut, _) = Open(MiniCex(), schema: MiniCexSchema);
        BuilderKit.Named(cut, "Edit move Cancel").Click();

        Text(cut.Find("#me-cancel-who-help")).Should().NotContain("The workflow's state can narrow it further.");
        var group = cut.Find("[aria-labelledby='me-cancel-who-fill']");
        group.GetAttribute("role").Should().Be("group");
        group.HasAttribute("aria-label").Should().BeFalse();
        Text(cut.Find("#me-cancel-who-fill")).Should().Be("Fill with");
        group.QuerySelectorAll("button").Select(button => button.GetAttribute("aria-label")).Should().Equal(
            "Fill Who moves it with: The registrar, or whoever filed it",
            "Fill Who moves it with: The registrar",
            "Fill Who moves it with: The person Assessor names");

        // R3-D15: Completed (final) is not offered in From; Draft and Requested are ticked.
        cut.Find("#me-cancel-from").QuerySelectorAll("label").Select(Text).Should().Equal("Draft", "Requested", "Declined", "Cancelled");
        cut.FindAll("#me-cancel-from input[checked]").Select(box => box.Id).Should().Equal("me-cancel-from-draft", "me-cancel-from-requested");
    }

    [Fact]
    public void AChip_ReplacesATypedRule_SaysWhatItReplaced_UntilTheNextChange_T6()
    {
        var (cut, _) = Open(WorkflowDiagramLayoutTests.Kgk);
        BuilderKit.Named(cut, "Edit move Cancel").Click();
        cut.Find("#me-cancel-who").Change("subject|field:topic");

        BuilderKit.Named(cut, "Fill Who moves it with: The registrar, or whoever filed it").Click();

        Text(cut.Find("#me-cancel-who-reads")).Should().Be("Reads: The registrar, or whoever filed it. It replaced: subject|field:topic.");
        BuilderKit.FocusedIds(this).Last().Should().Be("me-cancel-who");

        cut.Find("#me-cancel-note").Change(true);

        Text(cut.Find("#me-cancel-who-reads")).Should().Be("Reads: The registrar, or whoever filed it.");
    }

    [Fact]
    public void AFieldRuleOnATextField_IsReadAsWritten_InTheRowAndUnderTheInput_R3D06()
    {
        var (cut, _) = Open(WorkflowDiagramLayoutTests.Kgk.Replace("\"actor\": \"subject|creator\", \"validation\": \"draft\"", "\"actor\": \"subject|field:topic\", \"validation\": \"draft\""));

        var who = cut.FindAll(".workflow-readout table").ElementAt(1).QuerySelectorAll("tbody tr").ElementAt(1).QuerySelector("td[data-label='Who moves it']")!;
        Text(who).Should().Be("Wombat cannot put this rule in words; it is saved as written. subject|field:topic");
        who.QuerySelector("code")!.TextContent.Should().Be("subject|field:topic");
    }

    [Fact]
    public void Delete_AsksNothing_AndTheSaveSendsTheWorkflowWithoutIt_Q8()
    {
        var (cut, sender) = Open(WorkflowDiagramLayoutTests.Kgk);

        BuilderKit.Named(cut, "Delete move Cancel").Click();
        BuilderKit.Named(cut, "Delete state Cancelled").Click();

        BuilderKit.FocusedIds(this).Last().Should().Be("wf-add-state");
        cut.FindAll("[role=dialog]").Should().BeEmpty();
        BuilderKit.Button(cut, "Save draft").Click();
        var saved = WorkflowParser.Parse(sender.Saves.Should().ContainSingle().Subject.DraftWorkflowJson);
        saved.States.Select(state => state.Key).Should().Equal("draft", "logged");
        saved.Transitions.Select(move => move.Key).Should().Equal("log");
    }

    [Fact]
    public void OneEditorOpenAtATime_EditAsJsonClosesTheOpenEditor_N12()
    {
        var (cut, _) = Open(WorkflowDiagramLayoutTests.Kgk);
        BuilderKit.Named(cut, "Edit move Log").Click();
        BuilderKit.Named(cut, "Done with move Log").GetAttribute("aria-controls").Should().Be("me-log");

        cut.Find("#wf-json-toggle").Click();

        cut.FindAll("#me-log").Should().BeEmpty();
        Text(cut.FindAll(".workflow-readout > p").ElementAt(1)).Should().Be("You are editing the JSON below. Close it to edit the tables, which then read it.");
        cut.FindAll(".workflow-readout table thead th").Select(Text).Should().NotContain("Actions");
        cut.FindAll(".workflow-readout button").Select(Text).Should().NotContain(new[] { "Edit", "Delete", "Add state", "Add move" });
        cut.FindAll("#wf-start").Should().BeEmpty();
        cut.FindAll("figure.workflow-diagram").Should().ContainSingle("the diagram stays (R3-D13)");
    }

    [Fact]
    public void CloseEditAsJson_StaysOpen_WhileTheJsonDoesNotRead_R3D14()
    {
        var (cut, _) = Open(WorkflowDiagramLayoutTests.Kgk);
        cut.Find("#wf-json-toggle").Click();
        cut.Find("#wf-json").Change("{\n  \"version\": 1,\n  \"initial_state\": \"draft\"\n  \"states\": []\n}");

        cut.Find("#wf-json-toggle").Click();

        cut.Find("#wf-json-toggle").GetAttribute("aria-expanded").Should().Be("true");
        Text(cut.Find("#wf-json-refusal")).Should().StartWith("The workflow is not valid JSON. Check the brackets and commas near line");
        BuilderKit.FocusedIds(this).Last().Should().Be("wf-json");
    }

    [Fact]
    public void EditAsJson_Waits_WhileAWhoDoesNotReadAsARule()
    {
        var (cut, _) = Open(WorkflowDiagramLayoutTests.Kgk);
        BuilderKit.Named(cut, "Edit move Cancel").Click();
        cut.Find("#me-cancel-who").Change("the registrar");

        var toggle = cut.Find("#wf-json-toggle");
        toggle.GetAttribute("aria-disabled").Should().Be("true");
        toggle.GetAttribute("aria-describedby").Should().Be("wf-json-waits");
        Text(cut.Find("#wf-json-waits")).Should().Be("Edit as JSON opens once every Who above reads as a rule: mend the one refused first.");
        cut.FindAll("#wf-json").Should().BeEmpty();
    }

    [Fact]
    public void AKeyTheIdsCannotHold_IsRefusedBeforeSending_AtItsKey()
    {
        var (cut, sender) = Open(WorkflowDiagramLayoutTests.Kgk);
        BuilderKit.Named(cut, "Edit move Cancel").Click();
        cut.Find("#me-cancel-key").Change("log-2");

        BuilderKit.Button(cut, "Save draft").Click();

        sender.Saves.Should().BeEmpty();
        cut.Find("#refusal-summary li").TextContent.Trim().Should().Be("Workflow, move Log 2: Use only letters, digits and _ in a key.");
        cut.Find("#refusal-summary a").Click();
        BuilderKit.FocusedIds(this).Last().Should().Be("me-log-2-key");
        cut.Find("#me-log-2-key").GetAttribute("aria-invalid").Should().Be("true");
    }

    /// <summary>The review: a key cleared keeps its references, and the next key typed renames them (T9).</summary>
    [Fact]
    public void ClearingAStatesKey_KeepsItsReferences_AndTheNextKeyRenamesThem()
    {
        var model = BuilderWorkflowModel.Parse(WorkflowDiagramLayoutTests.Kgk);
        var draft = model.States[0];

        model.RenameState(draft, "  ");

        model.StartKey.Should().Be("draft");
        model.Moves.Select(move => move.From.Single()).Should().Equal("draft", "draft");

        model.RenameState(draft, "open");

        model.StartKey.Should().Be("open");
        model.Moves.Select(move => move.From.Single()).Should().Equal("open", "open");
    }

    /// <summary>The review: a key another state holds is never merged into: each state's references stay its own.</summary>
    [Fact]
    public void RenamingAStateOntoATakenKey_MergesNothing()
    {
        var model = BuilderWorkflowModel.Parse(WorkflowDiagramLayoutTests.Kgk);

        model.RenameState(model.States[2], "logged");

        model.Moves.Select(move => move.To).Should().Equal("logged", "cancelled");
        model.RenameState(model.States[2], "cancelled");
        model.Moves.Select(move => move.To).Should().Equal(new[] { "logged", "cancelled" }, "renamed back, nothing was lost");
        model.RenameState(model.States[2], "logged");
        model.RenameState(model.States[2], "void");
        model.Moves.Select(move => move.To).Should().Equal(new[] { "logged", "void" }, "a later key moves its own references on");
    }

    /// <summary>
    /// The review: a bad Who on a move whose key is blank is refused at that move's Who (its row's container,
    /// <c>me-row-2</c>), and the line opens its editor, never Edit as JSON over a model that cannot write its JSON.
    /// </summary>
    [Fact]
    public void ABadWhoOnABlankKeyedMove_LandsOnItsWho_NeverOnTheJson()
    {
        var (cut, sender) = Open(WorkflowDiagramLayoutTests.Kgk);
        BuilderKit.Named(cut, "Edit move Cancel").Click();
        cut.Find("#me-cancel-who").Change("the registrar");
        cut.Find("#me-cancel-key").Change("");

        BuilderKit.Button(cut, "Save draft").Click();

        sender.Saves.Should().BeEmpty();
        cut.Find("#refusal-summary a").Click();
        BuilderKit.FocusedIds(this).Last().Should().Be("me-row-2-who");
        cut.FindAll("#wf-json").Should().BeEmpty();
        cut.Find("#me-row-2-who").GetAttribute("aria-invalid").Should().Be("true");
    }

    // ---- the save's refusals at their places (S19's table; R3-D10, D11, D12, D21, D22) ----

    [Fact]
    public void Refusal4_AMoveToADeletedState_LandsOnTo_TheRowAndEditorRefused_R3D10()
    {
        var (cut, _) = Refused(WorkflowDiagramLayoutTests.Kgk, new RefusalPlace(RefusalTab.Workflow, RefusalKind.MoveToUndeclaredState,
            "Transition 'cancel' references undeclared target state 'cancelled'.") { MoveKey = "cancel", StateKey = "cancelled" });

        // T427: the builder's words in the summary too, the state by its label, never the parser's.
        const string words = "Cancel moves to 'Cancelled', which is not a state of this workflow. Add the state, or change where Cancel goes.";
        cut.Find("#refusal-summary li").TextContent.Trim().Should().Be($"Workflow, move Cancel: {words}");
        cut.Find("#refusal-summary a").GetAttribute("href").Should().EndWith("#me-cancel-to");
        cut.Find("#refusal-summary a").Click();

        BuilderKit.FocusedIds(this).Last().Should().Be("me-cancel-to");
        Text(cut.Find("#me-cancel-to-refusal")).Should().Be(words);
        cut.Find("#me-cancel-to").GetAttribute("aria-describedby").Should().StartWith("me-cancel-to-refusal");
        var rows = cut.FindAll(".workflow-readout table").ElementAt(1).QuerySelectorAll("tbody tr.is-refused").ToList();
        rows.Should().HaveCount(2, "the row and its editor row");
        rows[0].ClassList.Should().Contain("is-editing");
        Text(cut.Find("#me-cancel-row-refusal")).Should().Be(words, "one set of words at the row and the control (S35)");
        BuilderKit.Named(cut, "Done with move Cancel").GetAttribute("aria-describedby").Should().Be("me-cancel-row-refusal");
    }

    /// <summary>
    /// T427: deleting a state a move still goes to is refused at Save draft before sending, in the builder's words, the move
    /// and the state by their labels, in the move's row and at its To; the parser's "references undeclared target state"
    /// is never shown. Delete itself asks nothing (Q8): Save draft is the first press that answers.
    /// </summary>
    [Fact]
    public void DeletingAStateAMoveGoesTo_IsRefusedAtTheMovesRow_ByLabels_BeforeSending()
    {
        var (cut, sender) = Open(WorkflowDiagramLayoutTests.Kgk);
        BuilderKit.Named(cut, "Delete state Cancelled").Click();

        BuilderKit.Button(cut, "Save draft").Click();

        sender.Saves.Should().BeEmpty("the page refuses it before sending");
        const string words = "Cancel moves to 'Cancelled', which is not a state of this workflow. Add the state, or change where Cancel goes.";
        cut.FindAll("#refusal-summary li").Select(Text).Should().Equal($"Workflow, move Cancel: {words}");
        Text(cut.Find("#me-cancel-row-refusal")).Should().Be(words, "in the move's row");
        cut.Markup.Should().NotContain("undeclared");

        cut.Find("#refusal-summary a").Click();
        BuilderKit.FocusedIds(this).Last().Should().Be("me-cancel-to");
        Text(cut.Find("#me-cancel-to-refusal")).Should().Be(words);
        cut.Find("#me-cancel-to").GetAttribute("aria-invalid").Should().Be("true");
    }

    /// <summary>T427's twin: a move that leaves a deleted state is refused at its From tick, the state by its label.</summary>
    [Fact]
    public void DeletingAStateAMoveLeaves_IsRefusedAtItsFrom_ByLabel()
    {
        var (cut, sender) = Open(WorkflowDiagramLayoutTests.Kgk);
        cut.Find("#wf-start").Change("cancelled");
        BuilderKit.Named(cut, "Delete state Draft").Click();

        BuilderKit.Button(cut, "Save draft").Click();

        sender.Saves.Should().BeEmpty();
        cut.FindAll("#refusal-summary li").Select(Text).Should().Contain([
            "Workflow, move Log: Log leaves 'Draft', which is not a state of this workflow. Add the state, or untick it.",
            "Workflow, move Cancel: Cancel leaves 'Draft', which is not a state of this workflow. Add the state, or untick it."]);
        Text(cut.Find("#me-log-row-refusal")).Should().Be("Log leaves 'Draft', which is not a state of this workflow. Add the state, or untick it.");
        cut.Markup.Should().NotContain("undeclared");
    }

    /// <summary>
    /// T427 review: a state mid-rename (its key cleared) keeps its references under its old key (T9), so neither the page
    /// nor the save's echo refuses Cancel as moving to a missing state: the blank key's own refusal is the one shown.
    /// </summary>
    [Fact]
    public void AStateKeyCleared_WhileAMoveNamesIt_IsRefusedAtItsKey_NotAsAMissingState()
    {
        var (cut, sender) = Refused(
            WorkflowDiagramLayoutTests.Kgk,
            cut =>
            {
                BuilderKit.Named(cut, "Edit state Cancelled").Click();
                cut.Find("#se-cancelled-key").Change("");
            },
            new RefusalPlace(RefusalTab.Workflow, RefusalKind.BlankStateKey, WorkflowParser.NoKey) { RowNumber = 3 },
            new RefusalPlace(RefusalTab.Workflow, RefusalKind.MoveToUndeclaredState,
                "Transition 'cancel' references undeclared target state 'cancelled'.") { MoveKey = "cancel", StateKey = "cancelled" });

        sender.Saves.Should().ContainSingle("the page refuses nothing of it before sending: the blank key is the save's (S8)");
        var lines = cut.FindAll("#refusal-summary li").Select(Text).ToList();
        lines.Should().ContainSingle().Which.Should().Be("Workflow, state in row 3: It has no key.");
        cut.Markup.Should().NotContain("not a state of this workflow").And.NotContain("undeclared");
    }

    /// <summary>T427: a deleted start is refused at the start select, by the label it had.</summary>
    [Fact]
    public void DeletingTheStart_IsRefusedAtTheStartSelect_ByLabel()
    {
        var (cut, sender) = Open(WorkflowDiagramLayoutTests.Kgk);
        BuilderKit.Named(cut, "Delete state Draft").Click();

        BuilderKit.Button(cut, "Save draft").Click();

        sender.Saves.Should().BeEmpty();
        const string words = "'Draft' is not a state of this workflow. Choose the state a new one starts in.";
        cut.FindAll("#refusal-summary li").Select(Text).Should().Contain($"Workflow: {words}");
        Text(cut.Find("#wf-start-refusal")).Should().Be(words);
        cut.Markup.Should().NotContain("undeclared");
    }

    /// <summary>
    /// T426: a move's Who holding a rule the actor grammar refuses is marked at the box as typed, before Save draft, in the
    /// words the save gives (aria-invalid, aria-describedby its refusal first); a good rule clears it.
    /// </summary>
    [Theory]
    [InlineData("bogus")]
    [InlineData("subject|x")]
    public void ARefusedWho_IsMarkedAtItsBox_BeforeSaveDraft_AndAGoodRuleClearsIt(string refused)
    {
        var (cut, sender) = Open(WorkflowDiagramLayoutTests.Kgk);
        BuilderKit.Named(cut, "Edit move Cancel").Click();

        cut.Find("#me-cancel-who").Change(refused);

        sender.Saves.Should().BeEmpty();
        var box = cut.Find("#me-cancel-who");
        box.GetAttribute("aria-invalid").Should().Be("true");
        box.GetAttribute("aria-describedby").Should().StartWith("me-cancel-who-refusal");
        Text(cut.Find("#me-cancel-who-refusal")).Should().Be(ActivityTypeEditWords.EditableByGrammar);
        cut.FindAll("#refusal-summary").Should().BeEmpty("nothing was saved yet");

        cut.Find("#me-cancel-who").Change("subject");

        box = cut.Find("#me-cancel-who");
        box.HasAttribute("aria-invalid").Should().BeFalse();
        cut.FindAll("#me-cancel-who-refusal").Should().BeEmpty();
        Text(cut.Find("#me-cancel-who-reads")).Should().StartWith("Reads:");
    }

    /// <summary>T426: a role Wombat does not hold is marked at the box too, and the save's words clear once the box changes.</summary>
    [Fact]
    public void AnUnknownRoleWho_IsMarked_AndASavedRefusalClearsWhenTheBoxIsMended()
    {
        var (cut, sender) = Open(WorkflowDiagramLayoutTests.Kgk);
        BuilderKit.Named(cut, "Edit move Cancel").Click();
        cut.Find("#me-cancel-who").Change("role:Nobody");
        cut.Find("#me-cancel-who").GetAttribute("aria-invalid").Should().Be("true");

        BuilderKit.Button(cut, "Save draft").Click();
        sender.Saves.Should().BeEmpty();
        cut.Find("#me-cancel-who").GetAttribute("aria-invalid").Should().Be("true");

        cut.Find("#me-cancel-who").Change("role:Assessor");

        cut.Find("#me-cancel-who").HasAttribute("aria-invalid").Should().BeFalse();
        cut.FindAll("#me-cancel-who-refusal").Should().BeEmpty();
    }

    /// <summary>T426: a state's Who is the same input and is marked the same way.</summary>
    [Fact]
    public void AStatesRefusedWho_IsMarkedAtItsBox()
    {
        var (cut, _) = Open(WorkflowDiagramLayoutTests.Kgk);
        BuilderKit.Named(cut, "Edit state Draft").Click();

        cut.Find("#se-draft-who").Change("bogus");

        cut.Find("#se-draft-who").GetAttribute("aria-invalid").Should().Be("true");
        Text(cut.Find("#se-draft-who-refusal")).Should().Be(ActivityTypeEditWords.EditableByGrammar);
    }

    [Fact]
    public void Refusal5_AnUnreachableState_StandsInItsRow_TheLineToItsEdit_R3D11()
    {
        var workflow = WorkflowDiagramLayoutTests.Kgk;
        var (cut, _) = Refused(workflow, new RefusalPlace(RefusalTab.Workflow, RefusalKind.UnreachableState,
            "Workflow contains unreachable states: cancelled.") { StateKey = "cancelled" });

        cut.Find("#refusal-summary li").TextContent.Trim().Should().Be("Workflow, state Cancelled: Workflow contains unreachable states: cancelled.");
        cut.Find("#refusal-summary a").Click();

        BuilderKit.FocusedIds(this).Last().Should().Be("ed-se-cancelled");
        cut.FindAll("#se-cancelled").Should().BeEmpty("its editor stays closed: the line names Edit state Cancelled");
        var cell = cut.Find("#se-cancelled-row-refusal");
        Text(cell).Should().Be("No move reaches Cancelled from Draft, where a new one starts. Add a move to it, or delete it.");
        cell.ParentElement!.GetAttribute("data-label").Should().Be("Who may write the form in it", "S23: in its own cell, never the th");
        BuilderKit.Named(cut, "Edit state Cancelled").GetAttribute("aria-describedby").Should().Be("se-cancelled-row-refusal");
        BuilderKit.Named(cut, "Delete state Cancelled").GetAttribute("aria-describedby").Should().Be("se-cancelled-row-refusal");
    }

    [Fact]
    public void Refusal3_ARequiredFieldNotInTheForm_StaysTickedAndRefused_R3D12()
    {
        var workflow = WorkflowDiagramLayoutTests.Kgk.Replace("\"validation\": \"all\"", "\"validation\": \"all\", \"requires_fields\": [\"gone\"]");
        var (cut, _) = Refused(workflow, new RefusalPlace(RefusalTab.Workflow, RefusalKind.RequiredFieldNamesNoField,
            "Fields required names 'gone', which is not a field of this form.") { MoveKey = "log", NamedField = "gone" });

        cut.Find("#refusal-summary a").Click();

        BuilderKit.FocusedIds(this).Last().Should().Be("me-log-req-gone");
        var box = cut.Find("#me-log-req-gone");
        box.HasAttribute("checked").Should().BeTrue();
        Text(cut.Find("label[for=me-log-req-gone]")).Should().Be("gone (not in the form)");
        Text(cut.Find("#me-log-req-gone-refusal")).Should().Be("Log requires 'gone', which is not a field of this form. Untick it, or add the field back.");
    }

    [Fact]
    public void Refusal10_AMoveFromAFinalState_KeepsItTickedAsFinal_R3D21()
    {
        var (cut, _) = Refused(WorkflowDiagramLayoutTests.Kgk, cut =>
            {
                BuilderKit.Named(cut, "Edit state Draft").Click();
                cut.Find("#se-draft-final").Change(true);
            },
            new RefusalPlace(RefusalTab.Workflow, RefusalKind.MoveFromFinalState, "Log moves on from Draft, which is a final state. Nothing moves on from a final state.") { MoveKey = "log", StateKey = "draft" },
            new RefusalPlace(RefusalTab.Workflow, RefusalKind.MoveFromFinalState, "Cancel moves on from Draft, which is a final state. Nothing moves on from a final state.") { MoveKey = "cancel", StateKey = "draft" });

        cut.Find("#tab-workflow").TextContent.Trim().Should().Be("Workflow 2 problems");
        cut.FindAll("#refusal-summary a").ElementAt(0).Click();

        BuilderKit.FocusedIds(this).Last().Should().Be("me-log-from-draft");
        Text(cut.Find("label[for=me-log-from-draft]")).Should().Be("Draft (final)");
        Text(cut.Find("#me-log-from-draft-refusal")).Should().Be("Draft is final, so Log cannot move on from it. Untick Draft, or make it not final.");
        Text(cut.Find("#me-cancel-row-refusal")).Should().Be("Draft is final, so Cancel cannot move on from it. Untick Draft, or make it not final.");
    }

    [Fact]
    public void A3_TwoMovesWithOneKey_TheSecondTakesItsHolderNumber_R3D22()
    {
        var (cut, _) = Refused(WorkflowDiagramLayoutTests.Kgk, cut =>
        {
            BuilderKit.Named(cut, "Edit move Cancel").Click();
            cut.Find("#me-cancel-key").Change("log");
        }, new RefusalPlace(RefusalTab.Workflow, RefusalKind.DuplicateMoveKey,
            "Move key 'log' is used by 2 moves; give each move its own key.") { MoveKey = "log" });

        cut.Find("#refusal-summary li").TextContent.Trim().Should().Be("Workflow, move Log: Move key 'log' is used by 2 moves; give each move its own key.");
        cut.Find("#refusal-summary a").Click();

        BuilderKit.FocusedIds(this).Last().Should().Be("me-log-2-key");
        cut.Find("#me-log-2").Should().NotBeNull();
        const string words = "Key 'log' is also the key of another move. Give each move its own key.";
        Text(cut.Find("#me-log-2-key-refusal")).Should().Be(words);
        Text(cut.Find("#me-log-row-refusal")).Should().Be(words);
        cut.FindAll(".workflow-readout table").ElementAt(1).QuerySelectorAll("tbody tr.is-refused").Should().HaveCount(3, "both Log rows and the open one's editor row");
    }

    [Fact]
    public void AFieldRuleOnAMove_IsRefusedAtWhoMovesIt_TheEditorOpen_R3D06()
    {
        const string sentence = "Transition 'cancel' actor names 'field:topic', but 'topic' is not a User field; a field: rule must name a User field.";
        var (cut, _) = Refused(WorkflowDiagramLayoutTests.Kgk, new RefusalPlace(RefusalTab.Workflow, RefusalKind.FieldRuleNotUserField, sentence)
        {
            MoveKey = "cancel",
            NamedField = "topic"
        });

        cut.Find("#refusal-summary li").TextContent.Trim().Should().Be($"Workflow, move Cancel: {sentence}");
        cut.Find("#refusal-summary a").Click();

        BuilderKit.FocusedIds(this).Last().Should().Be("me-cancel-who");
        cut.Find("#me-cancel-who").GetAttribute("aria-invalid").Should().Be("true");
        Text(cut.Find("#me-cancel-who-refusal")).Should().Be("Move Cancel cannot be read: 'topic' (Topic) is not a User field, so it names nobody.");
        cut.FindAll("#wf-json").Should().BeEmpty("the editor holds the place, so Edit as JSON stays closed");
    }

    [Fact]
    public void AStartNotAState_IsRefusedAtTheStartSelect_KeptChosen()
    {
        var (cut, _) = Refused(WorkflowDiagramLayoutTests.Kgk, cut =>
            {
                BuilderKit.Named(cut, "Edit state Draft").Click();
                cut.Find("#se-draft-key").Change("gone");
                cut.Find("#wf-start").Change("");
                cut.Find("#se-gone-key").Change("draft");
                cut.Find("#wf-start").Change("gone");
            },
            new RefusalPlace(RefusalTab.Workflow, RefusalKind.StartStateUndeclared, "Initial state 'gone' is not declared.") { StateKey = "gone" });

        cut.Find("#refusal-summary a").Click();

        BuilderKit.FocusedIds(this).Last().Should().Be("wf-start");
        cut.Find("#wf-start option[selected]").TextContent.Should().Be("gone (not a state)");
        Text(cut.Find("#wf-start-refusal")).Should().Be("'gone' is not a state of this workflow. Choose the state a new one starts in.");
    }

    // ---- readers and the wording-only mode (T20, S10) ----

    [Fact]
    public void AReader_GetsTheReadAlone_StatesAsSavedAboveMovesAsSaved()
    {
        var (cut, _) = Open(canWrite: false);

        cut.FindAll("caption").Select(Text).Should().Equal("States, as saved", "Moves, as saved");
        cut.FindAll("figure.workflow-diagram, #wf-json-toggle, #wf-start, #wf-add-state").Should().BeEmpty();
        cut.FindAll(".workflow-readout button").Should().BeEmpty();
    }

    // ---- the Publish lines (T11; R3-G02) ----

    [Fact]
    public void Publish_WarnsOfARemovedState_ARemovedMove_AndAChangedMove()
    {
        var published = WorkflowDiagramLayoutTests.Kgk;
        var draft = """
            { "version": 1, "initial_state": "draft",
              "states": [ { "key": "draft", "label": "Draft" }, { "key": "logged", "label": "Logged", "terminal": true } ],
              "transitions": [ { "key": "log", "from": "draft", "to": "logged", "actor": "subject", "validation": "all", "requires_note": true } ] }
            """;

        var lines = BuilderPublishWarnings.For(BuilderKit.KgkSchema, BuilderKit.KgkSchema, published, draft, null, BuilderKit.Credit);

        lines.Should().Equal(
            "State 'Cancelled' will be removed. Activities already filed stay on their version, in the state they are in.",
            "Move 'Log' will change who moves it and whether it asks for a note.",
            "Move 'Cancel' will be removed.");
    }

    /// <summary>The review's nit: a move's From is a set; the same states in another order change nothing.</summary>
    [Fact]
    public void Publish_ReadsAMovesFromAsASet()
    {
        var published = WorkflowDiagramLayoutTests.Seed("mini_cex_cpsa");
        var model = BuilderWorkflowModel.Parse(published);
        model.Moves.Single(move => move.Key == "cancel").From.Reverse();
        var draft = model.TryToJson()!;
        draft.Should().NotBe(published);

        BuilderPublishWarnings.For(BuilderKit.KgkSchema, BuilderKit.KgkSchema, published, draft, null, BuilderKit.Credit)
            .Should().NotContain(line => line.StartsWith("Move 'Cancel'", StringComparison.Ordinal));
    }

    // ---- the wording-only mode offers none of it (S10) ----

    [Fact]
    public void TheWordingMode_OffersNoneOfTheEditor()
    {
        var editor = BuilderKit.Kgk(canWrite: false) with { CanEditWording = true, SystemManaged = true };
        var cut = BuilderKit.Render(this, new BuilderSender(editor));
        BuilderKit.Tab(cut, "Workflow");

        cut.FindAll("#wf-start, #wf-add-state, #wf-add-move, #wf-json-toggle, figure.workflow-diagram").Should().BeEmpty();
        cut.FindAll("caption").Select(Text).Should().Equal("States, as saved", "Moves, as saved");
    }

    private (IRenderedComponent<ActivityTypeEdit> Cut, BuilderSender Sender) Refused(string workflow, params RefusalPlace[] places)
        => Refused(workflow, null, places);

    /// <summary>
    /// A save refused with <paramref name="places" />, after <paramref name="edit" />: a refusal the parser makes of a stored
    /// draft leaves no model to edit (its JSON opens), so the editor's places are reached by editing into them, as a writer does.
    /// </summary>
    private (IRenderedComponent<ActivityTypeEdit> Cut, BuilderSender Sender) Refused(
        string workflow, Action<IRenderedComponent<ActivityTypeEdit>>? edit, params RefusalPlace[] places)
    {
        var sender = new BuilderSender(BuilderKit.Kgk() with { DraftWorkflowJson = workflow })
        {
            SaveRefusal = new ActivityTypeDraftRefusedException(places)
        };
        var cut = BuilderKit.Render(this, sender);
        BuilderKit.Tab(cut, "Workflow");
        edit?.Invoke(cut);
        BuilderKit.Button(cut, "Save draft").Click();
        return (cut, sender);
    }

    private static string MiniCex() => WorkflowDiagramLayoutTests.Seed("mini_cex_cpsa");

    /// <summary>A form with Mini-CEX's one person field, Assessor, so its rules read by label (R3-D15).</summary>
    private const string MiniCexSchema = """
        { "version": 1, "sections": [ { "key": "request", "title": "Request", "fields": [
            { "key": "assessor_user_id", "type": "user", "label": "Assessor", "required": true },
            { "key": "setting", "type": "text", "label": "Clinical setting" } ] } ] }
        """;
}
