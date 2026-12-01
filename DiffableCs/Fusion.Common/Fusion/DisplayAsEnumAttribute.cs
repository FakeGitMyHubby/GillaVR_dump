namespace Fusion;

public class DisplayAsEnumAttribute : DrawerPropertyAttribute
{
	private readonly Type <EnumType>k__BackingField; //Field offset: 0x18
	private readonly string <EnumTypeMemberName>k__BackingField; //Field offset: 0x20

	public Type EnumType
	{
		 get { } //Length: 8
	}

	public string EnumTypeMemberName
	{
		 get { } //Length: 8
	}

	public DisplayAsEnumAttribute(Type enumType) { }

	public DisplayAsEnumAttribute(string enumTypeMemberName) { }

	public Type get_EnumType() { }

	public string get_EnumTypeMemberName() { }

}

