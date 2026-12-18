using System;
using System.Collections.Generic;
using System.Linq;

namespace ReportRenderer.Formula;

// Parses a tiny subset of Crystal Reports formula syntax:
// field/formula/shared-var refs, arithmetic, comparisons, string concat (&),
// if/then/else (expr or statement form), and `var := expr` assignment statements.
public class FormulaParser
{
    private readonly List<Token> _tokens;
    private int _pos;

    public FormulaParser(string source)
    {
        _tokens = new FormulaLexer(source).Tokenize();
        _pos = 0;
    }

    private Token Current => _tokens[_pos];
    private Token Advance() => _tokens[_pos++];
    private bool Check(TokenType t) => Current.Type == t;
    private bool CheckKeyword(string kw) => Current.Type == TokenType.Keyword && string.Equals(Current.Text, kw, StringComparison.OrdinalIgnoreCase);

    private bool Match(TokenType t)
    {
        if (Check(t)) { _pos++; return true; }
        return false;
    }

    private bool MatchKeyword(string kw)
    {
        if (CheckKeyword(kw)) { _pos++; return true; }
        return false;
    }

    public FormulaProgram Parse()
    {
        var program = new FormulaProgram();
        while (!Check(TokenType.Eof))
        {
            if (Match(TokenType.Semicolon)) continue;
            var stmt = ParseStatement();
            if (stmt != null) program.Statements.Add(stmt);
        }
        return program;
    }

    private Stmt ParseStatement()
    {
        if (CheckKeyword("whileprintingrecords"))
        {
            Advance();
            return new DirectiveStmt { Name = "whileprintingrecords" };
        }

        if (CheckKeyword("shared"))
        {
            Advance();
            string varType = "numbervar";
            if (CheckKeyword("numbervar") || CheckKeyword("stringvar") || CheckKeyword("currencyvar"))
                varType = Advance().Text;
            string name = Advance().Text; // identifier
            return new VarDeclStmt { VarName = name, VarType = varType };
        }

        if (CheckKeyword("numbervar") || CheckKeyword("stringvar") || CheckKeyword("currencyvar"))
        {
            string varType = Advance().Text;
            string name = Advance().Text;
            return new VarDeclStmt { VarName = name, VarType = varType };
        }

        if (CheckKeyword("if"))
        {
            return new IfStmt { If = ParseIf() };
        }

        // assignment: Identifier := expr  (identifier may come through as Identifier token)
        if (Check(TokenType.Identifier) && _pos + 1 < _tokens.Count && _tokens[_pos + 1].Type == TokenType.Assign)
        {
            string name = Advance().Text;
            Advance(); // :=
            var value = ParseExpr();
            return new AssignStmt { VarName = name, Value = value };
        }

        var expr = ParseExpr();
        return new ExprStmt { Expression = expr };
    }

    private IfExpr ParseIf()
    {
        Advance(); // if
        var cond = ParseExpr();
        MatchKeyword("then");

        var thenStmts = new List<Stmt>();
        // then-branch: either a single statement/expr, or until 'else'/end
        thenStmts.Add(ParseStatement());
        while (Match(TokenType.Semicolon))
        {
            if (CheckKeyword("else") || Check(TokenType.Eof)) break;
            thenStmts.Add(ParseStatement());
        }

        var elseStmts = new List<Stmt>();
        if (MatchKeyword("else"))
        {
            elseStmts.Add(ParseStatement());
            while (Match(TokenType.Semicolon))
            {
                if (Check(TokenType.Eof)) break;
                elseStmts.Add(ParseStatement());
            }
        }

        return new IfExpr { Condition = cond, ThenBranch = thenStmts, ElseBranch = elseStmts };
    }

    // Expression grammar (lowest to highest precedence):
    // or -> and -> not -> comparison -> concat(&) -> additive -> multiplicative -> unary -> primary
    private Expr ParseExpr() => ParseOr();

