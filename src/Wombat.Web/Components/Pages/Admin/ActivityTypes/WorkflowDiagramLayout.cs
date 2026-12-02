using System.Globalization;
using Wombat.Domain.Activities.Workflow;

namespace Wombat.Web.Components.Pages.Admin.ActivityTypes;

/// <summary>One box of a drawing: a declared state, where it is drawn.</summary>
public sealed record WorkflowDiagramBox(string Key, string Label, double X, double Y, double Width, double Height, bool Final, bool Apart, bool Start);

/// <summary>One arrow of a drawing: a move from one state to another, its name and where the name stands.</summary>
public sealed record WorkflowDiagramArrow(string Move, string From, string To, bool InLane, double LabelX, double LabelY);

/// <summary>One SVG element, as the component writes it: a path, a rect or a text, with its class.</summary>
public sealed record WorkflowDiagramShape(string Element, string Class, string? D = null, double X = 0, double Y = 0, double Width = 0, double Height = 0, double Rx = 0, string? Anchor = null, string? Text = null);

/// <summary>A drawing: its size, its boxes and arrows (for the tests), and the shapes to write in order.</summary>
public sealed record WorkflowDiagramDrawing(
    double Width,
    double Height,
    IReadOnlyList<WorkflowDiagramBox> Boxes,
    IReadOnlyList<WorkflowDiagramArrow> Arrows,
    IReadOnlyList<WorkflowDiagramShape> Shapes);

/// <summary>
/// The derived diagram's layout (flow 21, T420, Q2, A1, M3, S24): pure C#, from the model, never stored. Two drawings of
/// one workflow: <see cref="LeftToRight" /> and <see cref="TopToBottom" />; the page shows the first where its width fits
/// the card at 1:1, else the second, by a container query (the card's width is not known on the server), and never scales
/// or scrolls either.
/// </summary>
/// <remarks>
/// <para>A1's numbers. Left to right: box 150 × 56, column pitch 270, row pitch 100, the first box at (70, 30); columns by
/// the fewest moves from the start, the start alone in the first, states in table order down a column; a state no move
/// reaches in a column after the last, dashed, "no move reaches it". Top to bottom: box 128 × 56, column pitch 148, row
/// gap 60, the first box at (12, 44); rows by the fewest moves, the start alone on top, at most two boxes a row (a row that
/// does not fit split into two of the same distance), and one a row wherever a move needs a lane, so no lane crosses a
/// box.</para>
/// <para>A move to the next column (row) is a straight arrow, its name at 45% of it (beside it); a move down its own column
/// (row) to the next box straight down. Any other move (back, to itself, skipping a column or a row) runs in its own
/// lane: left to right through the gaps between columns and below the boxes, 24 apart; top to bottom to the right of the
/// boxes, 12 apart, from 14 px past them plus the room its name needs (at most 56 px, as a 308 px card allows). Each
/// move's name stands once per arrow; a move from two states draws two arrows. Undeclared states are not drawn, nor a
/// move to or from one.</para>
/// </remarks>
public static class WorkflowDiagramLayout
{
    // Left to right (A1).
    private const double LrBoxWidth = 150;
    private const double LrBoxHeight = 56;
    private const double LrColumnPitch = 270;
    private const double LrRowPitch = 100;
    private const double LrLeft = 70;
    private const double LrTop = 30;
    private const double LrLaneGap = 24;

    // Top to bottom (A1).
    private const double TbBoxWidth = 128;
    private const double TbBoxHeight = 56;
    private const double TbColumnPitch = 148;
    private const double TbRowPitch = 116;
    private const double TbLeft = 12;
    private const double TbTop = 44;
    private const double TbLaneGap = 12;
    private const double TbNameRoom = 56;

    /// <summary>The narrowest card the top-to-bottom drawing is laid out for: 390 px less the page's gutters (R3-0-check-2).</summary>
    public const double NarrowestCard = 308;

    /// <summary>
    /// The narrowest figure the page gives the diagram: 320px (WCAG's reflow width) less the page's gutters (2 × 16) and the
    /// card's padding (2 × 25). The render sweep (T420) measured a 308px card at 390 only: a 360px phone gives the figure
    /// 278px, a 641px window beside the sidebar 285px, and at 320 a drawing laid out for 308 took the page sideways.
    /// </summary>
    public const double NarrowestReflowCard = 238;

