namespace System.Runtime.Serialization;

internal class XmlObjectSerializerContext
{
	private static MethodInfo incrementItemCountMethod; //Field offset: 0x0
	protected XmlObjectSerializer serializer; //Field offset: 0x10
	protected DataContract rootTypeDataContract; //Field offset: 0x18
	internal ScopedKnownTypes scopedKnownTypes; //Field offset: 0x20
	protected Dictionary<XmlQualifiedName, DataContract> serializerKnownDataContracts; //Field offset: 0x30
	private bool isSerializerKnownDataContractsSetExplicit; //Field offset: 0x38
	protected IList<Type> serializerKnownTypeList; //Field offset: 0x40
	private int itemCount; //Field offset: 0x48
	private int maxItemsInObjectGraph; //Field offset: 0x4C
	private StreamingContext streamingContext; //Field offset: 0x50
	private bool ignoreExtensionDataObject; //Field offset: 0x60
	private DataContractResolver dataContractResolver; //Field offset: 0x68
	private KnownTypeDataContractResolver knownTypeResolver; //Field offset: 0x70

	protected DataContractResolver DataContractResolver
	{
		 get { } //Length: 8
	}

	internal bool IgnoreExtensionDataObject
	{
		 get { } //Length: 8
	}

	internal static MethodInfo IncrementItemCountMethod
	{
		 get { } //Length: 232
	}

	internal virtual bool IsGetOnlyCollection
	{
		 get { } //Length: 8
		 set { } //Length: 4
	}

	protected KnownTypeDataContractResolver KnownTypeResolver
	{
		 get { } //Length: 132
	}

	internal virtual SerializationMode Mode
	{
		 get { } //Length: 8
	}

	internal int RemainingItemCount
	{
		 get { } //Length: 12
	}

	private Dictionary<XmlQualifiedName, DataContract> SerializerKnownDataContracts
	{
		 get { } //Length: 88
	}

	internal XmlObjectSerializerContext(XmlObjectSerializer serializer, int maxItemsInObjectGraph, StreamingContext streamingContext, bool ignoreExtensionDataObject, DataContractResolver dataContractResolver) { }

	internal XmlObjectSerializerContext(XmlObjectSerializer serializer, int maxItemsInObjectGraph, StreamingContext streamingContext, bool ignoreExtensionDataObject) { }

	internal XmlObjectSerializerContext(DataContractSerializer serializer, DataContract rootTypeDataContract, DataContractResolver dataContractResolver) { }

	internal XmlObjectSerializerContext(NetDataContractSerializer serializer) { }

	internal virtual void CheckIfTypeSerializable(Type memberType, bool isMemberTypeSerializable) { }

	public void DemandMemberAccessPermission() { }

	public void DemandSerializationFormatterPermission() { }

	protected DataContractResolver get_DataContractResolver() { }

	internal bool get_IgnoreExtensionDataObject() { }

	internal static MethodInfo get_IncrementItemCountMethod() { }

	internal virtual bool get_IsGetOnlyCollection() { }

	protected KnownTypeDataContractResolver get_KnownTypeResolver() { }

	internal virtual SerializationMode get_Mode() { }

	internal int get_RemainingItemCount() { }

	private Dictionary<XmlQualifiedName, DataContract> get_SerializerKnownDataContracts() { }

	internal DataContract GetDataContract(Type type) { }

	internal virtual DataContract GetDataContract(RuntimeTypeHandle typeHandle, Type type) { }

	internal virtual DataContract GetDataContract(int id, RuntimeTypeHandle typeHandle) { }

	private DataContract GetDataContractFromSerializerKnownTypes(XmlQualifiedName qname) { }

	internal static Dictionary<XmlQualifiedName, DataContract> GetDataContractsForKnownTypes(IList<Type> knownTypeList) { }

	internal virtual DataContract GetDataContractSkipValidation(int typeId, RuntimeTypeHandle typeHandle, Type type) { }

	public StreamingContext GetStreamingContext() { }

	internal virtual Type GetSurrogatedType(Type type) { }

	public void IncrementItemCount(int count) { }

	internal bool IsKnownType(DataContract dataContract, Dictionary<XmlQualifiedName, DataContract> knownDataContracts, Type declaredType) { }

	internal bool IsKnownType(DataContract dataContract, Type declaredType) { }

	private DataContract ResolveDataContractFromDataContractResolver(XmlQualifiedName typeName, Type declaredType) { }

	protected DataContract ResolveDataContractFromKnownTypes(string typeName, string typeNs, DataContract memberTypeContract, Type declaredType) { }

	private DataContract ResolveDataContractFromKnownTypes(XmlQualifiedName typeName) { }

	protected virtual DataContract ResolveDataContractFromRootDataContract(XmlQualifiedName typeQName) { }

	internal Type ResolveNameFromKnownTypes(XmlQualifiedName typeName) { }

	internal virtual void set_IsGetOnlyCollection(bool value) { }

}

