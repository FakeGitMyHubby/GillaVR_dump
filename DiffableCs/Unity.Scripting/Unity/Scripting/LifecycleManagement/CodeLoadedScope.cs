namespace Unity.Scripting.LifecycleManagement;

[Nullable(0)]
[NullableContext(1)]
internal sealed class CodeLoadedScope : LifecycleScope
{
	public static readonly string ScopeName; //Field offset: 0x0
	private static int _codeLoadedGeneration; //Field offset: 0x8
	private static AsyncLocal<int> _executionContextGeneration; //Field offset: 0x10
	[Nullable(2)]
	private static CancellationTokenSource _cancellationTokenSource; //Field offset: 0x18
	[CompilerGenerated]
	private readonly ImplicitLifecycleScope[] <ImplicitOuterScopes>k__BackingField; //Field offset: 0x30

	public static CancellationToken CancellationToken
	{
		 get { } //Length: 184
	}

	public static int CurrentCodeLoadedGeneration
	{
		 get { } //Length: 88
	}

	public static int ExecutionContextGeneration
	{
		 get { } //Length: 120
	}

	public override ImplicitLifecycleScope[] ImplicitOuterScopes
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	private static CodeLoadedScope() { }

	public CodeLoadedScope() { }

	public static void CancelIfNotInCorrectGeneration() { }

	protected override void Enter(ScopeTransitionHelper scopeTransitionHelper) { }

	protected override void Exit(ScopeTransitionHelper scopeTransitionHelper) { }

	public static CancellationToken get_CancellationToken() { }

	public static int get_CurrentCodeLoadedGeneration() { }

	public static int get_ExecutionContextGeneration() { }

	[CompilerGenerated]
	public override ImplicitLifecycleScope[] get_ImplicitOuterScopes() { }

	internal static int IncrementCodeLoadedGeneration() { }

	private static void RecycleCancellationTokenSource() { }

}