    /// <summary>The left-to-right widths the stylesheet's container queries know, by bucket (<c>wd-fit-1</c> … <c>wd-fit-4</c>).</summary>
    public static readonly IReadOnlyList<double> FitWidths = [260, 530, 800, 1070];

    /// <summary>
    /// The figure's class choosing the drawing: <c>wd-fit-‹n›</c> for the smallest bucket that holds the left-to-right
    /// width, so the stylesheet shows it from that card width up; <c>wd-fit-none</c> when no card holds it.
    /// </summary>
    public static string FitClass(WorkflowDiagramDrawing leftToRight)
    {
        for (var i = 0; i < FitWidths.Count; i++)
        {
            if (leftToRight.Width <= FitWidths[i])
            {
                return string.Create(CultureInfo.InvariantCulture, $"wd-fit-{i + 1}");
            }
        }

        return "wd-fit-none";
    }

    /// <summary>
    /// S24: the SVG's name, "Workflow: ‹start› to ‹the final states and those no move leaves›", in table order; null when
    /// nothing is declared.
    /// </summary>
    public static string? Name(BuilderWorkflowModel model)
    {
        var graph = Graph.Of(model);
        if (graph.States.Count == 0)
        {
            return null;
        }

        var start = graph.Start?.Label ?? model.StartKey.Trim();
        var ends = graph.States
            .Where(state => state.Final || !graph.Edges.Any(edge => ReferenceEquals(edge.From, state)))
            .Select(state => state.Label)
            .ToList();
        return WorkflowEditorWords.DiagramName(start, ends);
    }

    /// <summary>The drawing left to right (A1).</summary>
    public static WorkflowDiagramDrawing LeftToRight(BuilderWorkflowModel model)
    {
        var graph = Graph.Of(model);
        var columns = graph.Layers();
        var place = new Dictionary<Node, (int Column, int Row)>();
        for (var c = 0; c < columns.Count; c++)
        {
            for (var r = 0; r < columns[c].Count; r++)
            {
                place[columns[c][r]] = (c, r);
            }
        }

        var rows = columns.Count == 0 ? 0 : columns.Max(column => column.Count);
        var boxes = graph.States.Select(state =>
        {
            var (c, r) = place[state];
            return Box(state, LrLeft + (c * LrColumnPitch), LrTop + (r * LrRowPitch), LrBoxWidth, LrBoxHeight);
        }).ToList();
        var boxOf = new Dictionary<Node, WorkflowDiagramBox>();
        for (var i = 0; i < boxes.Count; i++)
        {
            boxOf[graph.States[i]] = boxes[i];
        }

        var shapes = new List<WorkflowDiagramShape>();
        var arrows = new List<WorkflowDiagramArrow>();
        var boxesBottom = LrTop + (Math.Max(rows, 1) - 1) * LrRowPitch + LrBoxHeight;
        var width = LrLeft + (Math.Max(columns.Count, 1) - 1) * LrColumnPitch + LrBoxWidth + 40;

        if (graph.Start is { } start && boxOf.TryGetValue(start, out var startBox))
        {
            var mid = startBox.Y + (LrBoxHeight / 2);
            shapes.Add(Path("wd-edge", $"M14,{F(mid)} L62,{F(mid)}"));
            shapes.Add(Path("wd-head", $"M62,{F(mid - 5)} L70,{F(mid)} L62,{F(mid + 5)} Z"));
            shapes.Add(Text("wd-tag", 12, mid - 8, null, WorkflowEditorWords.StartTag));
        }

        var lane = 0;
        var outCount = new Dictionary<Node, int>();
        var labels = new List<WorkflowDiagramShape>();
        foreach (var edge in graph.Edges)
        {
            var from = boxOf[edge.From];
            var to = boxOf[edge.To];
            var (fc, fr) = place[edge.From];
            var (tc, tr) = place[edge.To];
            if (tc == fc + 1)
            {
                var (sx, sy) = (from.X + LrBoxWidth, from.Y + (LrBoxHeight / 2));
                var (tx, ty) = (to.X, to.Y + (LrBoxHeight / 2));
                AddStraight(shapes, sx, sy, tx, ty);
                var (lx, ly) = (sx + ((tx - sx) * 0.45), sy + ((ty - sy) * 0.45) - 6);
                labels.Add(Text("wd-move", Math.Round(lx), Math.Round(ly), "middle", edge.Name));
                arrows.Add(new WorkflowDiagramArrow(edge.Name, edge.From.Key, edge.To.Key, false, Math.Round(lx), Math.Round(ly)));
            }
            else if (tc == fc && tr == fr + 1)
            {
                var x = from.X + (LrBoxWidth / 2);
                var (sy, ty) = (from.Y + LrBoxHeight, to.Y);
                AddStraight(shapes, x, sy, x, ty);
                var ly = ((sy + ty) / 2) + 4;
                labels.Add(Text("wd-move", x + 8, ly, "start", edge.Name));
                arrows.Add(new WorkflowDiagramArrow(edge.Name, edge.From.Key, edge.To.Key, false, x + 8, ly));
            }
            else
            {
                // Its own lane: out of the source's right side into the gap, down below the boxes, along, up the gap left
                // of the target, and into its left side. Gaps hold no box, so no lane crosses one.
                var k = lane++;
                var n = outCount.TryGetValue(edge.From, out var seen) ? seen : 0;
                outCount[edge.From] = n + 1;
                var offset = 10 + (6 * (n % 4));
                var sy = from.Y + (LrBoxHeight / 2) + offset;
                var ty = to.Y + (LrBoxHeight / 2) + offset;
                var sx = from.X + LrBoxWidth;
                var gapOut = sx + 16 + (6 * (k % 8));
                var gapIn = to.X - 16 - (6 * (k % 8));
                var laneY = boxesBottom + (LrLaneGap * (k + 1));
                shapes.Add(Path(
                    "wd-edge",
                    $"M{F(sx)},{F(sy)} L{F(gapOut)},{F(sy)} L{F(gapOut)},{F(laneY)} L{F(gapIn)},{F(laneY)} L{F(gapIn)},{F(ty)} L{F(to.X - 8)},{F(ty)}"));
                shapes.Add(Path("wd-head", $"M{F(to.X)},{F(ty)} L{F(to.X - 9)},{F(ty - 5)} L{F(to.X - 9)},{F(ty + 5)} Z"));
                var lx = gapOut + 4;
                var ly = laneY - 4;
                labels.Add(Text("wd-move", lx, ly, "start", edge.Name));
                arrows.Add(new WorkflowDiagramArrow(edge.Name, edge.From.Key, edge.To.Key, true, lx, ly));
                width = Math.Max(width, gapOut + 12);
            }
        }

        foreach (var box in boxes)
        {
            AddBox(shapes, box);
        }

        shapes.AddRange(FitNames(labels, width));
        var height = boxesBottom + (lane == 0 ? 30 : (LrLaneGap * lane) + 14);
        return new WorkflowDiagramDrawing(width, height, boxes, arrows, shapes);
    }

