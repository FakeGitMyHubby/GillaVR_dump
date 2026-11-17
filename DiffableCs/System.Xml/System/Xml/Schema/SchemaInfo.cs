namespace System.Xml.Schema;

internal class SchemaInfo : Action<DeleteKongregateResponse>
{
	private Dictionary<XmlQualifiedName, SchemaElementDecl> elementDecls; //Field offset: 0x10
	private Dictionary<XmlQualifiedName, SchemaElementDecl> undeclaredElementDecls; //Field offset: 0x18
	private Dictionary<XmlQualifiedName, SchemaEntity> generalEntities; //Field offset: 0x20
	private Dictionary<XmlQualifiedName, SchemaEntity> parameterEntities; //Field offset: 0x28
	private XmlQualifiedName docTypeName; //Field offset: 0x30
	private string internalDtdSubset; //Field offset: 0x38
	private bool hasNonCDataAttributes; //Field offset: 0x40
	private bool hasDefaultAttributes; //Field offset: 0x41
	private Dictionary<string, bool> targetNamespaces; //Field offset: 0x48
	private Dictionary<XmlQualifiedName, SchemaAttDef> attributeDecls; //Field offset: 0x50
	private int errorCount; //Field offset: 0x58
	private SchemaType schemaType; //Field offset: 0x5C
	private Dictionary<XmlQualifiedName, SchemaElementDecl> elementDeclsByType; //Field offset: 0x60
	private Dictionary<string, SchemaNotation> notations; //Field offset: 0x68

	internal Dictionary<XmlQualifiedName, SchemaAttDef> AttributeDecls
	{
		 get { } //Length: 8
	}

	public XmlQualifiedName DocTypeName
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal Dictionary<XmlQualifiedName, SchemaElementDecl> ElementDecls
	{
		 get { } //Length: 8
	}

	internal Dictionary<XmlQualifiedName, SchemaElementDecl> ElementDeclsByType
	{
		 get { } //Length: 8
	}

	internal int ErrorCount
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal Dictionary<XmlQualifiedName, SchemaEntity> GeneralEntities
	{
		 get { } //Length: 132
	}

	internal string InternalDtdSubset
	{
		 set { } //Length: 8
	}

	internal Dictionary<string, SchemaNotation> Notations
	{
		 get { } //Length: 132
	}

	internal Dictionary<XmlQualifiedName, SchemaEntity> ParameterEntities
	{
		 get { } //Length: 132
	}

	internal SchemaType SchemaType
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	private bool System.Xml.IDtdInfo.HasDefaultAttributes
	{
		 get { } //Length: 8
	}

	private bool System.Xml.IDtdInfo.HasNonCDataAttributes
	{
		 get { } //Length: 8
	}

	private string System.Xml.IDtdInfo.InternalDtdSubset
	{
		 get { } //Length: 8
	}

	private XmlQualifiedName System.Xml.IDtdInfo.Name
	{
		 get { } //Length: 8
	}

	internal Dictionary<string, bool> TargetNamespaces
	{
		 get { } //Length: 8
	}

	internal Dictionary<XmlQualifiedName, SchemaElementDecl> UndeclaredElementDecls
	{
		 get { } //Length: 8
	}

	internal SchemaInfo() { }

	internal void Add(SchemaInfo sinfo, ValidationEventHandler eventhandler) { }

	internal bool Contains(string ns) { }

	internal void Finish() { }

	internal Dictionary<XmlQualifiedName, SchemaAttDef> get_AttributeDecls() { }

	public XmlQualifiedName get_DocTypeName() { }

	internal Dictionary<XmlQualifiedName, SchemaElementDecl> get_ElementDecls() { }

	internal Dictionary<XmlQualifiedName, SchemaElementDecl> get_ElementDeclsByType() { }

	internal int get_ErrorCount() { }

	internal Dictionary<XmlQualifiedName, SchemaEntity> get_GeneralEntities() { }

	internal Dictionary<string, SchemaNotation> get_Notations() { }

	internal Dictionary<XmlQualifiedName, SchemaEntity> get_ParameterEntities() { }

	internal SchemaType get_SchemaType() { }

	internal Dictionary<string, bool> get_TargetNamespaces() { }

	internal Dictionary<XmlQualifiedName, SchemaElementDecl> get_UndeclaredElementDecls() { }

	internal SchemaAttDef GetAttributeXdr(SchemaElementDecl ed, XmlQualifiedName qname) { }

	internal SchemaAttDef GetAttributeXsd(SchemaElementDecl ed, XmlQualifiedName qname, ref bool skip) { }

	internal SchemaAttDef GetAttributeXsd(SchemaElementDecl ed, XmlQualifiedName qname, XmlSchemaObject partialValidationType, out AttributeMatchState attributeMatchState) { }

	internal XmlSchemaElement GetElement(XmlQualifiedName qname) { }

	internal SchemaElementDecl GetElementDecl(XmlQualifiedName qname) { }

	internal SchemaElementDecl GetTypeDecl(XmlQualifiedName qname) { }

	internal bool HasSchema(string ns) { }

	public void set_DocTypeName(XmlQualifiedName value) { }

	internal void set_ErrorCount(int value) { }

	internal void set_InternalDtdSubset(string value) { }

	internal void set_SchemaType(SchemaType value) { }

	private bool System.Xml.IDtdInfo.get_HasDefaultAttributes() { }

	private bool System.Xml.IDtdInfo.get_HasNonCDataAttributes() { }

	private string System.Xml.IDtdInfo.get_InternalDtdSubset() { }

	private XmlQualifiedName System.Xml.IDtdInfo.get_Name() { }

	private IDtdAttributeListInfo System.Xml.IDtdInfo.LookupAttributeList(string prefix, string localName) { }

	private IDtdEntityInfo System.Xml.IDtdInfo.LookupEntity(string name) { }

}

