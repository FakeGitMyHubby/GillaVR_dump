namespace UnityEngine.UIElements.StyleSheets;

[NativeClass("UnmanagedStylePropertyValue")]
[NativeHeader("Modules/UIElements/Core/Native/Style/StylePropertyValue.h")]
internal struct UnmanagedStylePropertyValue
{
	public EntityId sheet; //Field offset: 0x0
	public StyleValueHandle handle; //Field offset: 0x8

	public static StylePropertyValue op_Implicit(UnmanagedStylePropertyValue value) { }

	public static UnmanagedStylePropertyValue op_Implicit(StylePropertyValue value) { }

}

