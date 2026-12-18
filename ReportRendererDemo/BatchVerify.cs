using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using ReportRenderer.Models;
using ReportRenderer.Rendering;

namespace ReportRendererDemo;

// Drives the renderer against every extracted layout.json with generic synthetic data,
// to find which reports the current engine can't handle yet (missing features, not
// per-report schema correctness -- that's covered later once real data is wired in).
public static class BatchVerify
{
    public static void Run(string layoutDir, string outDir)
    {
        Directory.CreateDirectory(outDir);
        var files = Directory.GetFiles(layoutDir, "*.layout.json").OrderBy(f => f).ToList();

        var results = new List<(string File, bool Ok, string Error)>();

        foreach (var file in files)
        {
            string name = Path.GetFileNameWithoutExtension(Path.GetFileNameWithoutExtension(file));
            try
            {
                var layout = LayoutLoader.Load(file);
                var data = BuildGenericData(layout);
                var engine = new ReportRenderEngine(layout, data);
                var pdf = engine.Render();
                pdf.Save(Path.Combine(outDir, name + ".pdf"));
                results.Add((name, true, null));
            }
            catch (Exception ex)
            {
                results.Add((name, false, ex.GetType().Name + ": " + ex.Message));
            }
        }

        int ok = results.Count(r => r.Ok);
        Console.WriteLine($"{ok}/{results.Count} rendered without exceptions.\n");

        foreach (var r in results.Where(r => !r.Ok))
            Console.WriteLine($"FAIL  {r.File}: {r.Error}");

        File.WriteAllLines(Path.Combine(outDir, "_results.txt"),
            results.Select(r => $"{(r.Ok ? "OK  " : "FAIL")}  {r.File}" + (r.Error != null ? $" :: {r.Error}" : "")));
    }

    // Builds a DataSet with one table per entry in layout.Tables, each containing every
    // field referenced by FieldObjects/formulas for that table, typed as string/double
    // generically, with a couple of sample rows so grouping/detail loops have something
    // to iterate. This is intentionally schema-agnostic -- the goal here is to exercise
    // the renderer's control flow (sections, groups, formulas), not validate real data shapes.
    private static DataSet BuildGenericData(ReportLayout layout)
    {
        var ds = new DataSet();
        var fieldsByTable = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);

        void Track(string tableField)
        {
            if (string.IsNullOrEmpty(tableField)) return;
            var inner = tableField.Trim('{', '}');
            if (inner.StartsWith("@") || inner.StartsWith("#")) return; // formula / shared var, not a db field
            var parts = inner.Split('.');
            if (parts.Length != 2) return;
            if (!fieldsByTable.TryGetValue(parts[0], out var set))
            {
                set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                fieldsByTable[parts[0]] = set;
            }
            set.Add(parts[1]);
        }

        foreach (var section in layout.Sections)
            foreach (var obj in section.Objects)
                if (obj.Kind == "FieldObject")
                    Track(obj.FieldName);

        foreach (var formula in layout.Formulas)
        {
            if (string.IsNullOrEmpty(formula.Text)) continue;
            foreach (System.Text.RegularExpressions.Match m in
                     System.Text.RegularExpressions.Regex.Matches(formula.Text, @"\{[A-Za-z0-9_]+\.[A-Za-z0-9_]+\}"))
                Track(m.Value);
        }

        foreach (var table in layout.Tables)
            if (!fieldsByTable.ContainsKey(table.Name))
                fieldsByTable[table.Name] = new HashSet<string>();

        foreach (var kvp in fieldsByTable)
        {
            var dt = new DataTable(kvp.Key);
            foreach (var field in kvp.Value)
                dt.Columns.Add(field, typeof(string));
            if (dt.Columns.Count == 0)
                dt.Columns.Add("_placeholder", typeof(string));

            for (int i = 0; i < 2; i++)
            {
                var row = dt.NewRow();
                foreach (DataColumn col in dt.Columns)
                    row[col] = IsLikelyNumeric(col.ColumnName) ? (i + 1) * 100 + "" : $"Sample{i + 1}";
                dt.Rows.Add(row);
            }
            ds.Tables.Add(dt);
        }

        return ds;
    }

    private static bool IsLikelyNumeric(string fieldName)
    {
        string[] numericHints = { "amount", "total", "salary", "tax", "rate", "qty", "hours", "days", "benefit", "contribution", "due", "withheld", "pay", "code", "balance", "loan" };
        return numericHints.Any(h => fieldName.ToLowerInvariant().Contains(h));
    }
}
