namespace Unity.Scripting.LifecycleManagement;

[DebuggerDisplay("Active Scope Name = {Scope.Name}")]
[Nullable(0)]
[NullableContext(1)]
internal abstract class ActiveLifecycleScopeBase
{
	[CompilerGenerated]
	private LifecycleScopeBase <Scope>k__BackingField; //Field offset: 0x10

	public LifecycleScopeBase Scope
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public abstract LifecycleScopeKey ScopeKey
	{
		 get { } //Length: 0
	}

	protected ActiveLifecycleScopeBase(LifecycleScopeBase scope) { }

	[CompilerGenerated]
	public LifecycleScopeBase get_Scope() { }

	public abstract LifecycleScopeKey get_ScopeKey() { }

	public abstract void OnEnter(ScopeTransitionHelper helper) { }

	public abstract void OnExit(ScopeTransitionHelper helper) { }

	[CompilerGenerated]
	private void set_Scope(LifecycleScopeBase value) { }

}

