namespace MS.Internal.Xml.XPath;

internal class Filter : AstNode
{
	private AstNode _input; //Field offset: 0x10
	private AstNode _condition; //Field offset: 0x18

	public override XPathResultType ReturnType
	{
		 get { } //Length: 8
	}

	public override AstType Type
	{
		 get { } //Length: 8
	}

	public Filter(AstNode input, AstNode condition) { }

	public override XPathResultType get_ReturnType() { }

	public override AstType get_Type() { }

}

