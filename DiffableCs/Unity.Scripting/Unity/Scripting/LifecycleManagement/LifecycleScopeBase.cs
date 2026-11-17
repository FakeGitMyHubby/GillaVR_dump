namespace Unity.Scripting.LifecycleManagement;

[DebuggerDisplay("Scope Name = {Name}")]
[Nullable(0)]
[NullableContext(1)]
internal abstract class LifecycleScopeBase
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass42_0`1
	{
		[Nullable(0)]
		public LifecycleController <>4__this; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public LifecycleScopeWithContext<TContext> scope; //Field offset: 0x0

		public <>c__DisplayClass42_0`1() { }

		internal void <ExitScope>b__0() { }

	}

	[CompilerGenerated]
	private string <Name>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private List<string> <ExplicitRequiredOuterScopes>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private bool <AllowNestedTransitions>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly ImplicitLifecycleScope[] <ImplicitOuterScopes>k__BackingField; //Field offset: 0x28

	public bool AllowNestedTransitions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	protected List<string> ExplicitRequiredOuterScopes
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public virtual ImplicitLifecycleScope[] ImplicitOuterScopes
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public string Name
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public IEnumerable<string> RequiredOuterScopes
	{
		[IteratorStateMachine(typeof(<get_RequiredOuterScopes>d__9))]
		 get { } //Length: 128
	}

	public LifecycleScopeBase(string name) { }

	protected abstract void Enter(ScopeTransitionHelper scopeTransitionHelper) { }

	protected abstract void Exit(ScopeTransitionHelper scopeTransitionHelper) { }

	[CompilerGenerated]
	public bool get_AllowNestedTransitions() { }

	[CompilerGenerated]
	protected List<string> get_ExplicitRequiredOuterScopes() { }

	[CompilerGenerated]
	public virtual ImplicitLifecycleScope[] get_ImplicitOuterScopes() { }

	[CompilerGenerated]
	public string get_Name() { }

	[IteratorStateMachine(typeof(<get_RequiredOuterScopes>d__9))]
	public IEnumerable<string> get_RequiredOuterScopes() { }

	public bool MustBeNestedInsideScope(string scopeName) { }

	internal void OnEnter(ScopeTransitionHelper scopeTransitionHelper) { }

	internal void OnExit(ScopeTransitionHelper scopeTransitionHelper) { }

	[CompilerGenerated]
	public void set_AllowNestedTransitions(bool value) { }

	[CompilerGenerated]
	private void set_ExplicitRequiredOuterScopes(List<string> value) { }

	[CompilerGenerated]
	private void set_Name(string value) { }

}

