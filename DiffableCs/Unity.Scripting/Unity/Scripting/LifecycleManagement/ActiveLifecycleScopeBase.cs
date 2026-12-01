namespace Unity.Scripting.LifecycleManagement;

internal abstract class ActiveLifecycleScopeBase
{
	private LifecycleScopeBase <Scope>k__BackingField; //Field offset: 0x10

	public LifecycleScopeBase Scope
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public abstract LifecycleScopeKey ScopeKey
	{
		 get { } //Length: 0
	}

	protected ActiveLifecycleScopeBase(LifecycleScopeBase scope) { }

	public LifecycleScopeBase get_Scope() { }

	public abstract LifecycleScopeKey get_ScopeKey() { }

	public abstract void OnEnter(ScopeTransitionHelper helper) { }

	public abstract void OnExit(ScopeTransitionHelper helper) { }

	private void set_Scope(LifecycleScopeBase value) { }

}

