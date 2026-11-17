namespace System.Runtime.Serialization;

public sealed class DataContractSerializer : XmlObjectSerializer
{
	private Type rootType; //Field offset: 0x10
	private DataContract rootContract; //Field offset: 0x18
	private bool needsContractNsAtRoot; //Field offset: 0x20
	private XmlDictionaryString rootName; //Field offset: 0x28
	private XmlDictionaryString rootNamespace; //Field offset: 0x30
	private int maxItemsInObjectGraph; //Field offset: 0x38
	private bool ignoreExtensionDataObject; //Field offset: 0x3C
	private bool preserveObjectReferences; //Field offset: 0x3D
	private IDataContractSurrogate dataContractSurrogate; //Field offset: 0x40
	internal IList<Type> knownTypeList; //Field offset: 0x48
	internal Dictionary<XmlQualifiedName, DataContract> knownDataContracts; //Field offset: 0x50
	private DataContractResolver dataContractResolver; //Field offset: 0x58
	private bool serializeReadOnlyTypes; //Field offset: 0x60

	public DataContractResolver DataContractResolver
	{
		 get { } //Length: 8
	}

	public IDataContractSurrogate DataContractSurrogate
	{
		 get { } //Length: 8
	}

	public bool IgnoreExtensionDataObject
	{
		 get { } //Length: 8
	}

	internal override Dictionary<XmlQualifiedName, DataContract> KnownDataContracts
	{
		 get { } //Length: 64
	}

	public int MaxItemsInObjectGraph
	{
		 get { } //Length: 8
	}

	public bool PreserveObjectReferences
	{
		 get { } //Length: 8
	}

	private DataContract RootContract
	{
		 get { } //Length: 124
	}

	public bool SerializeReadOnlyTypes
	{
		 get { } //Length: 8
	}

	public DataContractSerializer(Type type) { }

	public DataContractSerializer(Type type, IEnumerable<Type> knownTypes) { }

	public DataContractSerializer(Type type, IEnumerable<Type> knownTypes, int maxItemsInObjectGraph, bool ignoreExtensionDataObject, bool preserveObjectReferences, IDataContractSurrogate dataContractSurrogate) { }

	public DataContractSerializer(Type type, IEnumerable<Type> knownTypes, int maxItemsInObjectGraph, bool ignoreExtensionDataObject, bool preserveObjectReferences, IDataContractSurrogate dataContractSurrogate, DataContractResolver dataContractResolver) { }

	public DataContractResolver get_DataContractResolver() { }

	public IDataContractSurrogate get_DataContractSurrogate() { }

	public bool get_IgnoreExtensionDataObject() { }

	internal override Dictionary<XmlQualifiedName, DataContract> get_KnownDataContracts() { }

	public int get_MaxItemsInObjectGraph() { }

	public bool get_PreserveObjectReferences() { }

	private DataContract get_RootContract() { }

	public bool get_SerializeReadOnlyTypes() { }

	internal static DataContract GetDataContract(DataContract declaredTypeContract, Type declaredType, Type objectType) { }

	internal override Type GetDeserializeType() { }

	internal override Type GetSerializeType(object graph) { }

	internal static Type GetSurrogatedType(IDataContractSurrogate dataContractSurrogate, Type type) { }

	private void Initialize(Type type, IEnumerable<Type> knownTypes, int maxItemsInObjectGraph, bool ignoreExtensionDataObject, bool preserveObjectReferences, IDataContractSurrogate dataContractSurrogate, DataContractResolver dataContractResolver, bool serializeReadOnlyTypes) { }

	internal override bool InternalIsStartObject(XmlReaderDelegator reader) { }

	internal override object InternalReadObject(XmlReaderDelegator xmlReader, bool verifyObjectName, DataContractResolver dataContractResolver) { }

	internal override object InternalReadObject(XmlReaderDelegator xmlReader, bool verifyObjectName) { }

	internal override void InternalWriteEndObject(XmlWriterDelegator writer) { }

	internal override void InternalWriteObject(XmlWriterDelegator writer, object graph) { }

	internal override void InternalWriteObject(XmlWriterDelegator writer, object graph, DataContractResolver dataContractResolver) { }

	internal void InternalWriteObjectContent(XmlWriterDelegator writer, object graph, DataContractResolver dataContractResolver) { }

	internal override void InternalWriteObjectContent(XmlWriterDelegator writer, object graph) { }

	internal override void InternalWriteStartObject(XmlWriterDelegator writer, object graph) { }

	public override object ReadObject(XmlReader reader, bool verifyObjectName) { }

	public override object ReadObject(XmlDictionaryReader reader, bool verifyObjectName) { }

	internal static object SurrogateToDataContractType(IDataContractSurrogate dataContractSurrogate, object oldObj, Type surrogatedDeclaredType, ref Type objType) { }

	public override void WriteEndObject(XmlWriter writer) { }

	public override void WriteEndObject(XmlDictionaryWriter writer) { }

	public override void WriteObjectContent(XmlDictionaryWriter writer, object graph) { }

	public override void WriteObjectContent(XmlWriter writer, object graph) { }

	public override void WriteStartObject(XmlDictionaryWriter writer, object graph) { }

	public override void WriteStartObject(XmlWriter writer, object graph) { }

}

