namespace System.Runtime.Serialization;

internal class ObjectDataContract : PrimitiveDataContract
{

	internal override bool CanContainReferences
	{
		 get { } //Length: 8
	}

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

	internal ObjectDataContract() { }

	internal override bool get_CanContainReferences() { }

	internal override bool get_IsPrimitive() { }

	internal override string get_ReadMethodName() { }

	internal override string get_WriteMethodName() { }

	public override object ReadXmlValue(XmlReaderDelegator reader, XmlObjectSerializerReadContext context) { }

	public override void WriteXmlValue(XmlWriterDelegator writer, object obj, XmlObjectSerializerWriteContext context) { }

}

