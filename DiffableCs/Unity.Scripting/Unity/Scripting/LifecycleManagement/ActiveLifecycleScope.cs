namespace Unity.Scripting.LifecycleManagement;

[Nullable(0)]
[NullableContext(1)]
internal class ActiveLifecycleScope : ActiveLifecycleScopeBase
{
	[CompilerGenerated]
	private readonly LifecycleScopeKey <ScopeKey>k__BackingField; //Field offset: 0x18

	public override LifecycleScopeKey ScopeKey
	{
		[CompilerGenerated]
		 get { } //Length: 12
	}

	public ActiveLifecycleScope(LifecycleScope scope) { }

	[CompilerGenerated]
	public override LifecycleScopeKey get_ScopeKey() { }

	public override void OnEnter(ScopeTransitionHelper helper) { }

	public override void OnExit(ScopeTransitionHelper helper) { }

}

