namespace Unity.Burst;

public static class BurstCompiler
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Attribute, bool> <>9__22_0; //Field offset: 0x8
		public static Func<Attribute, bool> <>9__29_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <Compile>b__22_0(Attribute s) { }

		internal bool <TriggerUnsafeStaticMethodRecompilation>b__29_0(Attribute x) { }

	}

	[BurstCompile]
	internal static class BurstCompilerHelper
	{
		[UnmanagedFunctionPointer(2)]
		internal delegate IsBurstEnabled_00000145$PostfixBurstDelegate
		{

			public IsBurstEnabled_00000145$PostfixBurstDelegate(object unnamed_param_0, nint unnamed_param_1) { }

			public virtual IAsyncResult BeginInvoke(AsyncCallback unnamed_param_0, object unnamed_param_1) { }

			public virtual bool EndInvoke(IAsyncResult unnamed_param_0) { }

			public virtual bool Invoke() { }

		}

		[UnmanagedFunctionPointer(2)]
		private delegate IsBurstEnabledDelegate
		{

			public IsBurstEnabledDelegate(object object, nint method) { }

			public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object) { }

			public virtual bool EndInvoke(IAsyncResult result) { }

			public virtual bool Invoke() { }

		}

		private struct MonoScriptData
		{
			public byte[] FilePathsData; //Field offset: 0x0
			public byte[] TypesData; //Field offset: 0x8
			public int TotalTypes; //Field offset: 0x10
			public int TotalFiles; //Field offset: 0x14
			public bool IsEditorOnly; //Field offset: 0x18

		}

		private static readonly IsBurstEnabledDelegate IsBurstEnabledImpl; //Field offset: 0x0
		public static readonly bool IsBurstGenerated; //Field offset: 0x8

		private static BurstCompilerHelper() { }

		[BurstDiscard]
		private static void DiscardedMethod(ref bool value) { }

		[BurstCompile]
		[MonoPInvokeCallback(typeof(IsBurstEnabledDelegate))]
		private static bool IsBurstEnabled() { }

		[BurstCompile]
		[MonoPInvokeCallback(typeof(IsBurstEnabledDelegate))]
		internal static bool IsBurstEnabled$BurstManaged() { }

		private static bool IsCompiledByBurst(Delegate del) { }

	}

	private class CommandBuilder
	{
		private StringBuilder _builder; //Field offset: 0x10
		private bool _hasArgs; //Field offset: 0x18

		public CommandBuilder() { }

		public CommandBuilder And(char sep = null) { }

		public CommandBuilder Begin(string cmd) { }

		public string SendToCompiler() { }

		public CommandBuilder With(string arg) { }

		public CommandBuilder With(nint arg) { }

	}

	private class FakeDelegate
	{
		[CompilerGenerated]
		private readonly MethodInfo <Method>k__BackingField; //Field offset: 0x10

		[Preserve]
		public MethodInfo Method
		{
			[CompilerGenerated]
			 get { } //Length: 8
		}

		public FakeDelegate(MethodInfo method) { }

		[CompilerGenerated]
		public MethodInfo get_Method() { }

	}

	internal static class IsBurstEnabled_00000145$BurstDirectCall
	{
		private static nint Pointer; //Field offset: 0x0

		private static nint GetFunctionPointer() { }

		[BurstDiscard]
		private static void GetFunctionPointerDiscard(ref nint unnamed_param_0) { }

		public static bool Invoke() { }

	}

	[AttributeUsage(1, AllowMultiple = True)]
	internal class StaticTypeReinitAttribute : Attribute
	{
		public readonly Type reinitType; //Field offset: 0x10

		public StaticTypeReinitAttribute(Type toReinit) { }

	}

	[ThreadStatic]
	private static CommandBuilder _cmdBuilder; //Field offset: 0x80000000
	internal static bool _IsEnabled; //Field offset: 0x0
	public static readonly BurstCompilerOptions Options; //Field offset: 0x8
	internal static Action OnCompileILPPMethod2; //Field offset: 0x10
	private static readonly MethodInfo DummyMethodInfo; //Field offset: 0x18

	public static bool IsEnabled
	{
		 get { } //Length: 156
	}

	private static BurstCompiler() { }

	[CompilerGenerated]
	internal static void <GetILPPMethodFunctionPointer2>g__GetManagedFallbackDelegate|17_0(out Delegate managedFallbackDelegate, out GCHandle gcHandle, ref <>c__DisplayClass17_0 unnamed_param_2) { }

	internal static string AotCompilation(string[] assemblyFolders, string[] assemblyRoots, string options) { }

	private static CommandBuilder BeginCompilerCommand(string cmd) { }

	internal static void Cancel() { }

	private static void* Compile(object delegateObj, MethodInfo methodInfo, bool isFunctionPointer, bool isILPostProcessing, bool deterministicCompilation = null) { }

	private static void* Compile(object delegateObj, bool isFunctionPointer, bool deterministicCompilation = null) { }

	internal static T CompileDelegate(T delegateMethod, bool deterministicCompilation = null) { }

	public static FunctionPointer<T> CompileFunctionPointer(T delegateMethod) { }

	[Obsolete("This method will be removed in a future version of Burst")]
	public static nint CompileILPPMethod(RuntimeMethodHandle burstMethodHandle, RuntimeMethodHandle managedMethodHandle, RuntimeTypeHandle delegateTypeHandle) { }

	public static nint CompileILPPMethod2(RuntimeMethodHandle burstMethodHandle) { }

	[Obsolete("This method will be removed in a future version of Burst")]
	public static void* CompileUnsafeStaticMethod(RuntimeMethodHandle handle) { }

	internal static void Disable() { }

	private static void DummyMethod() { }

	internal static void Enable() { }

	public static bool get_IsEnabled() { }

	public static BurstExecutionEnvironment GetExecutionMode() { }

	[Obsolete("This method will be removed in a future version of Burst")]
	public static void* GetILPPMethodFunctionPointer(nint ilppMethod) { }

	public static void* GetILPPMethodFunctionPointer2(nint ilppMethod, RuntimeMethodHandle managedMethodHandle, RuntimeTypeHandle delegateTypeHandle) { }

	internal static void Initialize(string[] assemblyFolders, string[] ignoreAssemblies) { }

	internal static bool IsApiAvailable(string apiName) { }

	internal static bool IsCurrentCompilationDone() { }

	internal static bool IsHostEditorArm() { }

	public static bool IsLoadAdditionalLibrarySupported() { }

	internal static void NotifyAssemblyCompilationFinished(string assemblyName, string[] defines) { }

	internal static void NotifyAssemblyCompilationNotRequired(string assemblyName) { }

	internal static void NotifyCompilationFinished() { }

	internal static void NotifyCompilationStarted(string[] assemblyFolders, string[] ignoreAssemblies) { }

	internal static int RequestSetProtocolVersion(int version) { }

	private static string SendCommandToCompiler(string commandName, string commandArgs = null) { }

	private static string SendRawCommandToCompiler(string command) { }

	public static void SetExecutionMode(BurstExecutionEnvironment mode) { }

	internal static void SetProfilerCallbacks() { }

	internal static void Shutdown() { }

	internal static void TriggerRecompilation() { }

	internal static void TriggerUnsafeStaticMethodRecompilation() { }

	internal static void UnloadAdditionalLibraries() { }

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	private static void VerifyDelegateHasCorrectUnmanagedFunctionPointerAttribute(T delegateMethod) { }

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	private static void VerifyDelegateIsNotMulticast(T delegateMethod) { }

}

