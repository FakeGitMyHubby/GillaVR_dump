namespace System.Runtime.Serialization;

internal class XmlObjectSerializerReadContext : XmlObjectSerializerContext
{
	internal Attributes attributes; //Field offset: 0x78
	private HybridObjectCache deserializedObjects; //Field offset: 0x80
	private XmlSerializableReader xmlSerializableReader; //Field offset: 0x88
	private XmlDocument xmlDocument; //Field offset: 0x90
	private Attributes attributesInXmlData; //Field offset: 0x98
	private XmlReaderDelegator extensionDataReader; //Field offset: 0xA0
	private object getOnlyCollectionValue; //Field offset: 0xA8
	private bool isGetOnlyCollection; //Field offset: 0xB0

	private HybridObjectCache DeserializedObjects
	{
		 get { } //Length: 112
	}

	private XmlDocument Document
	{
		 get { } //Length: 112
	}

	internal override bool IsGetOnlyCollection
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal XmlObjectSerializerReadContext(DataContractSerializer serializer, DataContract rootTypeDataContract, DataContractResolver dataContractResolver) { }

	private XmlAttribute AddNamespaceDeclaration(string prefix, string ns) { }

	public void AddNewObject(object obj) { }

	public void AddNewObjectWithId(string id, object obj) { }

	public void CheckEndOfArray(XmlReaderDelegator xmlReader, int arraySize, XmlDictionaryString itemName, XmlDictionaryString itemNamespace) { }

	internal static XmlObjectSerializerReadContext CreateContext(DataContractSerializer serializer, DataContract rootTypeDataContract, DataContractResolver dataContractResolver) { }

	protected virtual XmlReaderDelegator CreateReaderDelegatorForReader(XmlReader xmlReader) { }

	internal XmlReaderDelegator CreateReaderOverChildNodes(IList<XmlAttribute> xmlAttributes, IList<XmlNode> xmlChildNodes) { }

	public static Exception CreateUnexpectedStateException(XmlNodeType expectedState, XmlReaderDelegator xmlReader) { }

	internal static XmlNode CreateWrapperXmlElement(XmlDocument document, IList<XmlAttribute> xmlAttributes, IList<XmlNode> xmlChildNodes, string prefix, string localName, string ns) { }

	private object DeserializeFromExtensionData(IDataNode dataNode, Type type, string name, string ns) { }

	public static V[] EnsureArraySize(V[] array, int index) { }

	private HybridObjectCache get_DeserializedObjects() { }

	private XmlDocument get_Document() { }

	internal override bool get_IsGetOnlyCollection() { }

	internal virtual int GetArraySize() { }

	internal object GetCollectionMember() { }

	public object GetExistingObject(string id, Type type, string name, string ns) { }

	private object GetExistingObjectOrExtensionData(string id) { }

	public int GetMemberIndex(XmlReaderDelegator xmlReader, XmlDictionaryString[] memberNames, XmlDictionaryString[] memberNamespaces, int memberIndex, ExtensionDataObject extensionData) { }

	public int GetMemberIndexWithRequiredMembers(XmlReaderDelegator xmlReader, XmlDictionaryString[] memberNames, XmlDictionaryString[] memberNamespaces, int memberIndex, int requiredIndex, ExtensionDataObject extensionData) { }

	public string GetObjectId() { }

	public object GetRealObject(IObjectReference obj, string id) { }

	protected void HandleMemberNotFound(XmlReaderDelegator xmlReader, ExtensionDataObject extensionData, int memberIndex) { }

	internal void HandleUnknownElement(XmlReaderDelegator xmlReader, ExtensionDataObject extensionData, int memberIndex) { }

	protected void InitializeExtensionDataNode(IDataNode dataNode, string dataContractName, string dataContractNamespace) { }

	internal virtual object InternalDeserialize(XmlReaderDelegator xmlReader, Type declaredType, string name, string ns) { }

	internal virtual object InternalDeserialize(XmlReaderDelegator xmlReader, Type declaredType, DataContract dataContract, string name, string ns) { }

	public virtual object InternalDeserialize(XmlReaderDelegator xmlReader, int id, RuntimeTypeHandle declaredTypeHandle, string name, string ns) { }

