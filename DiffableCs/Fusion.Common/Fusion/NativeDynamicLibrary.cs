namespace Fusion;

internal class NativeDynamicLibrary : SafeHandleZeroOrMinusOneIsInvalid
{
	[CompilerGenerated]
	private sealed class <GetOrLoadGlobalInstanceAsync>d__21 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<T> <>t__builder; //Field offset: 0x0
		private FusionGlobalScriptableObjectSourceAttribute[] <>s__1; //Field offset: 0x0
		private int <>s__2; //Field offset: 0x0
		private FusionGlobalScriptableObjectSourceAttribute <sourceAttribute>5__3; //Field offset: 0x0
		private Task<FusionGlobalScriptableObjectLoadResult> <task>5__4; //Field offset: 0x0
		private FusionGlobalScriptableObjectLoadResult <result>5__5; //Field offset: 0x0
		private FusionGlobalScriptableObjectLoadResult <>s__6; //Field offset: 0x0
		private T <instance>5__7; //Field offset: 0x0
		private TaskAwaiter<FusionGlobalScriptableObjectLoadResult> <>u__1; //Field offset: 0x0

		public <GetOrLoadGlobalInstanceAsync>d__21() { }

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private static class WindowsNative
	{
		private const string DllName = null; //Field offset: 0x0

		public static bool FreeLibrary(nint module) { }

		public static nint GetProcAddress(nint module, string procName) { }

		public static nint LoadLibrary(string fileName) { }

	}


	private NativeDynamicLibrary(nint ptr) { }

	public T CreateDelegate(string name) { }

	public Delegate CreateDelegate(string name, Type delegateType) { }

	private void FreeLibrary() { }

	private void FreeUnixLibrary() { }

	private void FreeWindowsLibrary() { }

	public nint GetFunctionPointer(string functionName) { }

	private nint GetUnixFunctionPointer(string functionName) { }

	private nint GetWindowsFunctionPointer(string functionName) { }

	private static nint LoadUnixLibrary(string path) { }

	private static nint LoadWindowsLibrary(string path) { }

	protected sealed override bool ReleaseHandle() { }

	public static bool TryLoadByName(string nameWithoutExtension, out NativeDynamicLibrary library) { }

	public static bool TryLoadByPath(string path, out NativeDynamicLibrary library) { }

	private static bool TryLoadUnix(string path, out NativeDynamicLibrary library) { }

	private static bool TryLoadWindows(string path, out NativeDynamicLibrary library) { }

}

