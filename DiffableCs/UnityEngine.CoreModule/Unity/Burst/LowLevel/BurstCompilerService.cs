namespace Unity.Burst.LowLevel;

internal static class BurstCompilerService
{
	private struct AlignOfHelper`1
	{
		public byte dummy; //Field offset: 0x0
		public T data; //Field offset: 0x0

	}


	public static int CompileAsyncDelegateMethod(object delegateMethod, string compilerOptions) { }

	private static int CompileAsyncDelegateMethod_Injected(object delegateMethod, ref ManagedSpanWrapper compilerOptions) { }

	public static void* GetAsyncCompiledAsyncDelegateMethod(int userID) { }

	public static uint GetCurrentExecutionMode() { }

	public static string GetDisassembly(MethodInfo m, string compilerOptions) { }

	private static void GetDisassembly_Injected(MethodInfo m, ref ManagedSpanWrapper compilerOptions, out ManagedSpanWrapper ret) { }

	public static void* GetOrCreateSharedMemory(ref Hash128 key, uint size_of, uint alignment) { }

	public static bool LoadBurstLibrary(string fullPathToLibBurstGenerated) { }

	private static bool LoadBurstLibrary_Injected(ref ManagedSpanWrapper fullPathToLibBurstGenerated) { }

	public static void Log(void* userData, BurstLogType logType, byte* message, byte* filename, int lineNumber) { }

	public static void RuntimeLog(void* userData, BurstLogType logType, byte* message, byte* filename, int lineNumber) { }

	public static void SetCurrentExecutionMode(uint environment) { }

}

