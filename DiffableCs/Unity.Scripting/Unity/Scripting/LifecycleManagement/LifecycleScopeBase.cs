namespace Unity.Scripting.LifecycleManagement;

internal abstract class LifecycleScopeBase
{
	private sealed class <>c__DisplayClass42_0`1
	{
		public LifecycleController <>4__this; //Field offset: 0x0
		public LifecycleScopeWithContext<TScope> scope; //Field offset: 0x0

		public <>c__DisplayClass42_0`1() { }

		internal void <ExitScope>b__0() { }

	}

	private string <Name>k__BackingField; //Field offset: 0x10
	private List<string> <ExplicitRequiredOuterScopes>k__BackingField; //Field offset: 0x18
	private bool <AllowNestedTransitions>k__BackingField; //Field offset: 0x20
	private readonly ImplicitLifecycleScope[] <ImplicitOuterScopes>k__BackingField; //Field offset: 0x28

	public bool AllowNestedTransitions
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	protected List<string> ExplicitRequiredOuterScopes
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public virtual ImplicitLifecycleScope[] ImplicitOuterScopes
	{
		 get { } //Length: 8
	}

	public string Name
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public IEnumerable<string> RequiredOuterScopes
	{
		 get { } //Length: 128
	}

	public LifecycleScopeBase(string name) { }

	protected abstract void Enter(ScopeTransitionHelper scopeTransitionHelper) { }

	protected abstract void Exit(ScopeTransitionHelper scopeTransitionHelper) { }

	public bool get_AllowNestedTransitions() { }

	protected List<string> get_ExplicitRequiredOuterScopes() { }

	public virtual ImplicitLifecycleScope[] get_ImplicitOuterScopes() { }

	public string get_Name() { }

	public IEnumerable<string> get_RequiredOuterScopes() { }

	public bool MustBeNestedInsideScope(string scopeName) { }

	internal void OnEnter(ScopeTransitionHelper scopeTransitionHelper) { }

	internal void OnExit(ScopeTransitionHelper scopeTransitionHelper) { }

	public void set_AllowNestedTransitions(bool value) { }

	private void set_ExplicitRequiredOuterScopes(List<string> value) { }

	private void set_Name(string value) { }

}

