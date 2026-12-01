namespace System.Xml.Schema;

public class XmlSchemaChoice : XmlSchemaGroupBase
{
	private XmlSchemaObjectCollection items; //Field offset: 0x78

	internal override bool IsEmpty
	{
		 get { } //Length: 8
	}

	public override XmlSchemaObjectCollection Items
	{
		 get { } //Length: 8
	}

	public XmlSchemaChoice() { }

	internal override bool get_IsEmpty() { }

	public override XmlSchemaObjectCollection get_Items() { }

	internal override void SetItems(XmlSchemaObjectCollection newItems) { }

}

