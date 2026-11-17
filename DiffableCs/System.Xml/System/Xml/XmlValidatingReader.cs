namespace System.Xml;

[Obsolete("Use XmlReader created by XmlReader.Create() method using appropriate XmlReaderSettings instead. https://go.microsoft.com/fwlink/?linkid=14202")]
public class XmlValidatingReader : XmlReader
{
	private XmlValidatingReaderImpl impl; //Field offset: 0x10

	public override int AttributeCount
	{
		 get { } //Length: 32
	}

	public override string BaseURI
	{
		 get { } //Length: 32
	}

	public override int Depth
	{
		 get { } //Length: 28
	}

	public override bool EOF
	{
		 get { } //Length: 32
	}

	public override bool IsEmptyElement
	{
		 get { } //Length: 32
	}

	public override string LocalName
	{
		 get { } //Length: 28
	}

	public bool Namespaces
	{
		 get { } //Length: 36
	}

	public override string NamespaceURI
	{
		 get { } //Length: 28
	}

	public override XmlNameTable NameTable
	{
		 get { } //Length: 32
	}

	public override XmlNodeType NodeType
	{
		 get { } //Length: 28
	}

	public override string Prefix
	{
		 get { } //Length: 28
	}

	public override ReadState ReadState
	{
		 get { } //Length: 32
	}

	public override string Value
	{
		 get { } //Length: 28
	}

	public override int get_AttributeCount() { }

	public override string get_BaseURI() { }

	public override int get_Depth() { }

	public override bool get_EOF() { }

	public override bool get_IsEmptyElement() { }

	public override string get_LocalName() { }

	public bool get_Namespaces() { }

	public override string get_NamespaceURI() { }

	public override XmlNameTable get_NameTable() { }

	public override XmlNodeType get_NodeType() { }

	public override string get_Prefix() { }

	public override ReadState get_ReadState() { }

	public override string get_Value() { }

	public override string GetAttribute(string localName, string namespaceURI) { }

	public override string GetAttribute(int i) { }

	public override string GetAttribute(string name) { }

	public override string LookupNamespace(string prefix) { }

	public override bool MoveToAttribute(string localName, string namespaceURI) { }

	public override bool MoveToAttribute(string name) { }

	public override bool MoveToElement() { }

	public override bool MoveToFirstAttribute() { }

	public override bool MoveToNextAttribute() { }

	public override bool Read() { }

	public override bool ReadAttributeValue() { }

	public override void ResolveEntity() { }

}

