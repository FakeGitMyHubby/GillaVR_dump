namespace Unity.Scripting.LifecycleManagement;

internal interface INativeCallbackProvider
{
	private sealed class <>c__DisplayClass40_0
	{
		public IReadonlyOrderedAssemblyList unloadingAssemblies; //Field offset: 0x10
		public Predicate<ClassAutoCleanup> <>9__0; //Field offset: 0x18

		public <>c__DisplayClass40_0() { }

		internal bool <ClearUnloadingAutoStaticsCleanupCallbacks>b__0(ClassAutoCleanup cleanup) { }

	}


	public IReadOnlyList<DelegateWithContext<LifecycleNativeDelegate>> GetCleanupLifecycleNativeEventHandlers(string lifecycleScopeName) { }

	public IReadOnlyList<DelegateWithContext<LifecycleNativeDelegate>> GetInitLifecycleNativeEventHandlers(string lifecycleScopeName) { }

}