    private Expr ParseOr()
    {
        var left = ParseAnd();
        while (CheckKeyword("or"))
        {
            Advance();
            var right = ParseAnd();
            left = new BinaryOp { Op = "or", Left = left, Right = right };
        }
        return left;
    }

    private Expr ParseAnd()
    {
        var left = ParseNot();
        while (CheckKeyword("and"))
        {
            Advance();
            var right = ParseNot();
            left = new BinaryOp { Op = "and", Left = left, Right = right };
        }
        return left;
    }

    private Expr ParseNot()
    {
        if (CheckKeyword("not"))
        {
            Advance();
            return new UnaryOp { Op = "not", Operand = ParseNot() };
        }
        return ParseComparison();
    }

    private Expr ParseComparison()
    {
        var left = ParseConcat();
        while (Check(TokenType.Eq) || Check(TokenType.Ne) || Check(TokenType.Lt) ||
               Check(TokenType.Le) || Check(TokenType.Gt) || Check(TokenType.Ge))
        {
            string op = Advance().Text;
            var right = ParseConcat();
            left = new BinaryOp { Op = op, Left = left, Right = right };
        }
        return left;
    }

    private Expr ParseConcat()
    {
        var left = ParseAdditive();
        while (Check(TokenType.Amp))
        {
            Advance();
            var right = ParseAdditive();
            left = new BinaryOp { Op = "&", Left = left, Right = right };
        }
        return left;
    }

    private Expr ParseAdditive()
    {
        var left = ParseMultiplicative();
        while (Check(TokenType.Plus) || Check(TokenType.Minus))
        {
            string op = Advance().Text;
            var right = ParseMultiplicative();
            left = new BinaryOp { Op = op, Left = left, Right = right };
        }
        return left;
    }

    private Expr ParseMultiplicative()
    {
        var left = ParseUnary();
        while (Check(TokenType.Star) || Check(TokenType.Slash))
        {
            string op = Advance().Text;
            var right = ParseUnary();
            left = new BinaryOp { Op = op, Left = left, Right = right };
        }
        return left;
    }

    private Expr ParseUnary()
    {
        if (Check(TokenType.Minus))
        {
            Advance();
            return new UnaryOp { Op = "-", Operand = ParseUnary() };
        }
        return ParsePrimary();
    }

    private Expr ParsePrimary()
    {
        var tok = Current;

        if (Match(TokenType.Number)) return new NumberLit { Value = tok.NumberValue };
        if (Match(TokenType.String)) return new StringLit { Value = tok.Text };

        if (CheckKeyword("true")) { Advance(); return new BoolLit { Value = true }; }
        if (CheckKeyword("false")) { Advance(); return new BoolLit { Value = false }; }

        if (Check(TokenType.Field))
        {
            Advance();
            string inner = tok.Text.Trim('{', '}');
            var parts = inner.Split('.');
            return new FieldRef { TableName = parts.Length > 1 ? parts[0] : null, FieldName = parts.Length > 1 ? parts[1] : parts[0] };
        }

        if (Check(TokenType.SharedVar))
        {
            Advance();
            string inner = tok.Text.Trim('{', '}', '@', '#');
            return tok.Text.StartsWith("{@") ? (Expr)new FormulaRef { Name = inner } : new SpecialVar { Name = inner };
        }

        if (Match(TokenType.LParen))
        {
            var e = ParseExpr();
            Match(TokenType.RParen);
            return e;
        }

        if (Check(TokenType.Identifier))
        {
            string name = Advance().Text;
            if (Match(TokenType.LParen))
            {
                var args = new List<Expr>();
                if (!Check(TokenType.RParen))
                {
                    args.Add(ParseExpr());
                    while (Match(TokenType.Comma)) args.Add(ParseExpr());
                }
                Match(TokenType.RParen);
                return new FuncCall { Name = name, Args = args };
            }
            return new VarRef { Name = name };
        }

        // Fallback: consume token to avoid infinite loop, return 0.
        Advance();
        return new NumberLit { Value = 0 };
    }
}