    /// <summary>The drawing top to bottom (A1), laid out for the narrowest card.</summary>
    public static WorkflowDiagramDrawing TopToBottom(BuilderWorkflowModel model)
    {
        var graph = Graph.Of(model);
        var two = TopToBottom(graph, 2, NarrowestCard);
        return two.Arrows.Any(arrow => arrow.InLane) || two.Width > NarrowestCard ? TopToBottom(graph, 1, NarrowestCard) : two;
    }

    /// <summary>
    /// The drawing top to bottom for a figure under 308px (the render sweep, T420): one box a row, its lanes' names given the
    /// room <see cref="NarrowestReflowCard" /> allows. Null where <paramref name="topToBottom" /> already fits that card, so
    /// the page draws it only where it differs; the stylesheet shows it in place of <paramref name="topToBottom" /> while
    /// the figure is under 308px.
    /// </summary>
    public static WorkflowDiagramDrawing? TopToBottomNarrow(BuilderWorkflowModel model, WorkflowDiagramDrawing topToBottom)
        => topToBottom.Width <= NarrowestReflowCard ? null : TopToBottom(Graph.Of(model), 1, NarrowestReflowCard);

    private static WorkflowDiagramDrawing TopToBottom(Graph graph, int perRow, double card)
    {
        var rows = new List<List<Node>>();
        foreach (var layer in graph.Layers())
        {
            rows.AddRange(layer.Chunk(perRow).Select(chunk => chunk.ToList()));
        }

        var place = new Dictionary<Node, (int Row, int Column)>();
        for (var r = 0; r < rows.Count; r++)
        {
            for (var c = 0; c < rows[r].Count; c++)
            {
                place[rows[r][c]] = (r, c);
            }
        }

        var boxes = graph.States.Select(state =>
        {
            var (r, c) = place[state];
            return Box(state, TbLeft + (c * TbColumnPitch), TbTop + (r * TbRowPitch), TbBoxWidth, TbBoxHeight);
        }).ToList();
        var boxOf = new Dictionary<Node, WorkflowDiagramBox>();
        for (var i = 0; i < boxes.Count; i++)
        {
            boxOf[graph.States[i]] = boxes[i];
        }

        var usedColumns = rows.Count == 0 ? 1 : rows.Max(row => row.Count);
        var contentRight = TbLeft + ((usedColumns - 1) * TbColumnPitch) + TbBoxWidth;

        // Which moves take a lane, and how many leave and enter each box by one, to spread them down its right side.
        var laneEdges = graph.Edges.Where(edge =>
        {
            var (fr, fc) = place[edge.From];
            var (tr, tc) = place[edge.To];
            return !(tr == fr + 1 || (tr == fr && Math.Abs(tc - fc) == 1));
        }).ToList();
        var lanes = laneEdges.Count;
        var nameRoom = lanes == 0 ? 0 : Math.Clamp(card - 12 - (contentRight + 14 + (TbLaneGap * (lanes - 1))), 0, TbNameRoom);
        var firstLane = contentRight + 14 + nameRoom;

        var shapes = new List<WorkflowDiagramShape>();
        var arrows = new List<WorkflowDiagramArrow>();
        var labels = new List<WorkflowDiagramShape>();

        if (graph.Start is { } start && boxOf.TryGetValue(start, out var startBox))
        {
            var x = startBox.X + (TbBoxWidth / 2);
            shapes.Add(Path("wd-edge", $"M{F(x)},8 L{F(x)},36"));
            shapes.Add(Path("wd-head", $"M{F(x - 5)},36 L{F(x)},44 L{F(x + 5)},36 Z"));
            shapes.Add(Text("wd-tag", x + 8, 22, null, WorkflowEditorWords.StartTag));
        }

        var leaving = laneEdges.GroupBy(edge => edge.From).ToDictionary(group => group.Key, group => group.ToList());
        var entering = laneEdges.GroupBy(edge => edge.To).ToDictionary(group => group.Key, group => group.ToList());

        var lane = 0;
        foreach (var edge in graph.Edges)
        {
            var from = boxOf[edge.From];
            var to = boxOf[edge.To];
            var (fr, fc) = place[edge.From];
            var (tr, tc) = place[edge.To];
            if (tr == fr + 1)
            {
                var (sx, sy) = (from.X + (TbBoxWidth / 2), from.Y + TbBoxHeight);
                var (tx, ty) = (to.X + (TbBoxWidth / 2), to.Y);
                AddStraight(shapes, sx, sy, tx, ty);
                double lx, ly;
                if (Math.Abs(tx - sx) < 0.5)
                {
                    (lx, ly) = (sx + 8, ((sy + ty) / 2) + 4);
                }
                else
                {
                    (lx, ly) = (Math.Round(sx + ((tx - sx) * 0.75)), Math.Round(sy + ((ty - sy) * 0.7)));
                }

                labels.Add(Text("wd-move", lx, ly, "start", edge.Name));
                arrows.Add(new WorkflowDiagramArrow(edge.Name, edge.From.Key, edge.To.Key, false, lx, ly));
            }
            else if (tr == fr && Math.Abs(tc - fc) == 1)
            {
                var y = from.Y + (TbBoxHeight / 2);
                var (sx, tx) = tc > fc ? (from.X + TbBoxWidth, to.X) : (from.X, to.X + TbBoxWidth);
                AddStraight(shapes, sx, y, tx, y);
                var lx = (sx + tx) / 2;
                labels.Add(Text("wd-move", lx, y - 6, "middle", edge.Name));
                arrows.Add(new WorkflowDiagramArrow(edge.Name, edge.From.Key, edge.To.Key, false, lx, y - 6));
            }
            else
            {
                var k = lane++;
                var x = firstLane + (TbLaneGap * k);
                var outs = leaving[edge.From];
                var ins = entering[edge.To];
                var sy = from.Y + (TbBoxHeight * (outs.IndexOf(edge) + 1) / (outs.Count + 1));
                var ty = to.Y + (TbBoxHeight * (ins.IndexOf(edge) + 1) / (ins.Count + 1));
                if (ReferenceEquals(edge.From, edge.To) && Math.Abs(sy - ty) < 1)
                {
                    ty = sy + 12;
                }

                var right = from.X + TbBoxWidth;
                var targetRight = to.X + TbBoxWidth;
                shapes.Add(Path(
                    "wd-edge",
                    $"M{F(right)},{F(sy)} L{F(x)},{F(sy)} L{F(x)},{F(ty)} L{F(targetRight + 8)},{F(ty)}"));
                shapes.Add(Path("wd-head", $"M{F(targetRight)},{F(ty)} L{F(targetRight + 9)},{F(ty + 5)} L{F(targetRight + 9)},{F(ty - 5)} Z"));
                var lx = right + 4;
                var ly = sy - 3;
                labels.Add(Text("wd-move", lx, ly, "start", edge.Name));
                arrows.Add(new WorkflowDiagramArrow(edge.Name, edge.From.Key, edge.To.Key, true, lx, ly));
            }
        }

        foreach (var box in boxes)
        {
            AddBox(shapes, box);
        }

        var width = lanes == 0 ? contentRight + 8 : firstLane + (TbLaneGap * (lanes - 1)) + 12;
        shapes.AddRange(FitNames(labels, width));
        var height = TbTop + ((Math.Max(rows.Count, 1) - 1) * TbRowPitch) + TbBoxHeight + 16;
        return new WorkflowDiagramDrawing(width, height, boxes, arrows, shapes);
    }

