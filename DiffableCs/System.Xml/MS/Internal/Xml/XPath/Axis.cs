namespace MS.Internal.Xml.XPath;

internal class Axis : AstNode
{
	public enum AstType : int
	{
		Axis = null,
		Operator = null,
		Filter = null,
		ConstantOperand = null,
		Function = null,
		Group = null,
		Root = null,
		Variable = null,
		Error = null,
	}

	private AxisType _axisType; //Field offset: 0x10
	private AstNode _input; //Field offset: 0x18
	private string _prefix; //Field offset: 0x20
	private string _name; //Field offset: 0x28
	private XPathNodeType _nodeType; //Field offset: 0x30
	protected bool abbrAxis; //Field offset: 0x34
	private string _urn; //Field offset: 0x38

	public bool AbbrAxis
	{
		 get { } //Length: 8
	}

	public AstNode Input
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string Name
	{
		 get { } //Length: 8
	}

	public XPathNodeType NodeType
	{
		 get { } //Length: 8
	}

	public string Prefix
	{
		 get { } //Length: 8
	}

	public override XPathResultType ReturnType
	{
		 get { } //Length: 8
	}

	public override AstType Type
	{
		 get { } //Length: 8
	}

	public AxisType TypeOfAxis
	{
		 get { } //Length: 8
	}

	public string Urn
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Axis(AxisType axisType, AstNode input, string prefix, string name, XPathNodeType nodetype) { }

	public Axis(AxisType axisType, AstNode input) { }

	public bool get_AbbrAxis() { }

	public AstNode get_Input() { }

	public string get_Name() { }

	public XPathNodeType get_NodeType() { }

	public string get_Prefix() { }

	public override XPathResultType get_ReturnType() { }

	public override AstType get_Type() { }

	public AxisType get_TypeOfAxis() { }

	public string get_Urn() { }

	public void set_Input(AstNode value) { }

	public void set_Urn(string value) { }

}

