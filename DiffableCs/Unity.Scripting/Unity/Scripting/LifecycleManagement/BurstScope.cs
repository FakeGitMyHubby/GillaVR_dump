namespace Unity.Scripting.LifecycleManagement;

[Nullable(0)]
[NullableContext(1)]
internal sealed class BurstScope : ImplicitLifecycleScope
{
	[CompilerGenerated]
	private static readonly BurstScope <Instance>k__BackingField; //Field offset: 0x0

	public static BurstScope Instance
	{
		[CompilerGenerated]
		 get { } //Length: 88
	}

	private static BurstScope() { }

	private BurstScope() { }

	protected override void Enter(ScopeTransitionHelper scopeTransitionHelper) { }

	protected override void Exit(ScopeTransitionHelper scopeTransitionHelper) { }

	[CompilerGenerated]
	public static BurstScope get_Instance() { }

}

