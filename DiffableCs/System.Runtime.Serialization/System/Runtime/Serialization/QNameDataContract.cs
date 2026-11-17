namespace System.Runtime.Serialization;

internal class QNameDataContract : PrimitiveDataContract
{

	internal override bool IsPrimitive
	{
		 get { } //Length: 8
	}

	internal override string ReadMethodName
	{
		 get { } //Length: 64
	}

	internal override string WriteMethodName
	{
		 get { } //Length: 64
	}

	internal QNameDataContract() { }

	internal override bool get_IsPrimitive() { }

	internal override string get_ReadMethodName() { }

	internal override string get_WriteMethodName() { }

	public override object ReadXmlValue(XmlReaderDelegator reader, XmlObjectSerializerReadContext context) { }

	internal override void WriteRootElement(XmlWriterDelegator writer, XmlDictionaryString name, XmlDictionaryString ns) { }

	public override void WriteXmlValue(XmlWriterDelegator writer, object obj, XmlObjectSerializerWriteContext context) { }

}

