namespace Unity.Burst.LowLevel;

[NativeHeader("Runtime/Burst/Burst.h")]
[NativeHeader("Runtime/Burst/BurstDelegateCache.h")]
[StaticAccessor("BurstCompilerService::Get()", 1)]
[VisibleToOtherModules]
internal static class BurstCompilerService
{
	private struct AlignOfHelper`1
	{
		public byte dummy; //Field offset: 0x0
		public T data; //Field offset: 0x0

	}


	[FreeFunction(IsThreadSafe = True)]
	public static int CompileAsyncDelegateMethod(object delegateMethod, string compilerOptions) { }

	private static int CompileAsyncDelegateMethod_Injected(object delegateMethod, ref ManagedSpanWrapper compilerOptions) { }

	[FreeFunction(IsThreadSafe = True)]
	public static void* GetAsyncCompiledAsyncDelegateMethod(int userID) { }

	[NativeMethod(IsThreadSafe = True)]
	public static uint GetCurrentExecutionMode() { }

	[NativeMethod(IsThreadSafe = True)]
	public static string GetDisassembly(MethodInfo m, string compilerOptions) { }

	private static void GetDisassembly_Injected(MethodInfo m, ref ManagedSpanWrapper compilerOptions, out ManagedSpanWrapper ret) { }

	[NativeMethod(IsThreadSafe = True)]
	public static void* GetOrCreateSharedMemory(ref Hash128 key, uint size_of, uint alignment) { }

	public static bool LoadBurstLibrary(string fullPathToLibBurstGenerated) { }

	private static bool LoadBurstLibrary_Injected(ref ManagedSpanWrapper fullPathToLibBurstGenerated) { }

	[FreeFunction("DefaultBurstLogCallback", True)]
	public static void Log(void* userData, BurstLogType logType, byte* message, byte* filename, int lineNumber) { }

	[FreeFunction("DefaultBurstRuntimeLogCallback", True)]
	public static void RuntimeLog(void* userData, BurstLogType logType, byte* message, byte* filename, int lineNumber) { }

	[NativeMethod(IsThreadSafe = True)]
	public static void SetCurrentExecutionMode(uint environment) { }

}

