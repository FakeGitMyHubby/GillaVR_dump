namespace Liv.Lck.Echo;

internal class LckEcho : T, IComparer<T>, T
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass31_0
	{
		public uint status; //Field offset: 0x10
		public string outputPath; //Field offset: 0x18

		public <>c__DisplayClass31_0() { }

		internal void <OnNativeEchoCompleted>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass32_0
	{
		public LckEcho <>4__this; //Field offset: 0x10
		public Task task; //Field offset: 0x18

		public <>c__DisplayClass32_0() { }

		internal void <CopyEchoToGalleryWhenReady>b__0(bool success, string path) { }

		internal bool <CopyEchoToGalleryWhenReady>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass32_1
	{
		public bool success; //Field offset: 0x10
		public string path; //Field offset: 0x18
		public <>c__DisplayClass32_0 CS$<>8__locals1; //Field offset: 0x20

		public <>c__DisplayClass32_1() { }

		internal void <CopyEchoToGalleryWhenReady>b__2() { }

	}

	[CompilerGenerated]
	private sealed class <CopyEchoToGalleryWhenReady>d__32 : IComparable<ScratchBufferPool>, T, IComparer<T>
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public LckEcho <>4__this; //Field offset: 0x20
		public string outputPath; //Field offset: 0x28
		private <>c__DisplayClass32_0 <>8__1; //Field offset: 0x30

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		[DebuggerHidden]
		public <CopyEchoToGalleryWhenReady>d__32(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private struct <DisableAsync>d__27 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<LckResult> <>t__builder; //Field offset: 0x8
		public LckEcho <>4__this; //Field offset: 0x20
		private nint <echoContext>5__2; //Field offset: 0x28
		private TaskAwaiter<LckResult> <>u__1; //Field offset: 0x30

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	internal struct ResourceData
	{
		public nint encoderContext; //Field offset: 0x0

	}

	private static EchoCompletionCallback _completionCallbackDelegate; //Field offset: 0x0
	private static LckEcho _activeInstance; //Field offset: 0x8
	private readonly ILckEncoder _encoder; //Field offset: 0x10
	private readonly ILckOutputConfigurer _outputConfigurer; //Field offset: 0x18
	private readonly ILckEventBus _eventBus; //Field offset: 0x20
	private readonly ILckTelemetryClient _telemetryClient; //Field offset: 0x28
	private readonly ILckStorageWatcher _storageWatcher; //Field offset: 0x30
	private nint _echoContext; //Field offset: 0x38
	private LckEncodedPacketHandler _echoPacketHandler; //Field offset: 0x40
	private bool _isSaving; //Field offset: 0x58
	private bool _disposed; //Field offset: 0x59
	private TimeSpan _lastSaveDuration; //Field offset: 0x60
	private Dictionary<string, object> _echoTelemetryContext; //Field offset: 0x68
	private readonly WaitForSeconds _copyEchoSpinWait; //Field offset: 0x70

	public LckCaptureState CurrentCaptureState
	{
		 get { } //Length: 40
	}

	public bool IsEnabled
	{
		 get { } //Length: 20
	}

	public bool IsSaving
	{
		 get { } //Length: 8
	}

	[Preserve]
	public LckEcho(ILckEncoder encoder, ILckOutputConfigurer outputConfigurer, ILckEventBus eventBus, ILckTelemetryClient telemetryClient, ILckStorageWatcher storageWatcher) { }

	private LckResult<MuxerConfig> BuildMuxerConfig() { }

	[IteratorStateMachine(typeof(<CopyEchoToGalleryWhenReady>d__32))]
	private IEnumerator CopyEchoToGalleryWhenReady(string outputPath) { }

	private static void DestroyEchoBuffer(nint echoContext) { }

	private void DestroyNativeContext() { }

	[AsyncStateMachine(typeof(<DisableAsync>d__27))]
	private Task<LckResult> DisableAsync() { }

	public void Dispose() { }

	private LckResult Enable() { }

	public LckCaptureState get_CurrentCaptureState() { }

	public bool get_IsEnabled() { }

	public bool get_IsSaving() { }

	public TimeSpan GetBufferDuration() { }

	public TimeSpan GetMaxBufferDuration() { }

	public LckResult<bool> IsPaused() { }

	private void OnCaptureError(CaptureErrorEvent captureErrorEvent) { }

	private void OnEncoderStopped(EncoderStoppedEvent encoderStoppedEvent) { }

	private void OnLowStorageSpaceDetected(LowStorageSpaceDetectedEvent lowStorageSpaceDetectedEvent) { }

	[MonoPInvokeCallback(typeof(EchoCompletionCallback))]
	private static void OnNativeEchoCompleted(uint status, string outputPath) { }

	[AsyncStateMachine(typeof(<SetEnabledAsync>d__22))]
	public Task<LckResult> SetEnabledAsync(bool enabled) { }

	public LckResult TriggerSave() { }

}

