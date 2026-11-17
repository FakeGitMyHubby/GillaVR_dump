namespace UnityEngine.Bindings;

[AttributeUsage(128, AllowMultiple = False)]
[VisibleToOtherModules]
internal class NativePropertyAttribute : NativeMethodAttribute
{
	[CompilerGenerated]
	private TargetType <TargetType>k__BackingField; //Field offset: 0x1C

	public TargetType TargetType
	{
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public NativePropertyAttribute() { }

	public NativePropertyAttribute(string name) { }

	public NativePropertyAttribute(string name, bool isFree, TargetType targetType) { }

	[CompilerGenerated]
	public void set_TargetType(TargetType value) { }

}

