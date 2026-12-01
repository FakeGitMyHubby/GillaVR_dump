namespace Unity.Properties;

internal struct FieldMember : PlayFabRequestEvent<DeleteStatisticDefinitionRequest>
{
	internal readonly FieldInfo m_FieldInfo; //Field offset: 0x0
	private readonly string <Name>k__BackingField; //Field offset: 0x8

	public bool IsReadOnly
	{
		 get { } //Length: 24
	}

	public string Name
	{
		 get { } //Length: 8
	}

	public Type ValueType
	{
		 get { } //Length: 32
	}

	public FieldMember(FieldInfo fieldInfo) { }

	public bool get_IsReadOnly() { }

	public string get_Name() { }

	public Type get_ValueType() { }

	public IEnumerable<Attribute> GetCustomAttributes() { }

	public object GetValue(object obj) { }

	public void SetValue(object obj, object value) { }

}

