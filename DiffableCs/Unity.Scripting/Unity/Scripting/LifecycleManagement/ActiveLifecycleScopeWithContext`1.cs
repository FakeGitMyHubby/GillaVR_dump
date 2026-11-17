namespace Unity.Scripting.LifecycleManagement;

[Nullable(0)]
[NullableContext(1)]
internal class ActiveLifecycleScopeWithContext`1 : ActiveLifecycleScopeBase
{
	[CompilerGenerated]
	private readonly LifecycleScopeKey <ScopeKey>k__BackingField; //Field offset: 0x0

	public T Context
	{
		 get { } //Length: 204
	}

	public override LifecycleScopeKey ScopeKey
	{
		[CompilerGenerated]
		 get { } //Length: 12
	}

	public ActiveLifecycleScopeWithContext`1(LifecycleScopeWithContext<T> scope) { }

	public T get_Context() { }

	[CompilerGenerated]
	public override LifecycleScopeKey get_ScopeKey() { }

	public override void OnEnter(ScopeTransitionHelper helper) { }

	public override void OnExit(ScopeTransitionHelper helper) { }

}

