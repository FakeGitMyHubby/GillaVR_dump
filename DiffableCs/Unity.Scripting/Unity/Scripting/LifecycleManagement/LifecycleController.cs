namespace Unity.Scripting.LifecycleManagement;

[Nullable(0)]
[NullableContext(1)]
internal sealed class LifecycleController
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass36_0`1
	{
		[Nullable(0)]
		public LifecycleController <>4__this; //Field offset: 0x0
		[Nullable(0)]
		public TScope scope; //Field offset: 0x0

		public <>c__DisplayClass36_0`1() { }

		internal void <EnterScope>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass37_0
	{
		[Nullable(0)]
		public LifecycleController <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public LifecycleScope scope; //Field offset: 0x18

		public <>c__DisplayClass37_0() { }

		internal void <EnterScope>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass38_0`1
	{
		[Nullable(0)]
		public LifecycleController <>4__this; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public LifecycleScopeWithContext<T> scope; //Field offset: 0x0

		public <>c__DisplayClass38_0`1() { }

		internal void <EnterScope>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass40_0`2
	{
		[Nullable(0)]
		public LifecycleController <>4__this; //Field offset: 0x0
		[Nullable(0)]
		public TContext context; //Field offset: 0x0

		public <>c__DisplayClass40_0`2() { }

		internal void <ExitScope>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass41_0
	{
		[Nullable(0)]
		public LifecycleController <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public LifecycleScope scope; //Field offset: 0x18

		public <>c__DisplayClass41_0() { }

		internal void <ExitScope>b__0() { }

	}

	[NullableContext(0)]
	[UnmanagedFunctionPointer(2)]
	public delegate LifecycleNativeDelegate
	{

		public LifecycleNativeDelegate(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(nint invocationContext, nint context, AsyncCallback callback, object object) { }

		public virtual void EndInvoke(IAsyncResult result) { }

		public virtual void Invoke(nint invocationContext, nint context) { }

	}

	[Nullable(2)]
	private static LifecycleController _instance; //Field offset: 0x0
	private readonly ScopeTransitionHelper _scopeTransitionHelper; //Field offset: 0x10
	private readonly ActiveLifecycleScopesTracker _lifecycleTracker; //Field offset: 0x18
	private readonly LifecycleMethodRegistry _lifecycleMethodRegistry; //Field offset: 0x20
	private readonly object _lock; //Field offset: 0x28
	[CompilerGenerated]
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
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	internal ScopeTransitionHelper ScopeTransitionHelper
	{
		 get { } //Length: 8
	}

	internal LifecycleController() { }

	[CompilerGenerated]
	private void <ExitScope>b__39_0() { }

	internal void EnterScope(LifecycleScopeWithContext<T> scope) { }

	internal void EnterScope(LifecycleScope scope) { }

	[NullableContext(0)]
	internal void EnterScope() { }

	private void ExecuteInitializationMethods(OrderedAssemblyList loadedAssemblies) { }

	private void ExecuteOnMainThread(string transitionType, string scopeName, Action action) { }

	internal void ExitScope(LifecycleScopeWithContext<TContext> scope) { }

	internal void ExitScope(LifecycleScope scope) { }

	internal void ExitScope(TContext context) { }

	[NullableContext(0)]
	internal void ExitScope() { }

	internal void ExpectPresentScope(string scopeName, LifecycleScopePresence expectation = null) { }

	public static LifecycleController get_Instance() { }

	private bool get_IsOnMainThread() { }

	internal ActiveLifecycleScopesTracker get_LifecycleScopesTracker() { }

	[CompilerGenerated]
	internal int get_MainThreadId() { }

	internal ScopeTransitionHelper get_ScopeTransitionHelper() { }

	internal IReadonlyOrderedAssemblyList GetAllAssembliesOrdered() { }

	internal bool HasAnyPresentScopes() { }

	public bool HasInitializationMethod(Assembly assembly) { }

	internal static void InitializeForIl2Cpp(IScriptingCoreDebug depDebug) { }

	[Obsolete("This overload will be deprecated once this becomes Net8, use the strongly typed overloads instead")]
	public bool IsScopePresent(string scopeName) { }

	[NullableContext(0)]
	public bool IsScopePresent() { }

	public bool IsScopePresent(LifecycleScope scope) { }

	public bool IsScopePresentWithContext(LifecycleScopeWithContext<TContext> scope) { }

	public bool IsScopePresentWithContext(TContext activationContext) { }

	public void OnAssembliesLoaded(OrderedAssemblyList loadedAssemblies) { }

	public void OnAssemblyLoadedScopeExited(OrderedAssemblyList unloadingAssemblies) { }

	public void OnAssemblyLoadedScopeExiting(OrderedAssemblyList unloadingAssemblies) { }

	internal void RegisterAutoCleanup(ClassAutoCleanup classAutoCleanup, Type scopeType, ScopeTransitionType cleanOn) { }

	internal void RegisterLifecycleMethod(Type lifecycleAttributeType, Assembly assembly, string methodFullName, Action callback) { }

	internal static void set_Instance(LifecycleController value) { }

	[CompilerGenerated]
	internal void set_MainThreadId(int value) { }

	internal INativeCallbackProvider SetDependency_NativeCallbackProvider(INativeCallbackProvider nativeCallbackProvider) { }

	private bool TryGetInitializationMethod(Assembly assembly, out MethodInfo initializationMethod) { }

}

