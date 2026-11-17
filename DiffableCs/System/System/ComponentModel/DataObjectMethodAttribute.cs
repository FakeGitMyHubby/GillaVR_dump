namespace System.ComponentModel;

[AttributeUsage(64)]
public sealed class DataObjectMethodAttribute : Attribute
{
	[CompilerGenerated]
	private readonly bool <IsDefault>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly DataObjectMethodType <MethodType>k__BackingField; //Field offset: 0x14

	public bool IsDefault
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DataObjectMethodType MethodType
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DataObjectMethodAttribute(DataObjectMethodType methodType) { }

	public DataObjectMethodAttribute(DataObjectMethodType methodType, bool isDefault) { }

	public override bool Equals(object obj) { }

	[CompilerGenerated]
	public bool get_IsDefault() { }

	[CompilerGenerated]
	public DataObjectMethodType get_MethodType() { }

	public override int GetHashCode() { }

	public override bool Match(object obj) { }

}

