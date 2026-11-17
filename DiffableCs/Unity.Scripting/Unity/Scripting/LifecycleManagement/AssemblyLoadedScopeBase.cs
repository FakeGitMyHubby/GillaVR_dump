namespace Unity.Scripting.LifecycleManagement;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
internal abstract class AssemblyLoadedScopeBase
{
	public const string ScopeName = null; //Field offset: 0x0
	[CompilerGenerated]
	private readonly OrderedAssemblyList <OrderedAssemblies>k__BackingField; //Field offset: 0x38

	public OrderedAssemblyList OrderedAssemblies
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	protected AssemblyLoadedScopeBase(IReadOnlyList<Assembly> assemblies) { }

	protected override void Enter(ScopeTransitionHelper scopeTransitionHelper) { }

	private void EnterManaged(ScopeTransitionHelper scopeTransitionHelper) { }

	protected override void Exit(ScopeTransitionHelper scopeTransitionHelper) { }

	private void ExitManaged(ScopeTransitionHelper scopeTransitionHelper) { }

	[CompilerGenerated]
	public OrderedAssemblyList get_OrderedAssemblies() { }

}

