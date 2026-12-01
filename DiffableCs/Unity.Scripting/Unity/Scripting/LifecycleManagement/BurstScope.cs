namespace Unity.Scripting.LifecycleManagement;

internal sealed class BurstScope : ImplicitLifecycleScope
{
	private static readonly BurstScope <Instance>k__BackingField; //Field offset: 0x0

	public static BurstScope Instance
	{
		 get { } //Length: 88
	}

	private static BurstScope() { }

	private BurstScope() { }

	protected override void Enter(ScopeTransitionHelper scopeTransitionHelper) { }

	protected override void Exit(ScopeTransitionHelper scopeTransitionHelper) { }

	public static BurstScope get_Instance() { }

}

