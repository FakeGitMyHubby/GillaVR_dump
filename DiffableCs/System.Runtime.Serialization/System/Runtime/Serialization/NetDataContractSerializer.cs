namespace System.Runtime.Serialization;

public sealed class NetDataContractSerializer : XmlObjectSerializer
{
	private static Hashtable typeNameCache; //Field offset: 0x0
	private static Nullable<bool> unsafeTypeForwardingEnabled; //Field offset: 0x8
	private StreamingContext context; //Field offset: 0x10
	private SerializationBinder binder; //Field offset: 0x20
	private ISurrogateSelector surrogateSelector; //Field offset: 0x28
	private int maxItemsInObjectGraph; //Field offset: 0x30
	private bool ignoreExtensionDataObject; //Field offset: 0x34

	public SerializationBinder Binder
	{
		 get { } //Length: 8
	}

	public StreamingContext Context
	{
		 get { } //Length: 12
	}

	public bool IgnoreExtensionDataObject
	{
		 get { } //Length: 8
	}

	public int MaxItemsInObjectGraph
	{
		 get { } //Length: 8
	}

	public ISurrogateSelector SurrogateSelector
	{
		 get { } //Length: 8
	}

	internal static bool UnsafeTypeForwardingEnabled
	{
		 get { } //Length: 232
	}

	private static NetDataContractSerializer() { }

	public SerializationBinder get_Binder() { }

	public StreamingContext get_Context() { }

	public bool get_IgnoreExtensionDataObject() { }

	public int get_MaxItemsInObjectGraph() { }

	public ISurrogateSelector get_SurrogateSelector() { }

	internal static bool get_UnsafeTypeForwardingEnabled() { }

	internal static DataContract GetDataContractFromSurrogateSelector(ISurrogateSelector surrogateSelector, StreamingContext context, RuntimeTypeHandle typeHandle, Type type, ref Hashtable surrogateDataContracts) { }

	private static ISerializationSurrogate GetSurrogate(Type type, ISurrogateSelector surrogateSelector, StreamingContext context) { }

	internal static TypeInformation GetTypeInformation(Type type) { }

	private static bool IsAssemblyNameForwardingSafe(string originalAssemblyName, string newAssemblyName) { }

	private static bool IsPublicKeyTokenForwardingSafe(byte[] sourceToken, byte[] destinationToken) { }

	public override object ReadObject(XmlDictionaryReader reader, bool verifyObjectName) { }

	internal static void WriteClrTypeInfo(XmlWriterDelegator writer, DataContract dataContract, SerializationBinder binder) { }

	internal static void WriteClrTypeInfo(XmlWriterDelegator writer, Type dataContractType, SerializationBinder binder, SerializationInfo serInfo) { }

	private static void WriteClrTypeInfo(XmlWriterDelegator writer, string clrTypeName, string clrAssemblyName) { }

	internal static void WriteClrTypeInfo(XmlWriterDelegator writer, Type dataContractType, SerializationBinder binder, string defaultClrTypeName, string defaultClrAssemblyName) { }

	public override void WriteEndObject(XmlDictionaryWriter writer) { }

	public override void WriteObjectContent(XmlDictionaryWriter writer, object graph) { }

	public override void WriteStartObject(XmlDictionaryWriter writer, object graph) { }

}