    // ---- drawing ----

    /// <summary>
    /// A move's name at 13px takes at most this much a character (Source Sans 3 averages 5.3px; capitals and digits are
    /// wider), so a name cut to its room by this estimate never runs past the drawing's edge.
    /// </summary>
    public const double MoveNameCharWidth = 6.5;

    /// <summary>
    /// Each move's name cut, with "…", to the room between where it stands and the drawing's edge (the render sweep, T420:
    /// a 12-state workflow's long names ran past its 308px drawing and were clipped mid-word, "Withdraw the activity and
    /// clos"). The tables above are the words; the drawing names a move only as far as it fits.
    /// </summary>
    private static IEnumerable<WorkflowDiagramShape> FitNames(IEnumerable<WorkflowDiagramShape> labels, double width)
        => labels.Select(label =>
        {
            var room = label.Anchor == "middle" ? 2 * Math.Min(label.X, width - label.X) : width - label.X - 2;
            return label with { Text = FitName(label.Text ?? string.Empty, room) };
        });

    /// <summary>A name cut to <paramref name="room" /> px by <see cref="MoveNameCharWidth" />, ending "…" when cut.</summary>
    public static string FitName(string name, double room)
    {
        var fits = (int)Math.Floor(room / MoveNameCharWidth);
        if (name.Length <= fits)
        {
            return name;
        }

        return fits <= 1 ? "…" : string.Concat(name.AsSpan(0, fits - 1).TrimEnd(), "…");
    }

