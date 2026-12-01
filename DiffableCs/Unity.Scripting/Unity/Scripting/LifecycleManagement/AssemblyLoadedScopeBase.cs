namespace Unity.Scripting.LifecycleManagement;

internal abstract class AssemblyLoadedScopeBase
{
	public const string ScopeName = null; //Field offset: 0x0
	private readonly OrderedAssemblyList <OrderedAssemblies>k__BackingField; //Field offset: 0x38

	public OrderedAssemblyList OrderedAssemblies
	{
		 get { } //Length: 8
	}

	protected AssemblyLoadedScopeBase(IReadOnlyList<Assembly> assemblies) { }

	protected override void Enter(ScopeTransitionHelper scopeTransitionHelper) { }

	private void EnterManaged(ScopeTransitionHelper scopeTransitionHelper) { }

	protected override void Exit(ScopeTransitionHelper scopeTransitionHelper) { }

	private void ExitManaged(ScopeTransitionHelper scopeTransitionHelper) { }

	public OrderedAssemblyList get_OrderedAssemblies() { }

}

