using System.Collections.Generic;

namespace ReportRenderer.Formula;

public abstract class Expr { }

public class NumberLit : Expr { public double Value; }
public class StringLit : Expr { public string Value; }
public class BoolLit : Expr { public bool Value; }
public class FieldRef : Expr { public string TableName; public string FieldName; }
public class FormulaRef : Expr { public string Name; } // {@Name}
public class SpecialVar : Expr { public string Name; } // {#Name}
public class VarRef : Expr { public string Name; }

public class UnaryOp : Expr { public string Op; public Expr Operand; }
public class BinaryOp : Expr { public string Op; public Expr Left; public Expr Right; }

public class FuncCall : Expr { public string Name; public List<Expr> Args = new(); }

public class IfExpr : Expr
{
    public Expr Condition;
    public List<Stmt> ThenBranch = new();
    public List<Stmt> ElseBranch = new();
}

public abstract class Stmt { }
public class ExprStmt : Stmt { public Expr Expression; }
public class AssignStmt : Stmt { public string VarName; public Expr Value; }
public class VarDeclStmt : Stmt { public string VarName; public string VarType; }
public class IfStmt : Stmt { public IfExpr If; }
public class DirectiveStmt : Stmt { public string Name; } // whileprintingrecords

public class FormulaProgram
{
    public List<Stmt> Statements = new();
}
