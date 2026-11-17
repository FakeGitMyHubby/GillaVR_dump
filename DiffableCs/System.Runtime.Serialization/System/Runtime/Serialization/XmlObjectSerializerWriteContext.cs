namespace System.Runtime.Serialization;

internal class XmlObjectSerializerWriteContext : XmlObjectSerializerContext
{
	private ObjectReferenceStack byValObjectsInScope; //Field offset: 0x78
	private XmlSerializableWriter xmlSerializableWriter; //Field offset: 0x98
	protected bool preserveObjectReferences; //Field offset: 0xA0
	private ObjectToIdCache serializedObjects; //Field offset: 0xA8
	private bool isGetOnlyCollection; //Field offset: 0xB0
	private readonly bool unsafeTypeForwardingEnabled; //Field offset: 0xB1
	protected bool serializeReadOnlyTypes; //Field offset: 0xB2

	internal override bool IsGetOnlyCollection
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	protected ObjectToIdCache SerializedObjects
	{
		 get { } //Length: 112
	}

	internal bool SerializeReadOnlyTypes
	{
		 get { } //Length: 8
	}

	internal bool UnsafeTypeForwardingEnabled
	{
		 get { } //Length: 8
	}

	protected XmlObjectSerializerWriteContext(DataContractSerializer serializer, DataContract rootTypeDataContract, DataContractResolver resolver) { }

	protected XmlObjectSerializerWriteContext(NetDataContractSerializer serializer) { }

	internal static XmlObjectSerializerWriteContext CreateContext(DataContractSerializer serializer, DataContract rootTypeDataContract, DataContractResolver dataContractResolver) { }

	internal static XmlObjectSerializerWriteContext CreateContext(NetDataContractSerializer serializer, Hashtable surrogateDataContracts) { }

	internal override bool get_IsGetOnlyCollection() { }

	protected ObjectToIdCache get_SerializedObjects() { }

	internal bool get_SerializeReadOnlyTypes() { }

	internal bool get_UnsafeTypeForwardingEnabled() { }

	public static T GetDefaultValue() { }

	public static bool GetHasValue(Nullable<T> value) { }

	public static T GetNullableValue(Nullable<T> value) { }

	internal void GetObjectData(ISerializable obj, SerializationInfo serInfo, StreamingContext context) { }

	internal void HandleGraphAtTopLevel(XmlWriterDelegator writer, object obj, DataContract contract) { }

	public void IncrementArrayCount(XmlWriterDelegator xmlWriter, Array array) { }

	public void IncrementCollectionCount(XmlWriterDelegator xmlWriter, ICollection collection) { }

	private void IncrementCollectionCount(XmlWriterDelegator xmlWriter, int size) { }

	public void IncrementCollectionCountGeneric(XmlWriterDelegator xmlWriter, ICollection<T> collection) { }

	public virtual void InternalSerialize(XmlWriterDelegator xmlWriter, object obj, bool isDeclaredType, bool writeXsiType, int declaredTypeID, RuntimeTypeHandle declaredTypeHandle) { }

	public void InternalSerializeReference(XmlWriterDelegator xmlWriter, object obj, bool isDeclaredType, bool writeXsiType, int declaredTypeID, RuntimeTypeHandle declaredTypeHandle) { }

	internal virtual void OnEndHandleReference(XmlWriterDelegator xmlWriter, object obj, bool canContainCyclicReference) { }

	internal bool OnHandleIsReference(XmlWriterDelegator xmlWriter, DataContract contract, object obj) { }

	internal virtual bool OnHandleReference(XmlWriterDelegator xmlWriter, object obj, bool canContainCyclicReference) { }

	private bool ResolveType(Type objectType, Type declaredType, out XmlDictionaryString typeName, out XmlDictionaryString typeNamespace) { }

	protected void SerializeAndVerifyType(DataContract dataContract, XmlWriterDelegator xmlWriter, object obj, bool verifyKnownType, RuntimeTypeHandle declaredTypeHandle, Type declaredType) { }

	internal void SerializeWithoutXsiType(DataContract dataContract, XmlWriterDelegator xmlWriter, object obj, RuntimeTypeHandle declaredTypeHandle) { }

	protected virtual void SerializeWithXsiType(XmlWriterDelegator xmlWriter, object obj, RuntimeTypeHandle objectTypeHandle, Type objectType, int declaredTypeID, RuntimeTypeHandle declaredTypeHandle, Type declaredType) { }

	internal virtual void SerializeWithXsiTypeAtTopLevel(DataContract dataContract, XmlWriterDelegator xmlWriter, object obj, RuntimeTypeHandle originalDeclaredTypeHandle, Type graphType) { }

