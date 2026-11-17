namespace MS.Internal.Xml.XPath;

internal class Function : AstNode
{
	public enum AxisType : int
	{
		Ancestor = null,
		AncestorOrSelf = null,
		Attribute = null,
		Child = null,
		Descendant = null,
		DescendantOrSelf = null,
		Following = null,
		FollowingSibling = null,
		Namespace = null,
		Parent = null,
		Preceding = null,
		PrecedingSibling = null,
		Self = null,
		None = null,
	}

	internal static XPathResultType[] ReturnTypes; //Field offset: 0x0
	private FunctionType _functionType; //Field offset: 0x10
	private List<AstNode> _argumentList; //Field offset: 0x18
	private string _name; //Field offset: 0x20
	private string _prefix; //Field offset: 0x28

	public override XPathResultType ReturnType
	{
		 get { } //Length: 128
	}

	public override AstType Type
	{
		 get { } //Length: 8
	}

	private static Function() { }

	public Function(FunctionType ftype, List<AstNode> argumentList) { }

	public Function(string prefix, string name, List<AstNode> argumentList) { }

	public Function(FunctionType ftype, AstNode arg) { }

	public override XPathResultType get_ReturnType() { }

	public override AstType get_Type() { }

}

