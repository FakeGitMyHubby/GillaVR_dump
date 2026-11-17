namespace Fusion;

[AttributeUsage(256)]
public class DisplayAsEnumAttribute : DrawerPropertyAttribute
{
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private readonly Type <EnumType>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private readonly string <EnumTypeMemberName>k__BackingField; //Field offset: 0x20

	public Type EnumType
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public string EnumTypeMemberName
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DisplayAsEnumAttribute(Type enumType) { }

	public DisplayAsEnumAttribute(string enumTypeMemberName) { }

	[CompilerGenerated]
	public Type get_EnumType() { }

	[CompilerGenerated]
	public string get_EnumTypeMemberName() { }

}

