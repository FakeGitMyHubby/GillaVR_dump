namespace System.Runtime.Serialization;

internal abstract class PrimitiveDataContract : DataContract
{
	private class GenericParameterDataContractCriticalHelper : DataContractCriticalHelper
	{
		private int parameterPosition; //Field offset: 0x48

		internal GenericParameterDataContractCriticalHelper(Type type) { }

	}

	private PrimitiveDataContractCriticalHelper helper; //Field offset: 0x28

	internal override bool CanContainReferences
	{
		 get { } //Length: 8
	}

	internal override bool IsBuiltInDataContract
	{
		 get { } //Length: 8
	}

	internal override bool IsPrimitive
	{
		 get { } //Length: 8
	}

	internal abstract string ReadMethodName
	{
		 get { } //Length: 0
	}

	internal override XmlDictionaryString TopLevelElementNamespace
	{
		 get { } //Length: 88
	}

	internal abstract string WriteMethodName
	{
		 get { } //Length: 0
	}

	internal MethodInfo XmlFormatContentWriterMethod
	{
		 get { } //Length: 652
	}

	internal MethodInfo XmlFormatReaderMethod
	{
		 get { } //Length: 220
	}

	internal MethodInfo XmlFormatWriterMethod
	{
		 get { } //Length: 952
	}

	protected PrimitiveDataContract(Type type, XmlDictionaryString name, XmlDictionaryString ns) { }

	internal override bool Equals(object other, Dictionary<DataContractPairKey, object> checkedContracts) { }

	internal override bool get_CanContainReferences() { }

	internal override bool get_IsBuiltInDataContract() { }

	internal override bool get_IsPrimitive() { }

	internal abstract string get_ReadMethodName() { }

	internal override XmlDictionaryString get_TopLevelElementNamespace() { }

	internal abstract string get_WriteMethodName() { }

	internal MethodInfo get_XmlFormatContentWriterMethod() { }

	internal MethodInfo get_XmlFormatReaderMethod() { }

	internal MethodInfo get_XmlFormatWriterMethod() { }

	internal static PrimitiveDataContract GetPrimitiveDataContract(Type type) { }

	internal static PrimitiveDataContract GetPrimitiveDataContract(string name, string ns) { }

	protected object HandleReadValue(object obj, XmlObjectSerializerReadContext context) { }

	protected bool TryReadNullAtTopLevel(XmlReaderDelegator reader) { }

	public override void WriteXmlValue(XmlWriterDelegator xmlWriter, object obj, XmlObjectSerializerWriteContext context) { }

}

