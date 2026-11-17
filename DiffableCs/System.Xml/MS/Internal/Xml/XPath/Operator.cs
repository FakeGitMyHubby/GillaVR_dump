namespace MS.Internal.Xml.XPath;

internal class Operator : AstNode
{
	public enum FunctionType : int
	{
		FuncLast = null,
		FuncPosition = null,
		FuncCount = null,
		FuncID = null,
		FuncLocalName = null,
		FuncNameSpaceUri = null,
		FuncName = null,
		FuncString = null,
		FuncBoolean = null,
		FuncNumber = null,
		FuncTrue = null,
		FuncFalse = null,
		FuncNot = null,
		FuncConcat = null,
		FuncStartsWith = null,
		FuncContains = null,
		FuncSubstringBefore = null,
		FuncSubstringAfter = null,
		FuncSubstring = null,
		FuncStringLength = null,
		FuncNormalize = null,
		FuncTranslate = null,
		FuncLang = null,
		FuncSum = null,
		FuncFloor = null,
		FuncCeiling = null,
		FuncRound = null,
		FuncUserDefined = null,
	}

	private static Op[] s_invertOp; //Field offset: 0x0
	private Op _opType; //Field offset: 0x10
	private AstNode _opnd1; //Field offset: 0x18
	private AstNode _opnd2; //Field offset: 0x20

	public override XPathResultType ReturnType
	{
		 get { } //Length: 32
	}

	public override AstType Type
	{
		 get { } //Length: 8
	}

	private static Operator() { }

	public Operator(Op op, AstNode opnd1, AstNode opnd2) { }

	public override XPathResultType get_ReturnType() { }

	public override AstType get_Type() { }

}

