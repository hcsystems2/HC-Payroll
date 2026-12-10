using System;
using System.Globalization;

namespace ReportRenderer.Formula;

public static class FormulaEvaluator
{
    public static object Evaluate(string formulaText, EvalContext ctx)
    {
        var program = new FormulaParser(formulaText).Parse();
        return RunProgram(program, ctx);
    }

    public static object RunProgram(FormulaProgram program, EvalContext ctx)
    {
        object result = null;
        foreach (var stmt in program.Statements)
        {
            var v = Exec(stmt, ctx);
            if (v != null) result = v;
        }
        return result;
    }

    private static object Exec(Stmt stmt, EvalContext ctx)
    {
        switch (stmt)
        {
            case DirectiveStmt:
                return null;
            case VarDeclStmt decl:
                if (!ctx.SharedVars.ContainsKey(decl.VarName))
                    ctx.SharedVars[decl.VarName] = decl.VarType == "stringvar" ? "" : 0.0;
                return null;
            case AssignStmt assign:
            {
                var val = Eval(assign.Value, ctx);
                ctx.SharedVars[assign.VarName] = val;
                return val;
            }
            case IfStmt ifs:
                return EvalIf(ifs.If, ctx);
            case ExprStmt es:
                return Eval(es.Expression, ctx);
            default:
                return null;
        }
    }

    private static object EvalIf(IfExpr ifExpr, EvalContext ctx)
    {
        bool cond = ToBool(Eval(ifExpr.Condition, ctx));
        var branch = cond ? ifExpr.ThenBranch : ifExpr.ElseBranch;
        object result = null;
        foreach (var s in branch)
        {
            var v = Exec(s, ctx);
            if (v != null) result = v;
        }
        return result;
    }

    public static object Eval(Expr expr, EvalContext ctx)
    {
        switch (expr)
        {
            case NumberLit n: return n.Value;
            case StringLit s: return s.Value;
            case BoolLit b: return b.Value;

            case FieldRef f: return ctx.GetField(f.TableName, f.FieldName);
            case FormulaRef fr: return ctx.GetFormula(fr.Name);
            case SpecialVar sv: return ctx.SharedVars.TryGetValue(sv.Name, out var sval) ? sval : null;
            case VarRef vr: return ctx.SharedVars.TryGetValue(vr.Name, out var val) ? val : null;

            case IfExpr ie: return EvalIf(ie, ctx);

            case UnaryOp u:
            {
                var operand = Eval(u.Operand, ctx);
                if (u.Op == "not") return !ToBool(operand);
                if (u.Op == "-") return -ToNumber(operand);
                return operand;
            }

            case BinaryOp bop:
                return EvalBinary(bop, ctx);

            case FuncCall fc:
                return EvalFunc(fc, ctx);

            default:
                return null;
        }
    }

    private static object EvalBinary(BinaryOp bop, EvalContext ctx)
    {
        switch (bop.Op.ToLowerInvariant())
        {
            case "and": return ToBool(Eval(bop.Left, ctx)) && ToBool(Eval(bop.Right, ctx));
            case "or": return ToBool(Eval(bop.Left, ctx)) || ToBool(Eval(bop.Right, ctx));
        }

        var l = Eval(bop.Left, ctx);
        var r = Eval(bop.Right, ctx);

        switch (bop.Op)
        {
            case "&": return ToStr(l) + ToStr(r);
            case "+":
                if (l is string || r is string) return ToStr(l) + ToStr(r);
                return ToNumber(l) + ToNumber(r);
            case "-": return ToNumber(l) - ToNumber(r);
            case "*": return ToNumber(l) * ToNumber(r);
            case "/":
                var denom = ToNumber(r);
                return denom == 0 ? 0.0 : ToNumber(l) / denom;
            case "=": return ValuesEqual(l, r);
            case "<>": return !ValuesEqual(l, r);
            case "<": return Compare(l, r) < 0;
            case "<=": return Compare(l, r) <= 0;
            case ">": return Compare(l, r) > 0;
            case ">=": return Compare(l, r) >= 0;
            default: return null;
        }
    }

    private static object EvalFunc(FuncCall fc, EvalContext ctx)
    {
        var name = fc.Name.ToLowerInvariant();
        switch (name)
        {
            case "rtrim": return ToStr(Eval(fc.Args[0], ctx)).TrimEnd();
            case "ltrim": return ToStr(Eval(fc.Args[0], ctx)).TrimStart();
            case "trim": return ToStr(Eval(fc.Args[0], ctx)).Trim();
            case "ucase": return ToStr(Eval(fc.Args[0], ctx)).ToUpperInvariant();
            case "lcase": return ToStr(Eval(fc.Args[0], ctx)).ToLowerInvariant();
            case "totext":
                return fc.Args.Count > 0 ? ToStr(Eval(fc.Args[0], ctx)) : "";
            case "abs": return Math.Abs(ToNumber(Eval(fc.Args[0], ctx)));
            case "round":
                return fc.Args.Count > 1
                    ? Math.Round(ToNumber(Eval(fc.Args[0], ctx)), (int)ToNumber(Eval(fc.Args[1], ctx)))
                    : Math.Round(ToNumber(Eval(fc.Args[0], ctx)));
            default:
                return null;
        }
    }

    private static int Compare(object l, object r)
    {
        if (l is string || r is string)
            return string.Compare(ToStr(l), ToStr(r), StringComparison.Ordinal);
        return ToNumber(l).CompareTo(ToNumber(r));
    }

    private static bool ValuesEqual(object l, object r)
    {
        if (l == null && r == null) return true;
        if (l == null || r == null) return false;
        if (l is string || r is string) return ToStr(l) == ToStr(r);
        return Math.Abs(ToNumber(l) - ToNumber(r)) < 1e-9;
    }

    public static double ToNumber(object v)
    {
        if (v == null) return 0;
        if (v is double d) return d;
        if (v is float f) return f;
        if (v is int i) return i;
        if (v is long l) return l;
        if (v is decimal m) return (double)m;
        if (v is bool b) return b ? 1 : 0;
        if (double.TryParse(Convert.ToString(v, CultureInfo.InvariantCulture), NumberStyles.Any, CultureInfo.InvariantCulture, out var parsed))
            return parsed;
        return 0;
    }

    public static string ToStr(object v)
    {
        if (v == null) return "";
        if (v is double d) return d.ToString("0.##", CultureInfo.InvariantCulture);
        if (v is DateTime dt) return dt.ToString("MM/dd/yyyy");
        return Convert.ToString(v, CultureInfo.InvariantCulture);
    }

    public static bool ToBool(object v)
    {
        if (v == null) return false;
        if (v is bool b) return b;
        if (v is double d) return d != 0;
        return ToNumber(v) != 0;
    }
}
