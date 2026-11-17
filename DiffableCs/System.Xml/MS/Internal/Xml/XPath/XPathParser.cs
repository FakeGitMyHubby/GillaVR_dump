namespace MS.Internal.Xml.XPath;

internal class XPathParser
{
	public enum Op : int
	{
		INVALID = null,
		OR = null,
		AND = null,
		EQ = null,
		NE = null,
		LT = null,
		LE = null,
		GT = null,
		GE = null,
		PLUS = null,
		MINUS = null,
		MUL = null,
		DIV = null,
		MOD = null,
		UNION = null,
	}

	private static readonly XPathResultType[] s_temparray1; //Field offset: 0x0
	private static readonly XPathResultType[] s_temparray2; //Field offset: 0x8
	private static readonly XPathResultType[] s_temparray3; //Field offset: 0x10
	private static readonly XPathResultType[] s_temparray4; //Field offset: 0x18
	private static readonly XPathResultType[] s_temparray5; //Field offset: 0x20
	private static readonly XPathResultType[] s_temparray6; //Field offset: 0x28
	private static readonly XPathResultType[] s_temparray7; //Field offset: 0x30
	private static readonly XPathResultType[] s_temparray8; //Field offset: 0x38
	private static readonly XPathResultType[] s_temparray9; //Field offset: 0x40
	private static Dictionary<string, ParamInfo> s_functionTable; //Field offset: 0x48
	private static Dictionary<string, AxisType> s_AxesTable; //Field offset: 0x50
	private XPathScanner _scanner; //Field offset: 0x10
	private int _parseDepth; //Field offset: 0x18

	private static XPathParser() { }

	private XPathParser(XPathScanner scanner) { }

	private void CheckNodeSet(XPathResultType t) { }

	private void CheckToken(LexKind t) { }

	private static Dictionary<string, AxisType> CreateAxesTable() { }

	private static Dictionary<string, ParamInfo> CreateFunctionTable() { }

	private AxisType GetAxis() { }

	private static bool IsNodeType(XPathScanner scaner) { }

	private static bool IsPrimaryExpr(XPathScanner scanner) { }

	private static bool IsStep(LexKind lexKind) { }

	private void NextLex() { }

	private AstNode ParseAdditiveExpr(AstNode qyInput) { }

	private AstNode ParseAndExpr(AstNode qyInput) { }

	private AstNode ParseEqualityExpr(AstNode qyInput) { }

	private AstNode ParseExpression(AstNode qyInput) { }

	private AstNode ParseFilterExpr(AstNode qyInput) { }

	private AstNode ParseLocationPath(AstNode qyInput) { }

	private AstNode ParseMethod(AstNode qyInput) { }

	private AstNode ParseMultiplicativeExpr(AstNode qyInput) { }

	private AstNode ParseNodeTest(AstNode qyInput, AxisType axisType, XPathNodeType nodeType) { }

	private AstNode ParseOrExpr(AstNode qyInput) { }

	private AstNode ParsePathExpr(AstNode qyInput) { }

	private AstNode ParsePredicate(AstNode qyInput) { }

	private AstNode ParsePrimaryExpr(AstNode qyInput) { }

	private AstNode ParseRelationalExpr(AstNode qyInput) { }

	private AstNode ParseRelativeLocationPath(AstNode qyInput) { }

	private AstNode ParseStep(AstNode qyInput) { }

	private AstNode ParseUnaryExpr(AstNode qyInput) { }

	private AstNode ParseUnionExpr(AstNode qyInput) { }

	public static AstNode ParseXPathExpression(string xpathExpression) { }

	private void PassToken(LexKind t) { }

	private bool TestOp(string op) { }

}

