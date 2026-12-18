using System;
using System.Collections.Generic;
using System.Data;
using ReportRenderer.Models;

namespace ReportRenderer.Formula;

// Supplies field/formula values during evaluation of one row (or group) in the report.
public class EvalContext
{
    public DataRow CurrentRow { get; set; }
    public Dictionary<string, FormulaDef> FormulaDefs { get; }
    public Dictionary<string, object> SharedVars { get; }
    public Func<string, object> ParameterLookup { get; set; }

    private readonly Dictionary<string, FormulaProgram> _compiledCache = new(StringComparer.OrdinalIgnoreCase);
    private readonly HashSet<string> _evaluating = new(StringComparer.OrdinalIgnoreCase);

    public EvalContext(IEnumerable<FormulaDef> formulas, Dictionary<string, object> sharedVars)
    {
        FormulaDefs = new Dictionary<string, FormulaDef>(StringComparer.OrdinalIgnoreCase);
        foreach (var f in formulas)
            FormulaDefs[f.Name] = f;
        SharedVars = sharedVars;
    }

    public object GetField(string table, string field)
    {
        if (CurrentRow == null) return null;
        if (!CurrentRow.Table.Columns.Contains(field)) return null;
        var v = CurrentRow[field];
        return v == DBNull.Value ? null : v;
    }

    public object GetFormula(string name)
    {
        if (_evaluating.Contains(name)) return null; // guard against cycles
        if (!FormulaDefs.TryGetValue(name, out var def)) return null;

        _evaluating.Add(name);
        try
        {
            if (!_compiledCache.TryGetValue(name, out var program))
            {
                program = new FormulaParser(def.Text).Parse();
                _compiledCache[name] = program;
            }
            return FormulaEvaluator.RunProgram(program, this);
        }
        finally
        {
            _evaluating.Remove(name);
        }
    }
}
