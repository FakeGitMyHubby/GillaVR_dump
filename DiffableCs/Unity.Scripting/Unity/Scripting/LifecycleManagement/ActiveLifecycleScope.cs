namespace Unity.Scripting.LifecycleManagement;

internal class ActiveLifecycleScope : ActiveLifecycleScopeBase
{
	private readonly LifecycleScopeKey <ScopeKey>k__BackingField; //Field offset: 0x18

	public override LifecycleScopeKey ScopeKey
	{
		 get { } //Length: 12
	}

	public ActiveLifecycleScope(LifecycleScope scope) { }

	public override LifecycleScopeKey get_ScopeKey() { }

	public override void OnEnter(ScopeTransitionHelper helper) { }

	public override void OnExit(ScopeTransitionHelper helper) { }

}

