namespace Unity.Scripting.LifecycleManagement;

[Nullable(0)]
[NullableContext(1)]
internal sealed class ScopeTransitionHelper
{
	private static readonly string k_ProfilerMarkerPrefix; //Field offset: 0x0
	private static readonly string k_DetailedInvokeMarkerPrefix; //Field offset: 0x8
	private readonly StackOrderedAssemblyList _assemblyList; //Field offset: 0x10
	private readonly LifecycleMethodRegistry _lifecycleMethodRegistry; //Field offset: 0x18
	[CompilerGenerated]
	[Nullable(2)]
	private INativeCallbackProvider <NativeCallbackProvider>k__BackingField; //Field offset: 0x20

	public IReadonlyOrderedAssemblyList AllAssemblies
	{
		 get { } //Length: 8
	}

	private static bool EnableDetailedProfiling
	{
		 get { } //Length: 64
	}

	[Nullable(2)]
	internal INativeCallbackProvider NativeCallbackProvider
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 8
	}

	private static ScopeTransitionHelper() { }

	public ScopeTransitionHelper(LifecycleMethodRegistry lifecycleMethodRegistry) { }

	[NullableContext(2)]
	public void ExecuteMethodsInOrder(IReadonlyOrderedAssemblyList assemblies = null) { }

	private void ExecuteMethodsInOrder(Type attributeType, IReadonlyOrderedAssemblyList assemblies) { }

	[NullableContext(2)]
	public void ExecuteMethodsInReverseOrder(IReadonlyOrderedAssemblyList assemblies = null) { }

	private void ExecuteMethodsInReverseOrder(Type attributeType, IReadonlyOrderedAssemblyList assemblies) { }

	private List<LifecycleMethodData> FindStaticMethodsWithAttribute(Type attributeType, IReadonlyOrderedAssemblyList assemblies) { }

	public IReadonlyOrderedAssemblyList get_AllAssemblies() { }

	private static bool get_EnableDetailedProfiling() { }

	[CompilerGenerated]
	[NullableContext(2)]
	internal INativeCallbackProvider get_NativeCallbackProvider() { }

	internal void PopStack() { }

	internal void PushStack(OrderedAssemblyList assemblies) { }

	[CompilerGenerated]
	[NullableContext(2)]
	internal void set_NativeCallbackProvider(INativeCallbackProvider value) { }

}

