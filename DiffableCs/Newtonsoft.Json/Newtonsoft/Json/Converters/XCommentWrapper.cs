namespace Newtonsoft.Json.Converters;

[Nullable(0)]
[NullableContext(2)]
internal class XCommentWrapper : XObjectWrapper
{

	public override IXmlNode ParentNode
	{
		 get { } //Length: 68
	}

	[Nullable(1)]
	private XComment Text
	{
		[NullableContext(1)]
		 get { } //Length: 120
	}

	public override string Value
	{
		 get { } //Length: 28
		 set { } //Length: 60
	}

	[NullableContext(1)]
	public XCommentWrapper(XComment text) { }

	public override IXmlNode get_ParentNode() { }

	[NullableContext(1)]
	private XComment get_Text() { }

	public override string get_Value() { }

	public override void set_Value(string value) { }

}

