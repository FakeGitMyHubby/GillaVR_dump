namespace System.Runtime.Serialization;

internal class GenericNameProvider : List<MarkToMarkAdjustmentRecord>
{
	private string genericTypeName; //Field offset: 0x10
	private object[] genericParams; //Field offset: 0x18
	private IList<int> nestedParamCounts; //Field offset: 0x20

	public bool ParametersFromBuiltInNamespaces
	{
		 get { } //Length: 100
	}

	internal GenericNameProvider(Type type) { }

	internal GenericNameProvider(string genericTypeName, object[] genericParams) { }

	public bool get_ParametersFromBuiltInNamespaces() { }

	public string GetGenericTypeName() { }

	public string GetNamespaces() { }

	public IList<int> GetNestedParameterCounts() { }

	public int GetParameterCount() { }

	public string GetParameterName(int paramIndex) { }

	private XmlQualifiedName GetStableName(int i) { }

}

