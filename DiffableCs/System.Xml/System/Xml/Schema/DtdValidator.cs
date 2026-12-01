namespace System.Xml.Schema;

internal sealed class DtdValidator : BaseValidator
{
	private class SchemaDatatypeMap : INamedProperties<MaterialDefinition>
	{
		private string name; //Field offset: 0x10
		private DatatypeImplementation type; //Field offset: 0x18
		private int parentIndex; //Field offset: 0x20

		public string Name
		{
			 get { } //Length: 8
		}

		public int ParentIndex
		{
			 get { } //Length: 8
		}

		internal SchemaDatatypeMap(string name, DatatypeImplementation type) { }

		internal SchemaDatatypeMap(string name, DatatypeImplementation type, int parentIndex) { }

		public int CompareTo(object obj) { }

		public string get_Name() { }

		public int get_ParentIndex() { }

		public static DatatypeImplementation op_Explicit(SchemaDatatypeMap sdm) { }

	}

	private static NamespaceManager namespaceManager; //Field offset: 0x0
	private HWStack validationStack; //Field offset: 0x80
	private Hashtable attPresence; //Field offset: 0x88
	private XmlQualifiedName name; //Field offset: 0x90
	private Hashtable IDs; //Field offset: 0x98
	private IdRefNode idRefListHead; //Field offset: 0xA0
	private bool processIdentityConstraints; //Field offset: 0xA8

	public override bool PreserveWhitespace
	{
		 get { } //Length: 56
	}

	private static DtdValidator() { }

	internal DtdValidator(XmlValidatingReaderImpl reader, IValidationEventHandling eventHandling, bool processIdentityConstraints) { }

	internal void AddID(string name, object node) { }

	public static void CheckDefaultValue(SchemaAttDef attdef, SchemaInfo sinfo, IValidationEventHandling eventHandling, string baseUriStr) { }

	private void CheckForwardRefs() { }

	private void CheckValue(string value, SchemaAttDef attdef) { }

	public override void CompleteValidation() { }

	public override object FindId(string name) { }

	private bool GenEntity(XmlQualifiedName qname) { }

	public override bool get_PreserveWhitespace() { }

	private SchemaEntity GetEntity(XmlQualifiedName qname, bool fParameterEntity) { }

	private void Init() { }

	private bool MeetsStandAloneConstraint() { }

	private bool Pop() { }

	private void ProcessElement() { }

	private void ProcessTokenizedType(XmlTokenizedType ttype, string name) { }

	private void Push(XmlQualifiedName elementName) { }

	public static void SetDefaultTypedValue(SchemaAttDef attdef, IDtdParserAdapter readerAdapter) { }

	public override void Validate() { }

	private void ValidateChildElement() { }

	private void ValidateElement() { }

	private void ValidateEndElement() { }

	private void ValidateEndStartElement() { }

	private void ValidatePIComment() { }

	private void ValidateStartElement() { }

}

