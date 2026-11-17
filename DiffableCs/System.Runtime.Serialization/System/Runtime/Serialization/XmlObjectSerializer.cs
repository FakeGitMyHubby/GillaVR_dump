namespace System.Runtime.Serialization;

public abstract class XmlObjectSerializer
{
	private static IFormatterConverter formatterConverter; //Field offset: 0x0

	internal static IFormatterConverter FormatterConverter
	{
		 get { } //Length: 156
	}

	internal virtual Dictionary<XmlQualifiedName, DataContract> KnownDataContracts
	{
		 get { } //Length: 8
	}

	protected XmlObjectSerializer() { }

	internal bool CheckIfNeedsContractNsAtRoot(XmlDictionaryString name, XmlDictionaryString ns, DataContract contract) { }

	internal static void CheckNull(object obj, string name) { }

	internal static SerializationException CreateSerializationException(string errorMessage, Exception innerException) { }

	internal static SerializationException CreateSerializationException(string errorMessage) { }

	internal static Exception CreateSerializationExceptionWithReaderDetails(string errorMessage, XmlReaderDelegator reader) { }

	internal static IFormatterConverter get_FormatterConverter() { }

	internal virtual Dictionary<XmlQualifiedName, DataContract> get_KnownDataContracts() { }

	internal virtual Type GetDeserializeType() { }

	internal virtual Type GetSerializeType(object graph) { }

	private static string GetTypeInfo(Type type) { }

	private static string GetTypeInfoError(string errorMessage, Type type, Exception innerException) { }

	internal virtual bool InternalIsStartObject(XmlReaderDelegator reader) { }

	internal virtual object InternalReadObject(XmlReaderDelegator reader, bool verifyObjectName, DataContractResolver dataContractResolver) { }

	internal virtual object InternalReadObject(XmlReaderDelegator reader, bool verifyObjectName) { }

	internal virtual void InternalWriteEndObject(XmlWriterDelegator writer) { }

	internal virtual void InternalWriteObject(XmlWriterDelegator writer, object graph, DataContractResolver dataContractResolver) { }

	internal virtual void InternalWriteObject(XmlWriterDelegator writer, object graph) { }

	internal virtual void InternalWriteObjectContent(XmlWriterDelegator writer, object graph) { }

	internal virtual void InternalWriteStartObject(XmlWriterDelegator writer, object graph) { }

	internal static bool IsContractDeclared(DataContract contract, DataContract declaredContract) { }

	internal bool IsRootElement(XmlReaderDelegator reader, DataContract contract, XmlDictionaryString name, XmlDictionaryString ns) { }

	internal bool IsRootXmlAny(XmlDictionaryString rootName, DataContract contract) { }

	internal bool IsStartElement(XmlReaderDelegator reader) { }

	public virtual object ReadObject(XmlDictionaryReader reader) { }

	public virtual object ReadObject(XmlReader reader, bool verifyObjectName) { }

	public abstract object ReadObject(XmlDictionaryReader reader, bool verifyObjectName) { }

	internal object ReadObjectHandleExceptions(XmlReaderDelegator reader, bool verifyObjectName) { }

	internal object ReadObjectHandleExceptions(XmlReaderDelegator reader, bool verifyObjectName, DataContractResolver dataContractResolver) { }

	internal static string TryAddLineInfo(XmlReaderDelegator reader, string errorMessage) { }

	public virtual void WriteEndObject(XmlWriter writer) { }

	public abstract void WriteEndObject(XmlDictionaryWriter writer) { }

	internal void WriteEndObjectHandleExceptions(XmlWriterDelegator writer) { }

	internal static void WriteNull(XmlWriterDelegator writer) { }

	public virtual void WriteObject(XmlDictionaryWriter writer, object graph) { }

	public abstract void WriteObjectContent(XmlDictionaryWriter writer, object graph) { }

	public virtual void WriteObjectContent(XmlWriter writer, object graph) { }

	internal void WriteObjectContentHandleExceptions(XmlWriterDelegator writer, object graph) { }

	internal void WriteObjectHandleExceptions(XmlWriterDelegator writer, object graph, DataContractResolver dataContractResolver) { }

	internal void WriteObjectHandleExceptions(XmlWriterDelegator writer, object graph) { }

	internal void WriteRootElement(XmlWriterDelegator writer, DataContract contract, XmlDictionaryString name, XmlDictionaryString ns, bool needsContractNsAtRoot) { }

	public virtual void WriteStartObject(XmlWriter writer, object graph) { }

	public abstract void WriteStartObject(XmlDictionaryWriter writer, object graph) { }

	internal void WriteStartObjectHandleExceptions(XmlWriterDelegator writer, object graph) { }

}

