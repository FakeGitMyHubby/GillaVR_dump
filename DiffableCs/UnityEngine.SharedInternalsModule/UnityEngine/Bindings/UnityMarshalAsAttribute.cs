namespace UnityEngine.Bindings;

[AttributeUsage(10508, AllowMultiple = False, Inherited = False)]
[VisibleToOtherModules]
internal class UnityMarshalAsAttribute : Attribute
{
	[CompilerGenerated]
	private readonly NativeType <NativeType>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Type <CustomMarshaller>k__BackingField; //Field offset: 0x18

	public Type CustomMarshaller
	{
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public UnityMarshalAsAttribute(NativeType nativeType) { }

	[CompilerGenerated]
	public void set_CustomMarshaller(Type value) { }

}

