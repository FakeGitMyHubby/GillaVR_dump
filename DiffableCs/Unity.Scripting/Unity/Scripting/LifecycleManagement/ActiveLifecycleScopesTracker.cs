namespace Unity.Scripting.LifecycleManagement;

[Nullable(0)]
[NullableContext(1)]
internal class ActiveLifecycleScopesTracker
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c<TInitDelegate, TCleanupDelegate> <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<SubsystemEntry<TInitDelegate, TCleanupDelegate>, bool> <>9__10_0; //Field offset: 0x0
		[Nullable(0)]
		public static Func<SubsystemEntry<TInitDelegate, TCleanupDelegate>, TInitDelegate> <>9__10_1; //Field offset: 0x0
		[Nullable(0)]
		public static Func<SubsystemEntry<TInitDelegate, TCleanupDelegate>, bool> <>9__10_2; //Field offset: 0x0
		[Nullable(0)]
		public static Func<SubsystemEntry<TInitDelegate, TCleanupDelegate>, TCleanupDelegate> <>9__10_3; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <SortAndFreeze>b__10_0(SubsystemEntry<TInitDelegate, TCleanupDelegate> s) { }

		[NullableContext(0)]
		internal TInitDelegate <SortAndFreeze>b__10_1(SubsystemEntry<TInitDelegate, TCleanupDelegate> s) { }

		[NullableContext(0)]
		internal bool <SortAndFreeze>b__10_2(SubsystemEntry<TInitDelegate, TCleanupDelegate> s) { }

		[NullableContext(0)]
		internal TCleanupDelegate <SortAndFreeze>b__10_3(SubsystemEntry<TInitDelegate, TCleanupDelegate> s) { }

	}

	[Nullable(0)]
	private class ScopeTransitionRequest : ScopeTransitionRequestBase
	{

		public ScopeTransitionRequest(LifecycleScope scope, ScopeTransitionType scopeTransitionType, bool alsoExitNestedScopes) { }

		public override void Transition(ActiveLifecycleScopesTracker tracker) { }

	}

	[DebuggerDisplay("Scope Transition Request {Scope.Name}")]
	[Nullable(0)]
	private abstract class ScopeTransitionRequestBase
	{
		[CompilerGenerated]
		private LifecycleScopeBase <Scope>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private ScopeTransitionType <TransitionType>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		private bool <AlsoExitNestedScopes>k__BackingField; //Field offset: 0x1C

		public bool AlsoExitNestedScopes
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 8
		}

		public LifecycleScopeBase Scope
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 8
		}

		public ScopeTransitionType TransitionType
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 8
		}

		public ScopeTransitionRequestBase(LifecycleScopeBase scope, ScopeTransitionType scopeTransitionType, bool alsoExitNestedScopes) { }

		[CompilerGenerated]
		public bool get_AlsoExitNestedScopes() { }

		[CompilerGenerated]
		public LifecycleScopeBase get_Scope() { }

		[CompilerGenerated]
		public ScopeTransitionType get_TransitionType() { }

		[CompilerGenerated]
		private void set_AlsoExitNestedScopes(bool value) { }

		[CompilerGenerated]
		private void set_Scope(LifecycleScopeBase value) { }

		[CompilerGenerated]
		private void set_TransitionType(ScopeTransitionType value) { }

		public abstract void Transition(ActiveLifecycleScopesTracker tracker) { }

	}

	[Nullable(0)]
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

	[NullableContext(0)]
	private enum ScopeTransitionType : int
	{
		EnterScope = null,
		ExitScope = null,
	}

	private readonly Dictionary<LifecycleScopeKey, ActiveLifecycleScopeBase> _activeScopes; //Field offset: 0x10
	private readonly ScopeTransitionHelper _scopeTransitionHelper; //Field offset: 0x18
	private readonly Queue<ScopeTransitionRequestBase> _transitionRequestQueue; //Field offset: 0x20
	[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 1, 1, 1})]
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

	[Obsolete("This overload will be deprecated once this becomes Net8, use the strongly typed overloads instead")]
	public bool IsInsideScope(string scopeName) { }

	[NullableContext(0)]
	public bool IsInsideScope() { }

	public bool IsInsideScope(LifecycleScope scope) { }

	internal bool IsInsideScopeWithActivationContext(TContext scopeContext) { }

	public bool IsInsideScopeWithActivationContext(LifecycleScopeWithContext<TContext> scopeWithContext) { }

	internal bool IsOrWillBeInsideScope(LifecycleScope scope) { }

	public bool IsOrWillBeInsideScopeWithActivationContext(TContext activationContext) { }

	private static bool IsTypeInUnloadingAssembly(Type type, IReadonlyOrderedAssemblyList unloadingAssemblies) { }

	private bool PrepareTryEnterScope(TScope lifecycleScope) { }

	private bool PrepareTryEnterScopeWithContext(LifecycleScopeWithContext<TContext> lifecycleScope) { }

	private bool PrepareTryExitScope(LifecycleScope lifecycleScope, bool alsoExitNestedScopes) { }

	private bool PrepareTryExitScope(LifecycleScopeWithContext<T> lifecycleScope, T activationContext, bool alsoExitNestedScopes) { }

	private void RaiseAutoCleanups(Type lifecycleScopeType, ScopeTransitionType scopeTransitionType) { }

	internal void RegisterAutoCleanup(ClassAutoCleanup classAutoCleanup, Type scopeType, ScopeTransitionType cleanOn) { }

	public void RequestEnterScope(LifecycleScopeWithContext<T> lifecycleScope) { }

	public void RequestEnterScope(LifecycleScope lifecycleScope) { }

	public void RequestExitScope(LifecycleScopeWithContext<T> lifecycleScope, bool alsoExitNestedScopes = null) { }

	public void RequestExitScope(LifecycleScope lifecycleScope, bool alsoExitNestedScopes = null) { }

	private void TryEnterScope(LifecycleScope lifecycleScope) { }

	private void TryEnterScope(LifecycleScopeWithContext<TContext> lifecycleScope) { }

	private void TryExitScope(LifecycleScope lifecycleScope, bool alsoExitNestedScopes) { }

	private void TryExitScope(LifecycleScopeWithContext<T> lifecycleScope, T activationContext, bool alsoExitNestedScopes) { }

	public bool TryGetActiveScope(out TScope scope) { }

	public bool TryGetActiveScope(TContext context, out TScope scope) { }

}