	protected object InternalDeserialize(XmlReaderDelegator reader, string name, string ns, Type declaredType, ref DataContract dataContract) { }

	private bool IsContentNode(XmlNodeType nodeType) { }

	protected virtual bool IsReadingClassExtensionData(XmlReaderDelegator xmlReader) { }

	protected virtual bool IsReadingCollectionExtensionData(XmlReaderDelegator xmlReader) { }

	public static bool MoveToNextElement(XmlReaderDelegator xmlReader) { }

	internal static void ParseQualifiedName(string qname, XmlReaderDelegator xmlReader, out string name, out string ns, out string prefix) { }

	public static void Read(XmlReaderDelegator xmlReader) { }

	private IDataNode ReadAndResolveUnknownXmlData(XmlReaderDelegator xmlReader, IDictionary<string, string> namespaces, string dataContractName, string dataContractNamespace) { }

	internal virtual void ReadAttributes(XmlReaderDelegator xmlReader) { }

	protected virtual object ReadDataContractValue(DataContract dataContract, XmlReaderDelegator reader) { }

	private ExtensionDataMember ReadExtensionDataMember(XmlReaderDelegator xmlReader, int memberIndex) { }

	private IDataNode ReadExtensionDataValue(XmlReaderDelegator xmlReader, string dataContractName, string dataContractNamespace) { }

	public IDataNode ReadExtensionDataValue(XmlReaderDelegator xmlReader) { }

	public string ReadIfNullOrRef(XmlReaderDelegator xmlReader, Type memberType, bool isMemberTypeSerializable) { }

	internal static object ReadIXmlSerializable(XmlSerializableReader xmlSerializableReader, XmlReaderDelegator xmlReader, XmlDataContract xmlDataContract, bool isMemberType) { }

	internal object ReadIXmlSerializable(XmlReaderDelegator xmlReader, XmlDataContract xmlDataContract, bool isMemberType) { }

	protected virtual IDataNode ReadPrimitiveExtensionDataValue(XmlReaderDelegator xmlReader, string dataContractName, string dataContractNamespace) { }

	internal static object ReadRootIXmlSerializable(XmlReaderDelegator xmlReader, XmlDataContract xmlDataContract, bool isMemberType) { }

	public SerializationInfo ReadSerializationInfo(XmlReaderDelegator xmlReader, Type type) { }

	private ClassDataNode ReadUnknownClassData(XmlReaderDelegator xmlReader, string dataContractName, string dataContractNamespace) { }

	private CollectionDataNode ReadUnknownCollectionData(XmlReaderDelegator xmlReader, string dataContractName, string dataContractNamespace) { }

	private ISerializableDataNode ReadUnknownISerializableData(XmlReaderDelegator xmlReader, string dataContractName, string dataContractNamespace) { }

	private IDataNode ReadUnknownPrimitiveData(XmlReaderDelegator xmlReader, Type type, string dataContractName, string dataContractNamespace) { }

	private IDataNode ReadUnknownXmlData(XmlReaderDelegator xmlReader, string dataContractName, string dataContractNamespace) { }

	public void ReplaceDeserializedObject(string id, object oldObj, object newObj) { }

	private bool ReplaceScopedKnownTypesTop(Dictionary<XmlQualifiedName, DataContract> knownDataContracts, bool knownTypesAddedInCurrentScope) { }

	public void ResetAttributes() { }

	protected virtual DataContract ResolveDataContractFromTypeName() { }

	internal override void set_IsGetOnlyCollection(bool value) { }

	public void SkipUnknownElement(XmlReaderDelegator xmlReader) { }

	protected virtual void StartReadExtensionDataValue(XmlReaderDelegator xmlReader) { }

	internal void StoreCollectionMemberInfo(object collectionMember) { }

	internal static void ThrowArrayExceededSizeException(int arraySize, Type type) { }

	internal static void ThrowNullValueReturnedForGetOnlyCollectionException(Type type) { }

	public static void ThrowRequiredMemberMissingException(XmlReaderDelegator xmlReader, int memberIndex, int requiredIndex, XmlDictionaryString[] memberNames) { }

	public static T[] TrimArraySize(T[] array, int size) { }

	protected bool TryHandleNullOrRef(XmlReaderDelegator reader, Type declaredType, string name, string ns, ref object retObj) { }

}

