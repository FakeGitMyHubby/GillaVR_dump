namespace System.ComponentModel;

public sealed class DataObjectMethodAttribute : Attribute
{
	private readonly bool <IsDefault>k__BackingField; //Field offset: 0x10
	private readonly DataObjectMethodType <MethodType>k__BackingField; //Field offset: 0x14

	public bool IsDefault
	{
		 get { } //Length: 8
	}

	public DataObjectMethodType MethodType
	{
		 get { } //Length: 8
	}

	public DataObjectMethodAttribute(DataObjectMethodType methodType) { }

	public DataObjectMethodAttribute(DataObjectMethodType methodType, bool isDefault) { }

	public override bool Equals(object obj) { }

	public bool get_IsDefault() { }

	public DataObjectMethodType get_MethodType() { }

	public override int GetHashCode() { }

	public override bool Match(object obj) { }

}

