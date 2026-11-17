namespace Unity.Properties;

[IsReadOnly]
internal struct FieldMember : T
{
	internal readonly FieldInfo m_FieldInfo; //Field offset: 0x0
	[CompilerGenerated]
	private readonly string <Name>k__BackingField; //Field offset: 0x8

	public bool IsReadOnly
	{
		 get { } //Length: 24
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

	public FieldMember(FieldInfo fieldInfo) { }

	public bool get_IsReadOnly() { }

	[CompilerGenerated]
	public string get_Name() { }

	public Type get_ValueType() { }

	public IEnumerable<Attribute> GetCustomAttributes() { }

	public object GetValue(object obj) { }

	public void SetValue(object obj, object value) { }

}

