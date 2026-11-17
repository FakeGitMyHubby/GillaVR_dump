namespace Unity.Scripting.LifecycleManagement;

[Nullable(0)]
[NullableContext(1)]
internal class DependencyOrderedNativeCallbackProvider : T
{
	private readonly Dictionary<string, SortedSubsystemGroup<DelegateWithContext<LifecycleNativeDelegate>, DelegateWithContext<LifecycleNativeDelegate>>> _nativeLifecycleEventHandlers; //Field offset: 0x10

	public DependencyOrderedNativeCallbackProvider() { }

	public IReadOnlyList<DelegateWithContext<LifecycleNativeDelegate>> GetCleanupLifecycleNativeEventHandlers(string lifecycleScopeName) { }

	public IReadOnlyList<DelegateWithContext<LifecycleNativeDelegate>> GetInitLifecycleNativeEventHandlers(string lifecycleScopeName) { }

	public void RegisterNativeLifecycleEventHandlers(string identifierName, string lifecycleScopeName, nint invocationContext, DelegateWithContext<LifecycleNativeDelegate> initScopeHandler, DelegateWithContext<LifecycleNativeDelegate> cleanupScopeHandler, string[] dependencyIdentifierNames) { }

}

