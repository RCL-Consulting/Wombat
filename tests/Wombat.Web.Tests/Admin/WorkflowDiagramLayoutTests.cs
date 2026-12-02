using System.Globalization;
using System.Text;
using FluentAssertions;
using Wombat.Web.Components.Pages.Admin.ActivityTypes;
using Wombat.Web.Tests.Design;

namespace Wombat.Web.Tests.Admin;

/// <summary>
/// Flow 21 (T420, lane C; Q2, A1, M3, S24): the derived diagram's two drawings, from the model, never stored. KGK's,
/// Mini-CEX's and procedure_log's workflows as the seeds and Step 1.28 hold them, and a generated 12-state, 20-move one
/// (R3-D16's shape, S-2: a fixture, never a bracket): no box overlaps another, every declared state drawn once, each move's
/// name once per arrow, the left-to-right width A1's numbers give, and the top-to-bottom one within the narrowest card.
/// </summary>
public sealed class WorkflowDiagramLayoutTests
{
    /// <summary>Step 1.28's workflow (R3-D05, D07).</summary>
    public const string Kgk = """
        {
          "version": 1, "initial_state": "draft",
          "states": [ { "key": "draft", "label": "Draft" }, { "key": "logged", "label": "Logged", "terminal": true }, { "key": "cancelled", "label": "Cancelled" } ],
          "transitions": [
            { "key": "log", "from": "draft", "to": "logged", "actor": "subject|creator", "validation": "all" },
            { "key": "cancel", "from": "draft", "to": "cancelled", "actor": "subject|creator", "validation": "draft" }
          ]
        }
        """;

    public static string Seed(string key) => File.ReadAllText(Stylesheet.SolutionFile("src", "Wombat.Infrastructure", "Activities", "Seeds", key, "workflow.json"));

    /// <summary>R3-D16's shape: a chain of 12 states (the last two final), each of the first ten also moving to the twelfth.</summary>
    public static string Heavy()
    {
        var json = new StringBuilder("""{ "version": 1, "initial_state": "state_1", "states": [""");
        for (var i = 1; i <= 12; i++)
        {
            json.Append(CultureInfo.InvariantCulture, $$"""{ "key": "state_{{i}}", "label": "State {{i}}"{{(i >= 11 ? ", \"terminal\": true" : "")}} }{{(i < 12 ? "," : "")}}""");
        }

        json.Append("""], "transitions": [""");
        var moves = new List<string>();
        for (var i = 1; i <= 10; i++)
        {
            moves.Add($$"""{ "key": "move_{{i}}", "from": "state_{{i}}", "to": "state_{{i + 1}}", "actor": "subject|creator" }""");
        }

        for (var i = 1; i <= 10; i++)
        {
            moves.Add($$"""{ "key": "move_{{i + 10}}", "from": "state_{{i}}", "to": "state_12", "actor": "subject|creator" }""");
        }

        json.Append(string.Join(",", moves)).Append("] }");
        return json.ToString();
    }

    [Fact]
    public void Kgk_RunsLeftToRightIn530_AndTopToBottomTwoARowIn296()
    {
        var model = BuilderWorkflowModel.Parse(Kgk);

        var leftToRight = WorkflowDiagramLayout.LeftToRight(model);
        leftToRight.Width.Should().Be(530, "two columns: 70 + 270 + 150 + 40 (R3-D05)");
        leftToRight.Height.Should().Be(216);
        leftToRight.Boxes.Select(box => (box.Key, box.X, box.Y)).Should().Equal(("draft", 70d, 30d), ("logged", 340d, 30d), ("cancelled", 340d, 130d));
        WorkflowDiagramLayout.FitClass(leftToRight).Should().Be("wd-fit-2");

        var topToBottom = WorkflowDiagramLayout.TopToBottom(model);
        topToBottom.Width.Should().Be(296, "R3-D05-390: two boxes a row, 12 + 148 + 128 + 8");
        topToBottom.Boxes.Select(box => (box.Key, box.X, box.Y)).Should().Equal(("draft", 12d, 44d), ("logged", 12d, 160d), ("cancelled", 160d, 160d));

        WorkflowDiagramLayout.Name(model).Should().Be("Workflow: Draft to Logged or Cancelled");
    }

