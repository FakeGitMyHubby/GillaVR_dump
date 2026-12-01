namespace Unity.Scripting.LifecycleManagement;

internal sealed class UDMScope : ImplicitLifecycleScope
{
	private static readonly UDMScope <Instance>k__BackingField; //Field offset: 0x0

	public static UDMScope Instance
	{
		 get { } //Length: 88
	}

	private static UDMScope() { }

	private UDMScope() { }

	protected override void Enter(ScopeTransitionHelper scopeTransitionHelper) { }

	protected override void Exit(ScopeTransitionHelper scopeTransitionHelper) { }

	public static UDMScope get_Instance() { }

}

