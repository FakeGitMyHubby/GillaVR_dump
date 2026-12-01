namespace System.ComponentModel;

public sealed class LookupBindingPropertiesAttribute : Attribute
{
	public static readonly LookupBindingPropertiesAttribute Default; //Field offset: 0x0
	private readonly string <DataSource>k__BackingField; //Field offset: 0x10
	private readonly string <DisplayMember>k__BackingField; //Field offset: 0x18
	private readonly string <ValueMember>k__BackingField; //Field offset: 0x20
	private readonly string <LookupMember>k__BackingField; //Field offset: 0x28

	public string DataSource
	{
		 get { } //Length: 8
	}

	public string DisplayMember
	{
		 get { } //Length: 8
	}

	public string LookupMember
	{
		 get { } //Length: 8
	}

	public string ValueMember
	{
		 get { } //Length: 8
	}

	private static LookupBindingPropertiesAttribute() { }

	public LookupBindingPropertiesAttribute() { }

	public LookupBindingPropertiesAttribute(string dataSource, string displayMember, string valueMember, string lookupMember) { }

	public override bool Equals(object obj) { }

	public string get_DataSource() { }

	public string get_DisplayMember() { }

	public string get_LookupMember() { }

	public string get_ValueMember() { }

	public override int GetHashCode() { }

}

