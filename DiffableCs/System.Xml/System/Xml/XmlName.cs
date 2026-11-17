namespace System.Xml;

internal class XmlName : Action<CustomRenderTexture>
{
	private string prefix; //Field offset: 0x10
	private string localName; //Field offset: 0x18
	private string ns; //Field offset: 0x20
	private string name; //Field offset: 0x28
	private int hashCode; //Field offset: 0x30
	internal XmlDocument ownerDoc; //Field offset: 0x38
	internal XmlName next; //Field offset: 0x40

	public int HashCode
	{
		 get { } //Length: 8
	}

	public virtual bool IsDefault
	{
		 get { } //Length: 8
	}

	public virtual bool IsNil
	{
		 get { } //Length: 8
	}

	public string LocalName
	{
		 get { } //Length: 8
	}

	public virtual XmlSchemaSimpleType MemberType
	{
		 get { } //Length: 8
	}

	public string Name
	{
		 get { } //Length: 508
	}

	public string NamespaceURI
	{
		 get { } //Length: 8
	}

	public XmlDocument OwnerDocument
	{
		 get { } //Length: 8
	}

	public string Prefix
	{
		 get { } //Length: 8
	}

	public virtual XmlSchemaAttribute SchemaAttribute
	{
		 get { } //Length: 8
	}

	public virtual XmlSchemaElement SchemaElement
	{
		 get { } //Length: 8
	}

	public virtual XmlSchemaType SchemaType
	{
		 get { } //Length: 8
	}

	public virtual XmlSchemaValidity Validity
	{
		 get { } //Length: 8
	}

	internal XmlName(string prefix, string localName, string ns, int hashCode, XmlDocument ownerDoc, XmlName next) { }

	public static XmlName Create(string prefix, string localName, string ns, int hashCode, XmlDocument ownerDoc, XmlName next, IXmlSchemaInfo schemaInfo) { }

	public virtual bool Equals(IXmlSchemaInfo schemaInfo) { }

	public int get_HashCode() { }

	public virtual bool get_IsDefault() { }

	public virtual bool get_IsNil() { }

	public string get_LocalName() { }

	public virtual XmlSchemaSimpleType get_MemberType() { }

	public string get_Name() { }

	public string get_NamespaceURI() { }

	public XmlDocument get_OwnerDocument() { }

	public string get_Prefix() { }

	public virtual XmlSchemaAttribute get_SchemaAttribute() { }

	public virtual XmlSchemaElement get_SchemaElement() { }

	public virtual XmlSchemaType get_SchemaType() { }

	public virtual XmlSchemaValidity get_Validity() { }

	public static int GetHashCode(string name) { }

}

