namespace System.Runtime.Serialization;

internal sealed class SpecialTypeDataContract : DataContract
{
	private class PrimitiveDataContractCriticalHelper : DataContractCriticalHelper
	{
		private MethodInfo xmlFormatWriterMethod; //Field offset: 0x48
		private MethodInfo xmlFormatContentWriterMethod; //Field offset: 0x50
		private MethodInfo xmlFormatReaderMethod; //Field offset: 0x58

		internal MethodInfo XmlFormatContentWriterMethod
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		internal MethodInfo XmlFormatReaderMethod
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		internal MethodInfo XmlFormatWriterMethod
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		internal PrimitiveDataContractCriticalHelper(Type type, XmlDictionaryString name, XmlDictionaryString ns) { }

		internal MethodInfo get_XmlFormatContentWriterMethod() { }

		internal MethodInfo get_XmlFormatReaderMethod() { }

		internal MethodInfo get_XmlFormatWriterMethod() { }

		internal void set_XmlFormatContentWriterMethod(MethodInfo value) { }

		internal void set_XmlFormatReaderMethod(MethodInfo value) { }

		internal void set_XmlFormatWriterMethod(MethodInfo value) { }

	}

	private SpecialTypeDataContractCriticalHelper helper; //Field offset: 0x28

	internal override bool IsBuiltInDataContract
	{
		 get { } //Length: 8
	}

	public SpecialTypeDataContract(Type type, XmlDictionaryString name, XmlDictionaryString ns) { }

	internal override bool get_IsBuiltInDataContract() { }

}

