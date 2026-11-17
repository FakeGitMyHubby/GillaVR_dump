namespace System.Xml.Schema;

internal sealed class XmlSchemaCollectionNode
{
	private string namespaceUri; //Field offset: 0x10
	private SchemaInfo schemaInfo; //Field offset: 0x18
	private XmlSchema schema; //Field offset: 0x20

	internal string NamespaceURI
	{
		 set { } //Length: 8
	}

	internal XmlSchema Schema
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal SchemaInfo SchemaInfo
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public XmlSchemaCollectionNode() { }

	internal XmlSchema get_Schema() { }

	internal SchemaInfo get_SchemaInfo() { }

	internal void set_NamespaceURI(string value) { }

	internal void set_Schema(XmlSchema value) { }

	internal void set_SchemaInfo(SchemaInfo value) { }

}

