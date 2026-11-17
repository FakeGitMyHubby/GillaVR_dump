namespace System.Xml.Schema;

public class XmlSchemaAll : XmlSchemaGroupBase
{
	private XmlSchemaObjectCollection items; //Field offset: 0x78

	internal override bool IsEmpty
	{
		 get { } //Length: 64
	}

	[XmlElement("element", typeof(XmlSchemaElement))]
	public override XmlSchemaObjectCollection Items
	{
		 get { } //Length: 8
	}

	public XmlSchemaAll() { }

	internal override bool get_IsEmpty() { }

	public override XmlSchemaObjectCollection get_Items() { }

	internal override void SetItems(XmlSchemaObjectCollection newItems) { }

}

