namespace Newtonsoft.Json.Converters;

internal class XContainerWrapper : XObjectWrapper
{
	private List<IXmlNode> _childNodes; //Field offset: 0x18

	public override List<IXmlNode> ChildNodes
	{
		 get { } //Length: 1032
	}

	private XContainer Container
	{
		 get { } //Length: 120
	}

	protected virtual bool HasChildNodes
	{
		 get { } //Length: 40
	}

	public override IXmlNode ParentNode
	{
		 get { } //Length: 68
	}

	public XContainerWrapper(XContainer container) { }

	public override IXmlNode AppendChild(IXmlNode newChild) { }

	public override List<IXmlNode> get_ChildNodes() { }

	private XContainer get_Container() { }

	protected virtual bool get_HasChildNodes() { }

	public override IXmlNode get_ParentNode() { }

	internal static IXmlNode WrapNode(XObject node) { }

}

