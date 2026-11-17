namespace MS.Internal.Xml.XPath;

internal class Variable : AstNode
{
	private string _localname; //Field offset: 0x10
	private string _prefix; //Field offset: 0x18

	public override XPathResultType ReturnType
	{
		 get { } //Length: 8
	}

	public override AstType Type
	{
		 get { } //Length: 8
	}

	public Variable(string name, string prefix) { }

	public override XPathResultType get_ReturnType() { }

	public override AstType get_Type() { }

}