    /// <summary>
    /// The render sweep (T420): the top-to-bottom drawing is laid out for a 308px figure, which the page gives at 390 only;
    /// at 320 (WCAG's reflow width) the figure is 238px and KGK's 296px drawing took the page sideways. Where the drawing
    /// is wider than 238, a narrow one is drawn too, one box a row, within 238, the same states and moves.
    /// </summary>
    /// <remarks>
    /// The 12-state fixture's ten lanes alone take 12px each past the boxes, so its narrow drawing is 274px: narrower than
    /// its 308px one, and still 36px past a 238px figure (the sweep's residual, for the replay's 320px check).
    /// </remarks>
    [Theory]
    [InlineData("kgk", 238)]
    [InlineData("mini_cex_cpsa", 238)]
    [InlineData("heavy", 274)]
    public void UnderA308PxFigure_ANarrowDrawing_FitsTheReflowWidth(string workflow, double widest)
    {
        var model = BuilderWorkflowModel.Parse(workflow switch { "kgk" => Kgk, "heavy" => Heavy(), _ => Seed(workflow) });
        var topToBottom = WorkflowDiagramLayout.TopToBottom(model);

        var narrow = WorkflowDiagramLayout.TopToBottomNarrow(model, topToBottom);

        narrow.Should().NotBeNull($"{workflow}'s top-to-bottom drawing is {topToBottom.Width}px");
        narrow!.Width.Should().BeLessThanOrEqualTo(widest).And.BeLessThan(topToBottom.Width);
        narrow.Boxes.Select(box => box.X).Distinct().Should().ContainSingle("one box a row");
        AssertSound(model, narrow);
    }

    /// <summary>
    /// The render sweep (T420): with long move names, the 12-state fixture's names ran past its 308px drawing and were
    /// clipped mid-word. Every name now stands within the drawing by <see cref="WorkflowDiagramLayout.MoveNameCharWidth" />,
    /// cut with "…" where it must be; a name that fits is drawn whole.
    /// </summary>
    [Fact]
    public void LongMoveNames_StandWithinTheDrawing_CutWithAnEllipsis()
    {
        var json = Heavy();
        for (var i = 10; i >= 1; i--)
        {
            json = json.Replace($"\"move_{i + 10}\"", $"\"withdraw_the_activity_and_close_it_{i}\"");
        }

        var model = BuilderWorkflowModel.Parse(json);
        var topToBottom = WorkflowDiagramLayout.TopToBottom(model);
        foreach (var drawing in new[] { WorkflowDiagramLayout.LeftToRight(model), topToBottom, WorkflowDiagramLayout.TopToBottomNarrow(model, topToBottom)! })
        {
            var names = drawing.Shapes.Where(shape => shape.Class == "wd-move").ToList();
            names.Should().OnlyContain(name => name.Anchor == "middle"
                ? name.Text!.Length * WorkflowDiagramLayout.MoveNameCharWidth / 2 <= Math.Min(name.X, drawing.Width - name.X)
                : name.X + (name.Text!.Length * WorkflowDiagramLayout.MoveNameCharWidth) <= drawing.Width - 2);
            names.Should().Contain(name => name.Text == "Move 1", "a short name is drawn whole");
        }

        topToBottom.Shapes.Where(shape => shape.Class == "wd-move").Should().Contain(name => name.Text!.EndsWith('…'));
        WorkflowDiagramLayout.FitName("Withdraw the activity and close it 2", 100).Should().Be("Withdraw the a…");
    }

    [Fact]
    public void ADrawingThatFitsTheReflowWidth_HasNoNarrowTwin()
    {
        var model = BuilderWorkflowModel.Parse(Seed("procedure_log"));

        WorkflowDiagramLayout.TopToBottomNarrow(model, WorkflowDiagramLayout.TopToBottom(model)).Should().BeNull();
    }

    [Fact]
    public void ProcedureLog_OneStateNoMove_IsLoggedToLogged()
    {
        var model = BuilderWorkflowModel.Parse(Seed("procedure_log"));

        var leftToRight = WorkflowDiagramLayout.LeftToRight(model);
        leftToRight.Width.Should().Be(260, "R3-D17");
        leftToRight.Arrows.Should().BeEmpty();
        leftToRight.Boxes.Should().ContainSingle().Which.Should().Match<WorkflowDiagramBox>(box => box.Final && box.Start && !box.Apart);
        WorkflowDiagramLayout.TopToBottom(model).Width.Should().Be(148);
        WorkflowDiagramLayout.Name(model).Should().Be("Workflow: Logged to Logged");
    }

    [Fact]
    public void MiniCex_RunsLeftToRightIn800_TheCancelFromTwoStatesTwoArrows()
    {
        var model = BuilderWorkflowModel.Parse(Seed("mini_cex_cpsa"));

        var leftToRight = WorkflowDiagramLayout.LeftToRight(model);
        leftToRight.Width.Should().Be(800, "three columns (R3-D15)");
        leftToRight.Boxes.Single(box => box.Key == "cancelled").Should().Match<WorkflowDiagramBox>(box => box.X == 340 && box.Y == 130,
            "one move from the start, under Requested in table order");
        leftToRight.Arrows.Where(arrow => arrow.Move == "Cancel").Select(arrow => arrow.From).Should().Equal("draft", "requested");
        WorkflowDiagramLayout.Name(model).Should().Be("Workflow: Draft to Completed, Declined or Cancelled");
        AssertSound(model, leftToRight);
        AssertSound(model, WorkflowDiagramLayout.TopToBottom(model));
        WorkflowDiagramLayout.TopToBottom(model).Width.Should().BeLessThanOrEqualTo(WorkflowDiagramLayout.NarrowestCard);
    }

