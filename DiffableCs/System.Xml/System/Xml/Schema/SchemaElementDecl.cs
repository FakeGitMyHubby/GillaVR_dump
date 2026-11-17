namespace System.Xml.Schema;

internal sealed class SchemaElementDecl : SchemaDeclBase, Action<DeleteItemResponse>
{
	internal static readonly SchemaElementDecl Empty; //Field offset: 0x0
	private Dictionary<XmlQualifiedName, SchemaAttDef> attdefs; //Field offset: 0x60
	private List<IDtdDefaultAttributeInfo> defaultAttdefs; //Field offset: 0x68
	private bool isIdDeclared; //Field offset: 0x70
	private bool hasNonCDataAttribute; //Field offset: 0x71
	private bool isAbstract; //Field offset: 0x72
	private bool isNillable; //Field offset: 0x73
	private bool hasRequiredAttribute; //Field offset: 0x74
	private bool isNotationDeclared; //Field offset: 0x75
	private Dictionary<XmlQualifiedName, XmlQualifiedName> prohibitedAttributes; //Field offset: 0x78
	private ContentValidator contentValidator; //Field offset: 0x80
	private XmlSchemaAnyAttribute anyAttribute; //Field offset: 0x88
	private XmlSchemaDerivationMethod block; //Field offset: 0x90
	private CompiledIdentityConstraint[] constraints; //Field offset: 0x98
	private XmlSchemaElement schemaElement; //Field offset: 0xA0

	internal XmlSchemaAnyAttribute AnyAttribute
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal Dictionary<XmlQualifiedName, SchemaAttDef> AttDefs
	{
		 get { } //Length: 8
	}

	internal XmlSchemaDerivationMethod Block
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal CompiledIdentityConstraint[] Constraints
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal ContentValidator ContentValidator
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal IList<IDtdDefaultAttributeInfo> DefaultAttDefs
	{
		 get { } //Length: 8
	}

	internal bool HasDefaultAttribute
	{
		 get { } //Length: 16
	}

	internal bool HasNonCDataAttribute
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal bool HasRequiredAttribute
	{
		 get { } //Length: 8
	}

	internal bool IsAbstract
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal bool IsIdDeclared
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal bool IsNillable
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal bool IsNotationDeclared
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal Dictionary<XmlQualifiedName, XmlQualifiedName> ProhibitedAttributes
	{
		 get { } //Length: 8
	}

	internal XmlSchemaElement SchemaElement
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	private bool System.Xml.IDtdAttributeListInfo.HasNonCDataAttributes
	{
		 get { } //Length: 8
	}

	private static SchemaElementDecl() { }

	internal SchemaElementDecl(XmlQualifiedName name, string prefix) { }

	internal SchemaElementDecl() { }

	internal SchemaElementDecl(XmlSchemaDatatype dtype) { }

	internal void AddAttDef(SchemaAttDef attdef) { }

	internal void CheckAttributes(Hashtable presence, bool standalone) { }

	internal SchemaElementDecl Clone() { }

	internal static SchemaElementDecl CreateAnyTypeElementDecl() { }

	internal XmlSchemaAnyAttribute get_AnyAttribute() { }

	internal Dictionary<XmlQualifiedName, SchemaAttDef> get_AttDefs() { }

	internal XmlSchemaDerivationMethod get_Block() { }

	internal CompiledIdentityConstraint[] get_Constraints() { }

	internal ContentValidator get_ContentValidator() { }

	internal IList<IDtdDefaultAttributeInfo> get_DefaultAttDefs() { }

	internal bool get_HasDefaultAttribute() { }

	internal bool get_HasNonCDataAttribute() { }

	internal bool get_HasRequiredAttribute() { }

	internal bool get_IsAbstract() { }

	internal bool get_IsIdDeclared() { }

	internal bool get_IsNillable() { }

	internal bool get_IsNotationDeclared() { }

	internal Dictionary<XmlQualifiedName, XmlQualifiedName> get_ProhibitedAttributes() { }

	internal XmlSchemaElement get_SchemaElement() { }

	internal SchemaAttDef GetAttDef(XmlQualifiedName qname) { }

	internal void set_AnyAttribute(XmlSchemaAnyAttribute value) { }

	internal void set_Block(XmlSchemaDerivationMethod value) { }

	internal void set_Constraints(CompiledIdentityConstraint[] value) { }

	internal void set_ContentValidator(ContentValidator value) { }

	internal void set_HasNonCDataAttribute(bool value) { }

	internal void set_IsAbstract(bool value) { }

	internal void set_IsIdDeclared(bool value) { }

	internal void set_IsNillable(bool value) { }

	internal void set_IsNotationDeclared(bool value) { }

	internal void set_SchemaElement(XmlSchemaElement value) { }

	private bool System.Xml.IDtdAttributeListInfo.get_HasNonCDataAttributes() { }

	private IDtdAttributeInfo System.Xml.IDtdAttributeListInfo.LookupAttribute(string prefix, string localName) { }

	private IEnumerable<IDtdDefaultAttributeInfo> System.Xml.IDtdAttributeListInfo.LookupDefaultAttributes() { }

}

