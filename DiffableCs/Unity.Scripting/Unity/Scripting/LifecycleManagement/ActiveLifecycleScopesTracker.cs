namespace Unity.Scripting.LifecycleManagement;

internal class ActiveLifecycleScopesTracker
{
	private sealed class <>c
	{
		public static readonly <>c<TInitDelegate, TCleanupDelegate> <>9; //Field offset: 0x0
		public static Func<SubsystemEntry<TInitDelegate, TCleanupDelegate>, bool> <>9__10_0; //Field offset: 0x0
		public static Func<SubsystemEntry<TInitDelegate, TCleanupDelegate>, TInitDelegate> <>9__10_1; //Field offset: 0x0
		public static Func<SubsystemEntry<TInitDelegate, TCleanupDelegate>, bool> <>9__10_2; //Field offset: 0x0
		public static Func<SubsystemEntry<TInitDelegate, TCleanupDelegate>, TCleanupDelegate> <>9__10_3; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal bool <SortAndFreeze>b__10_0(SubsystemEntry<TInitDelegate, TCleanupDelegate> s) { }

		internal TInitDelegate <SortAndFreeze>b__10_1(SubsystemEntry<TInitDelegate, TCleanupDelegate> s) { }

		internal bool <SortAndFreeze>b__10_2(SubsystemEntry<TInitDelegate, TCleanupDelegate> s) { }

		internal TCleanupDelegate <SortAndFreeze>b__10_3(SubsystemEntry<TInitDelegate, TCleanupDelegate> s) { }

	}

	private class ScopeTransitionRequest : ScopeTransitionRequestBase
	{

		public ScopeTransitionRequest(LifecycleScope scope, ScopeTransitionType scopeTransitionType, bool alsoExitNestedScopes) { }

		public override void Transition(ActiveLifecycleScopesTracker tracker) { }

	}

	private abstract class ScopeTransitionRequestBase
	{
		private LifecycleScopeBase <Scope>k__BackingField; //Field offset: 0x10
		private ScopeTransitionType <TransitionType>k__BackingField; //Field offset: 0x18
		private bool <AlsoExitNestedScopes>k__BackingField; //Field offset: 0x1C

		public bool AlsoExitNestedScopes
		{
			 get { } //Length: 8
			private set { } //Length: 8
		}

		public LifecycleScopeBase Scope
		{
			 get { } //Length: 8
			private set { } //Length: 8
		}

		public ScopeTransitionType TransitionType
		{
			 get { } //Length: 8
			private set { } //Length: 8
		}

		public ScopeTransitionRequestBase(LifecycleScopeBase scope, ScopeTransitionType scopeTransitionType, bool alsoExitNestedScopes) { }

		public bool get_AlsoExitNestedScopes() { }

		public LifecycleScopeBase get_Scope() { }

		public ScopeTransitionType get_TransitionType() { }

		private void set_AlsoExitNestedScopes(bool value) { }

		private void set_Scope(LifecycleScopeBase value) { }

		private void set_TransitionType(ScopeTransitionType value) { }

		public abstract void Transition(ActiveLifecycleScopesTracker tracker) { }

	}

	private class ScopeTransitionRequestWithContext`1 : ScopeTransitionRequestBase
	{

		public T Context
		{
			 get { } //Length: 204
		}

		public ScopeTransitionRequestWithContext`1(LifecycleScopeWithContext<T> scope, ScopeTransitionType scopeTransitionType, bool alsoExitNestedScopes) { }

		public T get_Context() { }