    private static WorkflowDiagramBox Box(Node state, double x, double y, double width, double height)
        => new(state.Key, state.Label, x, y, width, height, state.Final, state.Apart, state.Start);

    private static void AddBox(List<WorkflowDiagramShape> shapes, WorkflowDiagramBox box)
    {
        shapes.Add(new WorkflowDiagramShape("rect", box.Apart ? "wd-box wd-box--apart" : "wd-box", X: box.X, Y: box.Y, Width: box.Width, Height: box.Height, Rx: 6));
        if (box.Final)
        {
            shapes.Add(new WorkflowDiagramShape("rect", "wd-box wd-box--final", X: box.X + 4, Y: box.Y + 4, Width: box.Width - 8, Height: box.Height - 8, Rx: 4));
        }

        var centre = box.X + (box.Width / 2);
        var tag = box.Final ? WorkflowEditorWords.FinalTag : box.Apart ? WorkflowEditorWords.ApartTag : null;
        shapes.Add(Text("wd-label", centre, box.Y + (tag is null ? 33 : 26), "middle", box.Label));
        if (tag is not null)
        {
            shapes.Add(Text("wd-tag", centre, box.Y + 43, "middle", tag));
        }
    }

    /// <summary>A straight arrow from (sx, sy) to its head's tip at (tx, ty), the line ending where the head begins.</summary>
    private static void AddStraight(List<WorkflowDiagramShape> shapes, double sx, double sy, double tx, double ty)
    {
        var (dx, dy) = (tx - sx, ty - sy);
        var length = Math.Sqrt((dx * dx) + (dy * dy));
        var (ux, uy) = length == 0 ? (1d, 0d) : (dx / length, dy / length);
        shapes.Add(Path("wd-edge", $"M{F(sx)},{F(sy)} L{F(tx - (8 * ux))},{F(ty - (8 * uy))}"));
        var (bx, by) = (tx - (9 * ux), ty - (9 * uy));
        var (px, py) = (-uy * 5, ux * 5);
        shapes.Add(Path("wd-head", $"M{F(tx)},{F(ty)} L{F(bx + px)},{F(by + py)} L{F(bx - px)},{F(by - py)} Z"));
    }

