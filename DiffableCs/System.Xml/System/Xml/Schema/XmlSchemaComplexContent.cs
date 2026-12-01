namespace System.Xml.Schema;

public class XmlSchemaComplexContent : XmlSchemaContentModel
{
	private XmlSchemaContent content; //Field offset: 0x50
	private bool isMixed; //Field offset: 0x58
	private bool hasMixedAttribute; //Field offset: 0x59

	public override XmlSchemaContent Content
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal bool HasMixedAttribute
	{
		 get { } //Length: 8
	}

	public bool IsMixed
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	public XmlSchemaComplexContent() { }

	public override XmlSchemaContent get_Content() { }

	internal bool get_HasMixedAttribute() { }

	public bool get_IsMixed() { }

	public override void set_Content(XmlSchemaContent value) { }

	public void set_IsMixed(bool value) { }

}

