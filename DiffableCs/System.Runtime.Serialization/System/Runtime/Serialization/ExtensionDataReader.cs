namespace System.Runtime.Serialization;

[DefaultMember("Item")]
internal class ExtensionDataReader : XmlReader
{
	private class EnumDataContractCriticalHelper : DataContractCriticalHelper
	{
		private static Dictionary<Type, XmlQualifiedName> typeToName; //Field offset: 0x0
		private static Dictionary<XmlQualifiedName, Type> nameToType; //Field offset: 0x8
		private XmlQualifiedName baseContractName; //Field offset: 0x48
		private List<DataMember> members; //Field offset: 0x50
		private List<long> values; //Field offset: 0x58
		private bool isULong; //Field offset: 0x60
		private bool isFlags; //Field offset: 0x61
		private bool hasDataContract; //Field offset: 0x62
		private XmlDictionaryString[] childElementNames; //Field offset: 0x68

		internal XmlDictionaryString[] ChildElementNames
		{
			 get { } //Length: 8
		}

		internal bool IsFlags
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		internal bool IsULong
		{
			 get { } //Length: 8
		}

		internal List<DataMember> Members
		{
			 get { } //Length: 8
		}

		internal List<long> Values
		{
			 get { } //Length: 8
		}

		private static EnumDataContractCriticalHelper() { }

		internal EnumDataContractCriticalHelper(Type type) { }

		internal static void Add(Type type, string localName) { }

		internal XmlDictionaryString[] get_ChildElementNames() { }

		internal bool get_IsFlags() { }

		internal bool get_IsULong() { }

		internal List<DataMember> get_Members() { }

		internal List<long> get_Values() { }

		internal static XmlQualifiedName GetBaseContractName(Type type) { }

		private void ImportBaseType(Type baseType) { }

		private void ImportDataMembers() { }

		internal void set_IsFlags(bool value) { }

	}

	private static Dictionary<string, string> nsToPrefixTable; //Field offset: 0x0
	private static Dictionary<string, string> prefixToNsTable; //Field offset: 0x8
	private Hashtable cache; //Field offset: 0x10
	private ElementData[] elements; //Field offset: 0x18
	private ElementData element; //Field offset: 0x20
	private ElementData nextElement; //Field offset: 0x28
	private ReadState readState; //Field offset: 0x30
	private ExtensionDataNodeType internalNodeType; //Field offset: 0x34
	private XmlNodeType nodeType; //Field offset: 0x38
	private int depth; //Field offset: 0x3C
	private string localName; //Field offset: 0x40
	private string ns; //Field offset: 0x48
	private string prefix; //Field offset: 0x50
	private string value; //Field offset: 0x58
	private int attributeCount; //Field offset: 0x60
	private int attributeIndex; //Field offset: 0x64
	private XmlNodeReader xmlNodeReader; //Field offset: 0x68
	private Queue<IDataNode> deserializedDataNodes; //Field offset: 0x70
	private XmlObjectSerializerReadContext context; //Field offset: 0x78

	public override int AttributeCount
	{
		 get { } //Length: 52
	}

	public override string BaseURI
	{
		 get { } //Length: 68
	}

	public override int Depth
	{
		 get { } //Length: 48
	}

	public override bool EOF
	{
		 get { } //Length: 60
	}

	public override bool IsDefault
	{
		 get { } //Length: 52
	}

	public override bool IsEmptyElement
	{
		 get { } //Length: 52
	}

	private bool IsXmlDataNode
	{
		 get { } //Length: 16
	}

	public override string LocalName
	{
		 get { } //Length: 48
	}

	public override string Name
	{
		 get { } //Length: 64
	}

	public override string NamespaceURI
	{
		 get { } //Length: 48
	}

	public override XmlNameTable NameTable
	{
		 get { } //Length: 52
	}

	public override XmlNodeType NodeType
	{
		 get { } //Length: 48
	}

	public override string Prefix
	{
		 get { } //Length: 48
	}

	public override char QuoteChar
	{
		 get { } //Length: 52
	}

	public override ReadState ReadState
	{
		 get { } //Length: 52
	}

	public override string Value
	{
		 get { } //Length: 48
	}

	public override string XmlLang
	{
		 get { } //Length: 68
	}

	public override XmlSpace XmlSpace
	{
		 get { } //Length: 52
	}

	private static ExtensionDataReader() { }

	internal ExtensionDataReader(XmlObjectSerializerReadContext context) { }

	private void AddDeserializedDataNode(IDataNode node) { }

	private static void AddPrefix(string prefix, string ns) { }

	private bool CheckIfNodeHandled(IDataNode node) { }

	public override void Close() { }

	public override int get_AttributeCount() { }

	public override string get_BaseURI() { }

	public override int get_Depth() { }

	public override bool get_EOF() { }

	public override bool get_IsDefault() { }

	public override bool get_IsEmptyElement() { }

	private bool get_IsXmlDataNode() { }

	public override string get_LocalName() { }

	public override string get_Name() { }

	public override string get_NamespaceURI() { }

	public override XmlNameTable get_NameTable() { }

	public override XmlNodeType get_NodeType() { }

	public override string get_Prefix() { }

	public override char get_QuoteChar() { }

	public override ReadState get_ReadState() { }

	public override string get_Value() { }

	public override string get_XmlLang() { }

	public override XmlSpace get_XmlSpace() { }

	public override string GetAttribute(int i) { }

	public override string GetAttribute(string name, string namespaceURI) { }

	public override string GetAttribute(string name) { }

	internal IDataNode GetCurrentNode() { }

	private ElementData GetNextElement() { }

	internal static string GetPrefix(string ns) { }

	private void GrowElementsIfNeeded() { }

	private bool IsElementNode(ExtensionDataNodeType nodeType) { }

	public override string LookupNamespace(string prefix) { }

	private void MoveNext(IDataNode dataNode) { }

	private void MoveNextInClass(ClassDataNode dataNode) { }

	private void MoveNextInCollection(CollectionDataNode dataNode) { }

	private void MoveNextInISerializable(ISerializableDataNode dataNode) { }

	private void MoveNextInXml(XmlDataNode dataNode) { }

	public override bool MoveToAttribute(string name, string namespaceURI) { }

	public override void MoveToAttribute(int index) { }

	public override bool MoveToAttribute(string name) { }

	private void MoveToDeserializedObject(IDataNode dataNode) { }

	public override bool MoveToElement() { }

	public override bool MoveToFirstAttribute() { }

	public override bool MoveToNextAttribute() { }

	private bool MoveToText(Type type, IDataNode dataNode, bool isTypedNode) { }

	private void PopElement() { }

	private void PushElement() { }

	public override bool Read() { }

	public override bool ReadAttributeValue() { }

	internal void Reset() { }

	public override void ResolveEntity() { }

	internal void SetDataNode(IDataNode dataNode, string name, string ns) { }

	internal void SetDeserializedValue(object obj) { }

	private void SetElement() { }

	private void SetNextElement(IDataNode node, string name, string ns, string prefix) { }

	public override void Skip() { }

}