    private static WorkflowDiagramShape Path(string css, string d) => new("path", css, D: d);

    private static WorkflowDiagramShape Text(string css, double x, double y, string? anchor, string text)
        => new("text", css, X: x, Y: y, Anchor: anchor, Text: text);

    /// <summary>A number as SVG writes it: invariant, at most one decimal.</summary>
    public static string F(double value) => Math.Round(value, 1).ToString("0.#", CultureInfo.InvariantCulture);

    // ---- the graph: declared states, and the moves between them ----

    private sealed class Node
    {
        public required string Key { get; init; }

        public required string Label { get; init; }

        public bool Final { get; init; }

        public bool Start { get; set; }

        public bool Apart { get; set; }

        public int Distance { get; set; } = -1;
    }

    /// <summary>One arrow's move: a class, so two moves alike are two arrows.</summary>
    private sealed class Edge(string name, Node from, Node to)
    {
        public string Name { get; } = name;

        public Node From { get; } = from;

        public Node To { get; } = to;
    }

    private sealed class Graph
    {
        public List<Node> States { get; } = [];

        public List<Edge> Edges { get; } = [];

        public Node? Start { get; private set; }

        public static Graph Of(BuilderWorkflowModel model)
        {
            var graph = new Graph();
            var byKey = new Dictionary<string, Node>(StringComparer.Ordinal);
            foreach (var state in model.States)
            {
                var key = state.Key.Trim();
                var node = new Node
                {
                    Key = key,
                    Label = string.IsNullOrWhiteSpace(state.Label) ? key : state.Label.Trim(),
                    Final = state.Final
                };
                graph.States.Add(node);
                if (key.Length > 0)
                {
                    byKey.TryAdd(key, node);
                }
            }

            foreach (var move in model.Moves)
            {
                var key = move.Key.Trim();
                var name = key.Length == 0 ? key : WorkflowTransition.LabelFor(key);
                if (move.To is null || !byKey.TryGetValue(move.To.Trim(), out var to))
                {
                    continue;
                }

                foreach (var fromKey in move.From.Select(from => from.Trim()).Distinct(StringComparer.Ordinal))
                {
                    if (byKey.TryGetValue(fromKey, out var from))
                    {
                        graph.Edges.Add(new Edge(name, from, to));
                    }
                }
            }

            if (byKey.TryGetValue(model.StartKey.Trim(), out var start))
            {
                graph.Start = start;
                start.Start = true;
                start.Distance = 0;
                var queue = new Queue<Node>([start]);
                while (queue.Count > 0)
                {
                    var node = queue.Dequeue();
                    foreach (var edge in graph.Edges.Where(edge => ReferenceEquals(edge.From, node) && edge.To.Distance < 0))
                    {
                        edge.To.Distance = node.Distance + 1;
                        queue.Enqueue(edge.To);
                    }
                }
            }

            foreach (var node in graph.States.Where(node => node.Distance < 0))
            {
                node.Apart = true;
            }

            return graph;
        }

        /// <summary>The states by the fewest moves from the start, in table order; those no move reaches after the last.</summary>
        public List<List<Node>> Layers()
        {
            var layers = States.Where(node => !node.Apart)
                .GroupBy(node => node.Distance)
                .OrderBy(group => group.Key)
                .Select(group => group.ToList())
                .ToList();
            var apart = States.Where(node => node.Apart).ToList();
            if (apart.Count > 0)
            {
                layers.Add(apart);
            }

            return layers;
        }
    }
}