	internal override void set_IsGetOnlyCollection(bool value) { }

	internal void StoreIsGetOnlyCollection() { }

	public static void ThrowRequiredMemberMustBeEmitted(string memberName, Type type) { }

	internal bool TryWriteDeserializedExtensionData(XmlWriterDelegator xmlWriter, IDataNode dataNode) { }

	public virtual void WriteAnyType(XmlWriterDelegator xmlWriter, object value) { }

	internal virtual void WriteArraySize(XmlWriterDelegator xmlWriter, int size) { }

	public virtual void WriteBase64(XmlWriterDelegator xmlWriter, byte[] value) { }

	public virtual void WriteBase64(XmlWriterDelegator xmlWriter, byte[] value, XmlDictionaryString name, XmlDictionaryString ns) { }

	internal virtual bool WriteClrTypeInfo(XmlWriterDelegator xmlWriter, Type dataContractType, SerializationInfo serInfo) { }

	internal virtual bool WriteClrTypeInfo(XmlWriterDelegator xmlWriter, DataContract dataContract) { }

	internal virtual bool WriteClrTypeInfo(XmlWriterDelegator xmlWriter, Type dataContractType, string clrTypeName, string clrAssemblyName) { }

	protected virtual void WriteDataContractValue(DataContract dataContract, XmlWriterDelegator xmlWriter, object obj, RuntimeTypeHandle declaredTypeHandle) { }

	private void WriteExtensionClassData(XmlWriterDelegator xmlWriter, ClassDataNode dataNode) { }

	private void WriteExtensionCollectionData(XmlWriterDelegator xmlWriter, CollectionDataNode dataNode) { }

	public void WriteExtensionData(XmlWriterDelegator xmlWriter, ExtensionDataObject extensionData, int memberIndex) { }

	private void WriteExtensionDataMember(XmlWriterDelegator xmlWriter, ExtensionDataMember member) { }

	internal virtual void WriteExtensionDataTypeInfo(XmlWriterDelegator xmlWriter, IDataNode dataNode) { }

	internal void WriteExtensionDataValue(XmlWriterDelegator xmlWriter, IDataNode dataNode) { }

	private void WriteExtensionISerializableData(XmlWriterDelegator xmlWriter, ISerializableDataNode dataNode) { }

	private void WriteExtensionXmlData(XmlWriterDelegator xmlWriter, XmlDataNode dataNode) { }

	public void WriteISerializable(XmlWriterDelegator xmlWriter, ISerializable obj) { }

	internal void WriteIXmlSerializable(XmlWriterDelegator xmlWriter, object obj) { }

	private static void WriteIXmlSerializable(XmlWriterDelegator xmlWriter, object obj, XmlSerializableWriter xmlSerializableWriter) { }

	protected virtual void WriteNull(XmlWriterDelegator xmlWriter) { }

	public void WriteNull(XmlWriterDelegator xmlWriter, Type memberType, bool isMemberTypeSerializable) { }

	internal void WriteNull(XmlWriterDelegator xmlWriter, Type memberType, bool isMemberTypeSerializable, XmlDictionaryString name, XmlDictionaryString ns) { }

	public virtual void WriteQName(XmlWriterDelegator xmlWriter, XmlQualifiedName value, XmlDictionaryString name, XmlDictionaryString ns) { }

	public virtual void WriteQName(XmlWriterDelegator xmlWriter, XmlQualifiedName value) { }

	private void WriteResolvedTypeInfo(XmlWriterDelegator writer, Type objectType, Type declaredType) { }

	internal static void WriteRootIXmlSerializable(XmlWriterDelegator xmlWriter, object obj) { }

	internal void WriteSerializationInfo(XmlWriterDelegator xmlWriter, Type objType, SerializationInfo serInfo) { }

	public virtual void WriteString(XmlWriterDelegator xmlWriter, string value, XmlDictionaryString name, XmlDictionaryString ns) { }

	public virtual void WriteString(XmlWriterDelegator xmlWriter, string value) { }

	protected virtual void WriteTypeInfo(XmlWriterDelegator writer, string dataContractName, string dataContractNamespace) { }

	protected virtual bool WriteTypeInfo(XmlWriterDelegator writer, DataContract contract, DataContract declaredContract) { }

	protected virtual void WriteTypeInfo(XmlWriterDelegator writer, XmlDictionaryString dataContractName, XmlDictionaryString dataContractNamespace) { }

	public virtual void WriteUri(XmlWriterDelegator xmlWriter, Uri value, XmlDictionaryString name, XmlDictionaryString ns) { }

	public virtual void WriteUri(XmlWriterDelegator xmlWriter, Uri value) { }

}

