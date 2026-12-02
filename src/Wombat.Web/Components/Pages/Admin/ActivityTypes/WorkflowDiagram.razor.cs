using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

namespace Wombat.Web.Components.Pages.Admin.ActivityTypes;

/// <summary>The derived diagram's SVG, written element by element (Razor reserves &lt;text&gt;, which an SVG needs).</summary>
public partial class WorkflowDiagram
{
    /// <summary>One drawing: an SVG named by <paramref name="name" /> (S24), its class choosing when it shows.</summary>
    private static RenderFragment Drawing(WorkflowDiagramDrawing drawing, string css, string name) => builder =>
    {
        var width = WorkflowDiagramLayout.F(drawing.Width);
        var height = WorkflowDiagramLayout.F(drawing.Height);
        builder.OpenElement(0, "svg");
        builder.AddAttribute(1, "class", css);
        builder.AddAttribute(2, "role", "img");
        builder.AddAttribute(3, "aria-label", name);
        builder.AddAttribute(4, "width", width);
        builder.AddAttribute(5, "height", height);
        builder.AddAttribute(6, "viewBox", $"0 0 {width} {height}");
        foreach (var shape in drawing.Shapes)
        {
            Shape(builder, shape);
        }

        builder.CloseElement();
    };

    private static void Shape(RenderTreeBuilder builder, WorkflowDiagramShape shape)
    {
        // Fixed sequence numbers inside a loop's body: the element kinds differ, so each kind has its own range.
        switch (shape.Element)
        {
            case "rect":
                builder.OpenElement(100, "rect");
                builder.AddAttribute(101, "class", shape.Class);
                builder.AddAttribute(102, "x", WorkflowDiagramLayout.F(shape.X));
                builder.AddAttribute(103, "y", WorkflowDiagramLayout.F(shape.Y));
                builder.AddAttribute(104, "width", WorkflowDiagramLayout.F(shape.Width));
                builder.AddAttribute(105, "height", WorkflowDiagramLayout.F(shape.Height));
                builder.AddAttribute(106, "rx", WorkflowDiagramLayout.F(shape.Rx));
                builder.CloseElement();
                break;
            case "text":
                builder.OpenElement(200, "text");
                builder.AddAttribute(201, "class", shape.Class);
                builder.AddAttribute(202, "x", WorkflowDiagramLayout.F(shape.X));
                builder.AddAttribute(203, "y", WorkflowDiagramLayout.F(shape.Y));
                if (shape.Anchor is not null)
                {
                    builder.AddAttribute(204, "text-anchor", shape.Anchor);
                }

                builder.AddContent(205, shape.Text);
                builder.CloseElement();
                break;
            default:
                builder.OpenElement(300, "path");
                builder.AddAttribute(301, "class", shape.Class);
                builder.AddAttribute(302, "d", shape.D);
                builder.CloseElement();
                break;
        }
    }
}
