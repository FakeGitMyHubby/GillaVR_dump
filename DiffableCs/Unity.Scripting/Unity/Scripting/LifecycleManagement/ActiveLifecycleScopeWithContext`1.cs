namespace Unity.Scripting.LifecycleManagement;

internal class ActiveLifecycleScopeWithContext`1 : ActiveLifecycleScopeBase
{
	private readonly LifecycleScopeKey <ScopeKey>k__BackingField; //Field offset: 0x0

	public TInitDelegate Context
	{
		 get { } //Length: 204
	}

	public override LifecycleScopeKey ScopeKey
	{
		 get { } //Length: 12
	}

	public ActiveLifecycleScopeWithContext`1(LifecycleScopeWithContext<TInitDelegate> scope) { }

	public TInitDelegate get_Context() { }

	public override LifecycleScopeKey get_ScopeKey() { }

	public override void OnEnter(ScopeTransitionHelper helper) { }

	public override void OnExit(ScopeTransitionHelper helper) { }

}

