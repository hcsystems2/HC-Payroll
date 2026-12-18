using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using PdfSharp.Drawing;
using PdfSharp.Pdf;
using ReportRenderer.Formula;
using ReportRenderer.Models;

namespace ReportRenderer.Rendering;

// Renders a Crystal Reports layout (extracted to layout.json) against live ADO.NET data,
// without any dependency on the Crystal Reports runtime.
//
// Crystal lays a report out as a flat, ordered list of sections:
//   ReportHeader, PageHeader, GroupHeader x N (outermost to innermost),
//   Detail x M, GroupFooter x N (innermost to outermost), ReportFooter, PageFooter.
// The sections[] array in layout.json preserves this physical document order (the
// GroupHeaderSectionN / GroupFooterSectionN name suffixes do NOT reflect nesting depth --
// they're Crystal's internal creation-order ids -- so position in the array, paired
// against the equally-ordered groups[] array, is the only reliable signal for nesting).
// The engine below walks that list with an explicit per-level group stack instead of
// picking a single GroupHeader/Detail/GroupFooter like a flat (single-level) report would.
public class ReportRenderEngine
{
    private const double TwipsPerPoint = 20.0; // 1440 twips/inch, 72 points/inch -> 20 twips/point
    private const double MarginTwips = 240; // small right/bottom margin so content isn't clipped at the edge

    // Common Crystal/paper sizes in twips (portrait orientation); widest reports exceed
    // Letter/Legal and get a custom size sized to their content instead.
    private static readonly (double w, double h)[] StandardSizesPortrait =
    {
        (12240, 15840), // Letter
        (12240, 20160), // Legal
        (16838, 23811), // A3... (kept for completeness, unlikely to be hit)
    };

    private readonly ReportLayout _layout;
    private readonly DataSet _data;
    private readonly XFont _defaultFont = new("Arial", 7, XFontStyleEx.Regular);
    private readonly double _pageWidthTwips;
    private readonly double _pageHeightTwips;

    public ReportRenderEngine(ReportLayout layout, DataSet data)
    {
        _layout = layout;
        _data = data;
        (_pageWidthTwips, _pageHeightTwips) = DeterminePageSize(layout);
    }

    // The extracted layout.json carries no explicit page-size field, so the page is sized
    // from the widest/tallest section content (object left+width / cumulative section heights),
    // snapped up to a standard paper size when it fits one, or left as a custom size otherwise.
    private static (double width, double height) DeterminePageSize(ReportLayout layout)
    {
        double maxRight = 0;
        double totalHeight = 0;

        foreach (var section in layout.Sections)
        {
            totalHeight += section.Height;
            foreach (var obj in section.Objects)
            {
                double right = obj.Left + obj.Width;
                if (right > maxRight) maxRight = right;
            }
        }

        double contentWidth = maxRight + MarginTwips;
        double contentHeight = Math.Max(totalHeight * 1.5, 12000) + MarginTwips; // headroom for repeated Detail rows

        foreach (var (w, h) in StandardSizesPortrait)
        {
            if (contentWidth <= w) return (w, Math.Max(h, contentHeight));
            double wLandscape = h, hLandscape = w;
            if (contentWidth <= wLandscape) return (wLandscape, Math.Max(hLandscape, contentHeight));
        }

        // Wider than any standard size: custom page sized to content.
        return (contentWidth, contentHeight);
    }

    private class PageCursor
    {
        public PdfDocument Pdf;
        public PdfSharp.Pdf.PdfPage Page;
        public XGraphics Gfx;
        public double Y;
        public double PageWidthTwips;
        public double PageHeightTwips;
        public double PageFooterHeightTwips;

        public void NewPage()
        {
            Page = Pdf.AddPage();
            Page.Width = XUnit.FromPoint(PtFromTwips(PageWidthTwips));
            Page.Height = XUnit.FromPoint(PtFromTwips(PageHeightTwips));
            Gfx = XGraphics.FromPdfPage(Page);
            Y = 0;
        }

        public void EnsureRoom(double neededHeightTwips)
        {
            double bottomLimitPt = PtFromTwips(PageHeightTwips) - PtFromTwips(PageFooterHeightTwips);
            if (Y + PtFromTwips(neededHeightTwips) > bottomLimitPt)
                NewPage();
        }
    }

