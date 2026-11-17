namespace Unity.Properties;

[IsReadOnly]
internal struct PropertyMember : IEqualityComparer<T>
{
	internal readonly PropertyInfo m_PropertyInfo; //Field offset: 0x0
	[CompilerGenerated]
	private readonly string <Name>k__BackingField; //Field offset: 0x8

	public bool IsReadOnly
	{
		 get { } //Length: 48
	}

	public string Name
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Type ValueType
	{
		 get { } //Length: 32
	}

	public PropertyMember(PropertyInfo propertyInfo) { }

	public bool get_IsReadOnly() { }

	[CompilerGenerated]
	public string get_Name() { }

	public Type get_ValueType() { }

	public IEnumerable<Attribute> GetCustomAttributes() { }

	public object GetValue(object obj) { }

	public void SetValue(object obj, object value) { }

}

