namespace Newtonsoft.Json.Converters;

[Nullable(0)]
[NullableContext(2)]
internal class XAttributeWrapper : XObjectWrapper
{

	[Nullable(1)]
	private XAttribute Attribute
	{
		[NullableContext(1)]
		 get { } //Length: 120
	}

	public override string LocalName
	{
		 get { } //Length: 36
	}

	public override string NamespaceUri
	{
		 get { } //Length: 36
	}

	public override IXmlNode ParentNode
	{
		 get { } //Length: 68
	}

	public override string Value
	{
		 get { } //Length: 28
		 set { } //Length: 60
	}

	[NullableContext(1)]
	public XAttributeWrapper(XAttribute attribute) { }

	[NullableContext(1)]
	private XAttribute get_Attribute() { }

	public override string get_LocalName() { }

	public override string get_NamespaceUri() { }

	public override IXmlNode get_ParentNode() { }

	public override string get_Value() { }

	public override void set_Value(string value) { }

}

