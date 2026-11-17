namespace System.Runtime.Serialization;

internal class XmlObjectSerializerWriteContextComplex : XmlObjectSerializerWriteContext
{
	protected IDataContractSurrogate dataContractSurrogate; //Field offset: 0xB8
	private SerializationMode mode; //Field offset: 0xC0
	private SerializationBinder binder; //Field offset: 0xC8
	private ISurrogateSelector surrogateSelector; //Field offset: 0xD0
	private StreamingContext streamingContext; //Field offset: 0xD8
	private Hashtable surrogateDataContracts; //Field offset: 0xE8

	internal override SerializationMode Mode
	{
		 get { } //Length: 8
	}

	internal XmlObjectSerializerWriteContextComplex(DataContractSerializer serializer, DataContract rootTypeDataContract, DataContractResolver dataContractResolver) { }

	internal XmlObjectSerializerWriteContextComplex(NetDataContractSerializer serializer, Hashtable surrogateDataContracts) { }

	internal override void CheckIfTypeSerializable(Type memberType, bool isMemberTypeSerializable) { }

	private bool CheckIfTypeSerializableForSharedTypeMode(Type memberType) { }

	internal override SerializationMode get_Mode() { }

	internal override DataContract GetDataContract(RuntimeTypeHandle typeHandle, Type type) { }

	internal override DataContract GetDataContract(int id, RuntimeTypeHandle typeHandle) { }

	internal override DataContract GetDataContractSkipValidation(int typeId, RuntimeTypeHandle typeHandle, Type type) { }

	internal override Type GetSurrogatedType(Type type) { }

	public override void InternalSerialize(XmlWriterDelegator xmlWriter, object obj, bool isDeclaredType, bool writeXsiType, int declaredTypeID, RuntimeTypeHandle declaredTypeHandle) { }

	private void InternalSerializeWithSurrogate(XmlWriterDelegator xmlWriter, object obj, bool isDeclaredType, bool writeXsiType, int declaredTypeID, RuntimeTypeHandle declaredTypeHandle) { }

	internal override void OnEndHandleReference(XmlWriterDelegator xmlWriter, object obj, bool canContainCyclicReference) { }

	internal override bool OnHandleReference(XmlWriterDelegator xmlWriter, object obj, bool canContainCyclicReference) { }

	public override void WriteAnyType(XmlWriterDelegator xmlWriter, object value) { }

	internal override void WriteArraySize(XmlWriterDelegator xmlWriter, int size) { }

	public override void WriteBase64(XmlWriterDelegator xmlWriter, byte[] value, XmlDictionaryString name, XmlDictionaryString ns) { }

	public override void WriteBase64(XmlWriterDelegator xmlWriter, byte[] value) { }

	internal override bool WriteClrTypeInfo(XmlWriterDelegator xmlWriter, Type dataContractType, SerializationInfo serInfo) { }

	internal override bool WriteClrTypeInfo(XmlWriterDelegator xmlWriter, Type dataContractType, string clrTypeName, string clrAssemblyName) { }

	internal override bool WriteClrTypeInfo(XmlWriterDelegator xmlWriter, DataContract dataContract) { }

	public override void WriteQName(XmlWriterDelegator xmlWriter, XmlQualifiedName value) { }

	public override void WriteQName(XmlWriterDelegator xmlWriter, XmlQualifiedName value, XmlDictionaryString name, XmlDictionaryString ns) { }

	public override void WriteString(XmlWriterDelegator xmlWriter, string value, XmlDictionaryString name, XmlDictionaryString ns) { }

	public override void WriteString(XmlWriterDelegator xmlWriter, string value) { }

	public override void WriteUri(XmlWriterDelegator xmlWriter, Uri value, XmlDictionaryString name, XmlDictionaryString ns) { }

	public override void WriteUri(XmlWriterDelegator xmlWriter, Uri value) { }

}

