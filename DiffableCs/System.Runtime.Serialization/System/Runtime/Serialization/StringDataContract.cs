namespace System.Runtime.Serialization;

internal class StringDataContract : PrimitiveDataContract
{

	internal override string ReadMethodName
	{
		 get { } //Length: 64
	}

	internal override string WriteMethodName
	{
		 get { } //Length: 64
	}

	internal StringDataContract() { }

	internal StringDataContract(XmlDictionaryString name, XmlDictionaryString ns) { }

	internal override string get_ReadMethodName() { }

	internal override string get_WriteMethodName() { }

	public override object ReadXmlValue(XmlReaderDelegator reader, XmlObjectSerializerReadContext context) { }

	public override void WriteXmlValue(XmlWriterDelegator writer, object obj, XmlObjectSerializerWriteContext context) { }

}

