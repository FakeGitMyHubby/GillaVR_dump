namespace System.Runtime.Serialization;

internal sealed class GenericParameterDataContract : DataContract
{
	private enum ExtensionDataNodeType : int
	{
		None = null,
		Element = null,
		EndElement = null,
		Text = null,
		Xml = null,
		ReferencedElement = null,
		NullElement = null,
	}

	private GenericParameterDataContractCriticalHelper helper; //Field offset: 0x28

	internal override bool IsBuiltInDataContract
	{
		 get { } //Length: 8
	}

	internal GenericParameterDataContract(Type type) { }

	internal override bool get_IsBuiltInDataContract() { }

}

