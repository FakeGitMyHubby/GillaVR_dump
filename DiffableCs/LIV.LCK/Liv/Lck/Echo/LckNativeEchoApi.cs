namespace Liv.Lck.Echo;

internal static class LckNativeEchoApi
{
	[CompilerGenerated]
	private struct <SetEnabledAsync>d__22 : IComparer<T>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<LckResult> <>t__builder; //Field offset: 0x8
		public LckEcho <>4__this; //Field offset: 0x20
		public bool enabled; //Field offset: 0x28
		private TaskAwaiter<LckResult> <>u__1; //Field offset: 0x30

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const string EncodingLib = null; //Field offset: 0x0

	internal static void ClearEchoBuffer(nint echoBufferContext) { }

	internal static nint CreateEchoDiskBuffer(string storageDir) { }

	internal static nint CreateEchoMemoryBuffer() { }

	internal static void DestroyEchoBuffer(nint echoBufferContext) { }

	internal static ulong GetEchoBufferDataSizeBytes(nint echoBufferContext) { }

	internal static ulong GetEchoBufferDurationUs(nint echoBufferContext) { }

	internal static ulong GetEchoBufferMaxDuration(nint echoBufferContext) { }

	internal static nint GetEchoCallbackFunction() { }

	internal static bool IsEchoBufferEnabled(nint echoBufferContext) { }

	internal static void SetEchoBufferEnabled(nint echoBufferContext, bool enabled) { }

	internal static void SetEchoCompletionCallback(nint echoBufferContext, EchoCompletionCallback callback) { }

	internal static void SetEchoMuxerConfig(nint echoBufferContext, ref MuxerConfig config) { }

	internal static bool TriggerEchoSave(nint echoBufferContext, string outputPath) { }

}

