namespace Unity.Scripting.LifecycleManagement;

internal sealed class LifecycleController
{
	private sealed class <>c__DisplayClass36_0`1
	{
		public LifecycleController <>4__this; //Field offset: 0x0
		public TContext scope; //Field offset: 0x0

		public <>c__DisplayClass36_0`1() { }

		internal void <EnterScope>b__0() { }

	}

	private sealed class <>c__DisplayClass37_0
	{
		public LifecycleController <>4__this; //Field offset: 0x10
		public LifecycleScope scope; //Field offset: 0x18

		public <>c__DisplayClass37_0() { }

		internal void <EnterScope>b__0() { }

	}

	private sealed class <>c__DisplayClass38_0`1
	{
		public LifecycleController <>4__this; //Field offset: 0x0
		public LifecycleScopeWithContext<TScope> scope; //Field offset: 0x0

		public <>c__DisplayClass38_0`1() { }

		internal void <EnterScope>b__0() { }

	}

	private sealed class <>c__DisplayClass40_0`2
	{
		public LifecycleController <>4__this; //Field offset: 0x0
		public T context; //Field offset: 0x0

		public <>c__DisplayClass40_0`2() { }

		internal void <ExitScope>b__0() { }

	}

	private sealed class <>c__DisplayClass41_0
	{
		public LifecycleController <>4__this; //Field offset: 0x10
		public LifecycleScope scope; //Field offset: 0x18

		public <>c__DisplayClass41_0() { }

		internal void <ExitScope>b__0() { }

	}

	public delegate LifecycleNativeDelegate
	{

		public LifecycleNativeDelegate(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(nint invocationContext, nint context, AsyncCallback callback, object object) { }

		public virtual void EndInvoke(IAsyncResult result) { }

		public virtual void Invoke(nint invocationContext, nint context) { }

	}

	private static LifecycleController _instance; //Field offset: 0x0
	private readonly ScopeTransitionHelper _scopeTransitionHelper; //Field offset: 0x10
	private readonly ActiveLifecycleScopesTracker _lifecycleTracker; //Field offset: 0x18
	private readonly LifecycleMethodRegistry _lifecycleMethodRegistry; //Field offset: 0x20
	private readonly object _lock; //Field offset: 0x28
	private int <MainThreadId>k__BackingField; //Field offset: 0x30

	public static LifecycleController Instance
	{
		 get { } //Length: 132
		internal set { } //Length: 88
	}

	private bool IsOnMainThread
	{
		 get { } //Length: 48
	}

	internal ActiveLifecycleScopesTracker LifecycleScopesTracker
	{
		 get { } //Length: 8
	}

	internal int MainThreadId
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal ScopeTransitionHelper ScopeTransitionHelper
	{
		 get { } //Length: 8
	}

	internal LifecycleController() { }

	private void <ExitScope>b__39_0() { }

	internal void EnterScope(LifecycleScopeWithContext<TContext> scope) { }

	internal void EnterScope(LifecycleScope scope) { }

	internal void EnterScope() { }

	private void ExecuteInitializationMethods(OrderedAssemblyList loadedAssemblies) { }

	private void ExecuteOnMainThread(string transitionType, string scopeName, Action action) { }

	internal void ExitScope(LifecycleScopeWithContext<TScope> scope) { }

	internal void ExitScope(LifecycleScope scope) { }

	internal void ExitScope(TScope context) { }

	internal void ExitScope() { }

	internal void ExpectPresentScope(string scopeName, LifecycleScopePresence expectation = null) { }

	public static LifecycleController get_Instance() { }

	private bool get_IsOnMainThread() { }

	internal ActiveLifecycleScopesTracker get_LifecycleScopesTracker() { }

	internal int get_MainThreadId() { }

	internal ScopeTransitionHelper get_ScopeTransitionHelper() { }

	internal IReadonlyOrderedAssemblyList GetAllAssembliesOrdered() { }

	internal bool HasAnyPresentScopes() { }

	public bool HasInitializationMethod(Assembly assembly) { }

	internal static void InitializeForIl2Cpp(IScriptingCoreDebug depDebug) { }

	public bool IsScopePresent(string scopeName) { }

	public bool IsScopePresent() { }

	public bool IsScopePresent(LifecycleScope scope) { }

	public bool IsScopePresentWithContext(LifecycleScopeWithContext<T> scope) { }

	public bool IsScopePresentWithContext(TContext activationContext) { }

	public void OnAssembliesLoaded(OrderedAssemblyList loadedAssemblies) { }

	public void OnAssemblyLoadedScopeExited(OrderedAssemblyList unloadingAssemblies) { }

	public void OnAssemblyLoadedScopeExiting(OrderedAssemblyList unloadingAssemblies) { }

	internal void RegisterAutoCleanup(ClassAutoCleanup classAutoCleanup, Type scopeType, ScopeTransitionType cleanOn) { }

	internal void RegisterLifecycleMethod(Type lifecycleAttributeType, Assembly assembly, string methodFullName, Action callback) { }

	internal static void set_Instance(LifecycleController value) { }

	internal void set_MainThreadId(int value) { }

	internal INativeCallbackProvider SetDependency_NativeCallbackProvider(INativeCallbackProvider nativeCallbackProvider) { }

	private bool TryGetInitializationMethod(Assembly assembly, out MethodInfo initializationMethod) { }

}

