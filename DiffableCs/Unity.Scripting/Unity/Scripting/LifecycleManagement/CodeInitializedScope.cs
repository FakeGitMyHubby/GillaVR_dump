namespace Unity.Scripting.LifecycleManagement;

[Nullable(0)]
[NullableContext(1)]
internal sealed class CodeInitializedScope : LifecycleScope
{
	public static readonly string ScopeName; //Field offset: 0x0

	private static CodeInitializedScope() { }

	public CodeInitializedScope() { }

	protected override void Enter(ScopeTransitionHelper scopeTransitionHelper) { }

	protected override void Exit(ScopeTransitionHelper scopeTransitionHelper) { }

}

