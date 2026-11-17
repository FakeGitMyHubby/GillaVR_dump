namespace System.Runtime.Serialization;

internal sealed class XmlDataContract : DataContract
{
	private class SurrogateDataContractCriticalHelper : DataContractCriticalHelper
	{
		private ISerializationSurrogate serializationSurrogate; //Field offset: 0x48

		internal ISerializationSurrogate SerializationSurrogate
		{
			 get { } //Length: 8
		}

		internal SurrogateDataContractCriticalHelper(Type type, ISerializationSurrogate serializationSurrogate) { }

		internal ISerializationSurrogate get_SerializationSurrogate() { }

	}

	private XmlDataContractCriticalHelper helper; //Field offset: 0x28

	internal override bool CanContainReferences
	{
		 get { } //Length: 8
	}

	internal CreateXmlSerializableDelegate CreateXmlSerializableDelegate
	{
		 get { } //Length: 332
	}

	internal override bool HasRoot
	{
		 get { } //Length: 28
	}

	internal bool IsAnonymous
	{
		 get { } //Length: 32
	}

	internal override bool IsBuiltInDataContract
	{
		 get { } //Length: 260
	}

	internal override Dictionary<XmlQualifiedName, DataContract> KnownDataContracts
	{
		 get { } //Length: 28
	}

	internal override XmlDictionaryString TopLevelElementName
	{
		 get { } //Length: 28
	}

	internal override XmlDictionaryString TopLevelElementNamespace
	{
		 get { } //Length: 28
	}

	internal XmlDataContract(Type type) { }

	[CompilerGenerated]
	private IXmlSerializable <GenerateCreateXmlSerializableDelegate>b__39_0() { }

	internal override bool Equals(object other, Dictionary<DataContractPairKey, object> checkedContracts) { }

	internal CreateXmlSerializableDelegate GenerateCreateXmlSerializableDelegate() { }

	internal override bool get_CanContainReferences() { }

	internal CreateXmlSerializableDelegate get_CreateXmlSerializableDelegate() { }

	internal override bool get_HasRoot() { }

	internal bool get_IsAnonymous() { }

	internal override bool get_IsBuiltInDataContract() { }

	internal override Dictionary<XmlQualifiedName, DataContract> get_KnownDataContracts() { }

	internal override XmlDictionaryString get_TopLevelElementName() { }

	internal override XmlDictionaryString get_TopLevelElementNamespace() { }

	public override int GetHashCode() { }

	public override object ReadXmlValue(XmlReaderDelegator xmlReader, XmlObjectSerializerReadContext context) { }

	public override void WriteXmlValue(XmlWriterDelegator xmlWriter, object obj, XmlObjectSerializerWriteContext context) { }

}

