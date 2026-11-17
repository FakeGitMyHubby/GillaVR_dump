namespace Unity.Scripting.LifecycleManagement;

[Nullable(0)]
[NullableContext(1)]
internal abstract class LifecycleScopeWithContext`1 : LifecycleScopeBase
{
	[CompilerGenerated]
	private readonly T <Context>k__BackingField; //Field offset: 0x0

	internal T Context
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	protected LifecycleScopeWithContext`1(string name, T context) { }

	[CompilerGenerated]
	internal T get_Context() { }

}