		public override void Transition(ActiveLifecycleScopesTracker tracker) { }

	}

	private enum ScopeTransitionType : int
	{
		EnterScope = null,
		ExitScope = null,
	}

	private readonly Dictionary<LifecycleScopeKey, ActiveLifecycleScopeBase> _activeScopes; //Field offset: 0x10
	private readonly ScopeTransitionHelper _scopeTransitionHelper; //Field offset: 0x18
	private readonly Queue<ScopeTransitionRequestBase> _transitionRequestQueue; //Field offset: 0x20
	private readonly Dictionary<ValueTuple<Type, ScopeTransitionType>, List<ClassAutoCleanup>> _autoCleanups; //Field offset: 0x28
	private readonly object _autoCleanupsLock; //Field offset: 0x30

	internal IReadOnlyDictionary<LifecycleScopeKey, ActiveLifecycleScopeBase> ActiveScopes
	{
		 get { } //Length: 8
	}

	public ActiveLifecycleScopesTracker(ScopeTransitionHelper scopeTransitionHelper) { }

	internal void ClearUnloadingAutoStaticsCleanupCallbacks(IReadonlyOrderedAssemblyList unloadingAssemblies) { }

	private void CollectNestedScopesToExit(string scopeName, List<ActiveLifecycleScopeBase> nestedActiveScopesInOrder) { }

	private void CreateScopeTransitionRequest(LifecycleScopeWithContext<T> lifecycleScope, ScopeTransitionType scopeTransitionType, bool alsoExitNestedScopes) { }

	private void CreateScopeTransitionRequest(LifecycleScope lifecycleScope, ScopeTransitionType scopeTransitionType, bool alsoExitNestedScopes) { }

	private void ExecuteTransitions(bool executeAndPop) { }

	internal IReadOnlyDictionary<LifecycleScopeKey, ActiveLifecycleScopeBase> get_ActiveScopes() { }

	internal bool HasAnyPresentScopes() { }

	public bool IsInsideScope(string scopeName) { }

	public bool IsInsideScope() { }

	public bool IsInsideScope(LifecycleScope scope) { }

	internal bool IsInsideScopeWithActivationContext(TScope scopeContext) { }

	public bool IsInsideScopeWithActivationContext(LifecycleScopeWithContext<TScope> scopeWithContext) { }

	internal bool IsOrWillBeInsideScope(LifecycleScope scope) { }

	public bool IsOrWillBeInsideScopeWithActivationContext(TContext activationContext) { }

	private static bool IsTypeInUnloadingAssembly(Type type, IReadonlyOrderedAssemblyList unloadingAssemblies) { }

	private bool PrepareTryEnterScope(TScope lifecycleScope) { }

	private bool PrepareTryEnterScopeWithContext(LifecycleScopeWithContext<TContext> lifecycleScope) { }

	private bool PrepareTryExitScope(LifecycleScope lifecycleScope, bool alsoExitNestedScopes) { }

	private bool PrepareTryExitScope(LifecycleScopeWithContext<TContext> lifecycleScope, TContext activationContext, bool alsoExitNestedScopes) { }

	private void RaiseAutoCleanups(Type lifecycleScopeType, ScopeTransitionType scopeTransitionType) { }

	internal void RegisterAutoCleanup(ClassAutoCleanup classAutoCleanup, Type scopeType, ScopeTransitionType cleanOn) { }

	public void RequestEnterScope(LifecycleScopeWithContext<TCleanupDelegate> lifecycleScope) { }

	public void RequestEnterScope(LifecycleScope lifecycleScope) { }

	public void RequestExitScope(LifecycleScopeWithContext<T> lifecycleScope, bool alsoExitNestedScopes = null) { }

	public void RequestExitScope(LifecycleScope lifecycleScope, bool alsoExitNestedScopes = null) { }

	private void TryEnterScope(LifecycleScope lifecycleScope) { }

	private void TryEnterScope(LifecycleScopeWithContext<TScope> lifecycleScope) { }

	private void TryExitScope(LifecycleScope lifecycleScope, bool alsoExitNestedScopes) { }

	private void TryExitScope(LifecycleScopeWithContext<TContext> lifecycleScope, TContext activationContext, bool alsoExitNestedScopes) { }

	public bool TryGetActiveScope(out TScope scope) { }

	public bool TryGetActiveScope(TScope context, out TContext scope) { }

}

