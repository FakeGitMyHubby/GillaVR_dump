namespace System.Runtime.Serialization;

internal sealed class SurrogateDataContract : DataContract
{
	private class SpecialTypeDataContractCriticalHelper : DataContractCriticalHelper
	{

		internal SpecialTypeDataContractCriticalHelper(Type type, XmlDictionaryString name, XmlDictionaryString ns) { }

	}

	private SurrogateDataContractCriticalHelper helper; //Field offset: 0x28

	internal ISerializationSurrogate SerializationSurrogate
	{
		 get { } //Length: 24
	}

	internal SurrogateDataContract(Type type, ISerializationSurrogate serializationSurrogate) { }

	internal ISerializationSurrogate get_SerializationSurrogate() { }

	internal static object GetRealObject(IObjectReference obj, StreamingContext context) { }

	private object GetUninitializedObject(Type objType) { }

	public override object ReadXmlValue(XmlReaderDelegator xmlReader, XmlObjectSerializerReadContext context) { }

	private void SerializationSurrogateGetObjectData(object obj, SerializationInfo serInfo, StreamingContext context) { }

	private object SerializationSurrogateSetObjectData(object obj, SerializationInfo serInfo, StreamingContext context) { }

	public override void WriteXmlValue(XmlWriterDelegator xmlWriter, object obj, XmlObjectSerializerWriteContext context) { }

}