    public PdfDocument Render()
    {
        var pdf = new PdfDocument();
        var pageFooter = _layout.Sections.FirstOrDefault(s => s.Kind == "PageFooter");

        var cursor = new PageCursor
        {
            Pdf = pdf,
            PageWidthTwips = _pageWidthTwips,
            PageHeightTwips = _pageHeightTwips,
            PageFooterHeightTwips = pageFooter?.Height ?? 0,
        };
        cursor.NewPage();

        var sharedVars = new Dictionary<string, object>();
        var ctx = new EvalContext(_layout.Formulas, sharedVars);

        var rows = PrimaryRows();

        // Pair groups[] (outermost..innermost, in declaration order) with the GroupHeader
        // sections in document order -- see class remarks for why document order is used
        // instead of the GroupHeaderSectionN name suffix.
        var groupLevels = _layout.Groups
            .Select((g, i) => new GroupLevel { Index = i, ConditionField = g.ConditionField })
            .ToList();

        var tree = BuildGroupTree(rows, groupLevels, ctx);

        foreach (var section in _layout.Sections)
        {
            if (section.Kind == "ReportHeader" || section.Kind == "PageHeader")
            {
                cursor.EnsureRoom(section.Height);
                DrawSection(cursor, section, ctx);
            }
        }

        RenderNode(cursor, tree, 0, groupLevels, ctx);

        foreach (var section in _layout.Sections)
        {
            if (section.Kind == "ReportFooter")
            {
                cursor.EnsureRoom(section.Height);
                DrawSection(cursor, section, ctx);
            }
        }

        if (pageFooter != null)
            DrawSection(cursor, pageFooter, ctx, PtFromTwips(_pageHeightTwips) - PtFromTwips(pageFooter.Height));

        return pdf;
    }

    private class GroupLevel
    {
        public int Index;
        public string ConditionField;
    }

    // A node in the group tree: either an intermediate group level (Children populated)
    // or a leaf holding the detail rows for the innermost group (or ungrouped report).
    private class GroupNode
    {
        public DataRow RepresentativeRow; // first row of this group, for header/footer formula evaluation
        public DataRow LastRow;           // last row of this group, Crystal evaluates footers against the last record
        public List<GroupNode> Children;
        public List<DataRow> Rows; // only set on leaf nodes
    }

    private GroupNode BuildGroupTree(List<DataRow> rows, List<GroupLevel> levels, EvalContext ctx)
    {
        return BuildGroupLevel(rows, levels, 0, ctx);
    }

    private GroupNode BuildGroupLevel(List<DataRow> rows, List<GroupLevel> levels, int levelIdx, EvalContext ctx)
    {
        if (levelIdx >= levels.Count || rows.Count == 0)
        {
            return new GroupNode
            {
                RepresentativeRow = rows.Count > 0 ? rows[0] : null,
                LastRow = rows.Count > 0 ? rows[rows.Count - 1] : null,
                Rows = rows,
            };
        }

        var level = levels[levelIdx];

        // Bucket consecutive rows sharing the same group key (Crystal groups assume
        // pre-sorted data, like the original report's record-sort order).
        var buckets = new List<List<DataRow>>();
        string lastKey = null;
        foreach (var row in rows)
        {
            ctx.CurrentRow = row;
            string key = FormulaEvaluator.ToStr(FormulaEvaluator.Evaluate(level.ConditionField, ctx));
            if (buckets.Count == 0 || key != lastKey)
                buckets.Add(new List<DataRow>());
            buckets[buckets.Count - 1].Add(row);
            lastKey = key;
        }

        // Recurse into each bucket for the next nesting level.
        var children = new List<GroupNode>();
        foreach (var bucket in buckets)
        {
            var childNode = BuildGroupLevel(bucket, levels, levelIdx + 1, ctx);
            childNode.RepresentativeRow = bucket[0];
            childNode.LastRow = bucket[bucket.Count - 1];
            children.Add(childNode);
        }

        return new GroupNode
        {
            RepresentativeRow = rows[0],
            LastRow = rows[rows.Count - 1],
            Children = children,
        };
    }

    private void RenderNode(PageCursor cursor, GroupNode node, int levelIdx, List<GroupLevel> levels, EvalContext ctx)
    {
        if (node.Children != null)
        {
            foreach (var child in node.Children)
            {
                ctx.CurrentRow = child.RepresentativeRow;
                DrawSectionsAt(cursor, "GroupHeader", levelIdx, ctx);

                RenderNode(cursor, child, levelIdx + 1, levels, ctx);

                ctx.CurrentRow = child.LastRow;
                DrawSectionsAt(cursor, "GroupFooter", levelIdx, ctx);
            }
        }
        else if (node.Rows != null)
        {
            var detailSections = _layout.Sections.Where(s => s.Kind == "Detail").ToList();
            foreach (var row in node.Rows)
            {
                ctx.CurrentRow = row;
                foreach (var detail in detailSections)
                {
                    cursor.EnsureRoom(detail.Height);
                    DrawSection(cursor, detail, ctx);
                }
            }
        }
    }

