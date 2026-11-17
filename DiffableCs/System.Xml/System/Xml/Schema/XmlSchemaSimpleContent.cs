namespace System.Xml.Schema;

public class XmlSchemaSimpleContent : XmlSchemaContentModel
{
	private XmlSchemaContent content; //Field offset: 0x50

	[XmlElement("extension", typeof(XmlSchemaSimpleContentExtension))]
	[XmlElement("restriction", typeof(XmlSchemaSimpleContentRestriction))]
	public override XmlSchemaContent Content
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public XmlSchemaSimpleContent() { }

	public override XmlSchemaContent get_Content() { }

	public override void set_Content(XmlSchemaContent value) { }

}

