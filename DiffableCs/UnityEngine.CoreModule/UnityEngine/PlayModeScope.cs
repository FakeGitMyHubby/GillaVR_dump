namespace UnityEngine;

internal sealed class PlayModeScope : LifecycleScope
{
	public static readonly string ScopeName; //Field offset: 0x0

	private static PlayModeScope() { }

	public PlayModeScope() { }

	protected override void Enter(ScopeTransitionHelper scopeTransitionHelper) { }

	protected override void Exit(ScopeTransitionHelper scopeTransitionHelper) { }

}