    [Fact]
    public void AStateNoMoveReaches_IsDrawnApartInAColumnAfterTheLast()
    {
        var model = BuilderWorkflowModel.Parse(Kgk);
        model.Moves.RemoveAt(1);

        var leftToRight = WorkflowDiagramLayout.LeftToRight(model);
        leftToRight.Width.Should().Be(800, "R3-D11: Cancelled apart in a third column");
        leftToRight.Boxes.Single(box => box.Key == "cancelled").Should().Match<WorkflowDiagramBox>(box => box.Apart && box.X == 610);
        leftToRight.Shapes.Should().Contain(shape => shape.Text == "no move reaches it");
        leftToRight.Shapes.Should().Contain(shape => shape.Class == "wd-box wd-box--apart");
    }

    [Fact]
    public void AMoveToAStateNotDeclared_IsNotDrawn()
    {
        var model = BuilderWorkflowModel.Parse(Kgk);
        model.States.RemoveAt(2);

        WorkflowDiagramLayout.LeftToRight(model).Arrows.Select(arrow => arrow.Move).Should().Equal("Log");
        WorkflowDiagramLayout.Name(model).Should().Be("Workflow: Draft to Logged");
    }

    [Fact]
    public void TheHeavyFixture_HasNoOverlap_EveryStateOnce_EveryMoveNamedOnce()
    {
        var model = BuilderWorkflowModel.Parse(Heavy());

        var leftToRight = WorkflowDiagramLayout.LeftToRight(model);
        var topToBottom = WorkflowDiagramLayout.TopToBottom(model);
        AssertSound(model, leftToRight);
        AssertSound(model, topToBottom);

        leftToRight.Width.Should().Be(260 + (270 * 10), "eleven columns: State 12 is one move from the start, beside State 2");
        WorkflowDiagramLayout.FitClass(leftToRight).Should().Be("wd-fit-none", "no card holds it, so it runs top to bottom");
        topToBottom.Arrows.Count(arrow => arrow.InLane).Should().BeGreaterThan(0);
        topToBottom.Boxes.Select(box => box.X).Distinct().Should().ContainSingle("a move in a lane keeps one box a row, so no lane crosses a box");
        WorkflowDiagramLayout.Name(model).Should().Be("Workflow: State 1 to State 11 or State 12");
    }

    [Fact]
    public void AMoveBack_RunsInItsOwnLane_InBothDrawings()
    {
        var model = BuilderWorkflowModel.Parse("""
            { "version": 1, "initial_state": "draft",
              "states": [ { "key": "draft", "label": "Draft" }, { "key": "review", "label": "Review" }, { "key": "done", "label": "Done", "terminal": true } ],
              "transitions": [
                { "key": "submit", "from": "draft", "to": "review", "actor": "subject" },
                { "key": "return", "from": "review", "to": "draft", "actor": "role:Assessor" },
                { "key": "sign_off", "from": "review", "to": "done", "actor": "role:Assessor" } ] }
            """);

        var leftToRight = WorkflowDiagramLayout.LeftToRight(model);
        leftToRight.Arrows.Single(arrow => arrow.Move == "Return").InLane.Should().BeTrue();
        leftToRight.Height.Should().BeGreaterThan(116, "a lane runs below the boxes");
        WorkflowDiagramLayout.TopToBottom(model).Arrows.Single(arrow => arrow.Move == "Return").InLane.Should().BeTrue();
        AssertSound(model, leftToRight);
        AssertSound(model, WorkflowDiagramLayout.TopToBottom(model));
    }

    /// <summary>No two boxes overlap; each declared state has one box; each move has one named arrow a From it leaves.</summary>
    private static void AssertSound(BuilderWorkflowModel model, WorkflowDiagramDrawing drawing)
    {
        drawing.Boxes.Select(box => box.Key).Should().BeEquivalentTo(model.States.Select(state => state.Key));
        foreach (var (a, i) in drawing.Boxes.Select((box, i) => (box, i)))
        {
            foreach (var b in drawing.Boxes.Skip(i + 1))
            {
                var apart = a.X + a.Width <= b.X || b.X + b.Width <= a.X || a.Y + a.Height <= b.Y || b.Y + b.Height <= a.Y;
                apart.Should().BeTrue($"{a.Key} and {b.Key} must not overlap");
            }

            (a.X + a.Width).Should().BeLessThanOrEqualTo(drawing.Width);
            (a.Y + a.Height).Should().BeLessThanOrEqualTo(drawing.Height);
        }

        var expected = model.Moves.Sum(move => move.From.Count);
        drawing.Arrows.Should().HaveCount(expected);
        drawing.Shapes.Count(shape => shape.Class == "wd-move").Should().Be(expected, "each move's name once per arrow");
        drawing.Shapes.Count(shape => shape.Class == "wd-head").Should().Be(expected + 1, "one head an arrow, and the start's");
    }
}