    // Draws every GroupHeader/GroupFooter section whose position in the document-ordered
    // sections[] list corresponds to the given nesting level. Since GroupHeaderSectionN
    // naming doesn't track depth (see class remarks), level membership is derived from
    // the Nth GroupHeader/GroupFooter encountered in document order, counting from the
    // front for headers (outermost first) and from the back for footers (outermost last).
    private void DrawSectionsAt(PageCursor cursor, string kind, int levelIdx, EvalContext ctx)
    {
        if (kind == "GroupHeader")
        {
            var headers = _layout.Sections.Where(s => s.Kind == "GroupHeader").ToList();
            if (levelIdx < headers.Count)
            {
                var section = headers[levelIdx];
                cursor.EnsureRoom(section.Height);
                DrawSection(cursor, section, ctx);
            }
        }
        else // GroupFooter: innermost level's footer is first in document order among footers
        {
            var footers = _layout.Sections.Where(s => s.Kind == "GroupFooter").ToList();
            int fromEnd = footers.Count - 1 - levelIdx;
            if (fromEnd >= 0 && fromEnd < footers.Count)
            {
                var section = footers[fromEnd];
                cursor.EnsureRoom(section.Height);
                DrawSection(cursor, section, ctx);
            }
        }
    }

    private List<DataRow> PrimaryRows()
    {
        // Heuristic: the "primary" / detail driving table is the one referenced by the
        // Detail section's FieldObjects most often, falling back to the first table listed.
        var detailSections = _layout.Sections.Where(s => s.Kind == "Detail").ToList();
        string tableName = null;
        if (detailSections.Count > 0)
        {
            tableName = detailSections
                .SelectMany(d => d.Objects)
                .Where(o => o.Kind == "FieldObject" && o.DataSource != null && o.DataSource.Contains("DatabaseFieldDefinition"))
                .Select(o => ExtractTable(o.FieldName))
                .Where(t => t != null)
                .GroupBy(t => t)
                .OrderByDescending(g => g.Count())
                .Select(g => g.Key)
                .FirstOrDefault();
        }
        tableName ??= _layout.Tables.FirstOrDefault()?.Name;

        if (tableName != null && _data.Tables.Contains(tableName))
            return _data.Tables[tableName].Rows.Cast<DataRow>().ToList();

        return new List<DataRow>();
    }

    private static string ExtractTable(string fieldRef)
    {
        if (string.IsNullOrEmpty(fieldRef)) return null;
        var inner = fieldRef.Trim('{', '}');
        var parts = inner.Split('.');
        return parts.Length > 1 ? parts[0] : null;
    }

    private void DrawSection(PageCursor cursor, ReportSection section, EvalContext ctx)
    {
        foreach (var obj in section.Objects)
            DrawObject(cursor.Gfx, obj, ctx, cursor.Y);
        cursor.Y += PtFromTwips(section.Height);
    }

    // Draws a section at an explicit y (points), without advancing the cursor -- used for
    // the page footer, which is pinned to the bottom of the page rather than flowing.
    private void DrawSection(PageCursor cursor, ReportSection section, EvalContext ctx, double yPt)
    {
        foreach (var obj in section.Objects)
            DrawObject(cursor.Gfx, obj, ctx, yPt);
    }

    private void DrawObject(XGraphics gfx, ReportObject obj, EvalContext ctx, double sectionTopPt)
    {
        double x = PtFromTwips(obj.Left);
        double y = sectionTopPt + PtFromTwips(obj.Top);
        double w = PtFromTwips(obj.Width);
        double h = PtFromTwips(obj.Height);
        var rect = new XRect(x, y, w, h);

        switch (obj.Kind)
        {
            case "TextObject":
            case "FieldHeadingObject":
                DrawClippedText(gfx, obj.Text ?? "", rect);
                break;

            case "FieldObject":
            {
                var value = ResolveFieldObject(obj, ctx);
                DrawClippedText(gfx, FormulaEvaluator.ToStr(value), rect);
                break;
            }

            case "LineObject":
                gfx.DrawLine(XPens.Black, (float)x, (float)y, (float)(x + w), (float)(y + h));
                break;

            case "BoxObject":
                gfx.DrawRectangle(XPens.Black, rect);
                break;

            case "PictureObject":
            case "SubreportObject":
                // Not handled in the proof of concept.
                break;
        }
    }

    // Crystal Reports clips text objects to their own bounding box; PdfSharp's DrawString
    // does not, so long header labels bleed into neighboring objects without this.
    private void DrawClippedText(XGraphics gfx, string text, XRect rect)
    {
        gfx.Save();
        gfx.IntersectClip(rect);
        gfx.DrawString(text, _defaultFont, XBrushes.Black, rect, XStringFormats.TopLeft);
        gfx.Restore();
    }

    private object ResolveFieldObject(ReportObject obj, EvalContext ctx)
    {
        if (obj.DataSource != null && obj.DataSource.Contains("FormulaFieldDefinition"))
        {
            var name = obj.FieldName.Trim('{', '}', '@');
            return ctx.GetFormula(name);
        }

        var inner = obj.FieldName.Trim('{', '}');
        var parts = inner.Split('.');
        string table = parts.Length > 1 ? parts[0] : null;
        string field = parts.Length > 1 ? parts[1] : parts[0];
        return ctx.GetField(table, field);
    }

    private static double PtFromTwips(double twips) => twips / TwipsPerPoint;
}
