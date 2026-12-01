namespace System.ComponentModel;

public sealed class ComplexBindingPropertiesAttribute : Attribute
{
	public static readonly ComplexBindingPropertiesAttribute Default; //Field offset: 0x0
	private readonly string <DataSource>k__BackingField; //Field offset: 0x10
	private readonly string <DataMember>k__BackingField; //Field offset: 0x18

	public string DataMember
	{
		 get { } //Length: 8
	}

	public string DataSource
	{
		 get { } //Length: 8
	}

	private static ComplexBindingPropertiesAttribute() { }

	public ComplexBindingPropertiesAttribute() { }

	public ComplexBindingPropertiesAttribute(string dataSource) { }

	public ComplexBindingPropertiesAttribute(string dataSource, string dataMember) { }

	public override bool Equals(object obj) { }

	public string get_DataMember() { }

	public string get_DataSource() { }

	public override int GetHashCode() { }

}

