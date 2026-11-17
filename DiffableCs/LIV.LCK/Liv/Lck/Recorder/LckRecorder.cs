namespace Liv.Lck.Recorder;

internal class LckRecorder : IDictionary<Type, IDictionary<string, KeyValuePair<Type, SetDelegate>>>, T, IElementReaderWriter<T>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass39_0
	{
		public Task task; //Field offset: 0x10
		public LckRecorder <>4__this; //Field offset: 0x18

		public <>c__DisplayClass39_0() { }

		internal bool <CopyRecordingToGalleryWhenReady>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass39_1
	{
		public bool success; //Field offset: 0x10
		public string path; //Field offset: 0x18
		public LckRecorder <>4__this; //Field offset: 0x20

		public <>c__DisplayClass39_1() { }

		internal void <CopyRecordingToGalleryWhenReady>b__2() { }

	}

	[CompilerGenerated]
	private sealed class <CopyRecordingToGalleryWhenReady>d__39 : T, IDictionary<TKey, TValue>, T
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public LckRecorder <>4__this; //Field offset: 0x20
		private AutoScope <>7__wrap1; //Field offset: 0x28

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
		public <CopyRecordingToGalleryWhenReady>d__39(int <>1__state) { }

		private void <>m__Finally1() { }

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
	private sealed class <OpenStoreAppCoroutine>d__4 : IDictionary<K, V>, T, IDictionary<TKey, TValue>
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18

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
		public <OpenStoreAppCoroutine>d__4(int <>1__state) { }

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
	private struct <StartNativeMuxerAsync>d__32 : IDictionary<string, KeyValuePair<Type, SetDelegate>>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<LckResult> <>t__builder; //Field offset: 0x8
		public LckRecorder <>4__this; //Field offset: 0x20
		private TaskAwaiter<LckResult> <>u__1; //Field offset: 0x28

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <StartRecordingAsync>d__33 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public LckRecorder <>4__this; //Field offset: 0x20
		private object <>7__wrap1; //Field offset: 0x28
		private int <>7__wrap2; //Field offset: 0x30
		private TaskAwaiter<LckResult> <>u__1; //Field offset: 0x38
		private Exception <e>5__4; //Field offset: 0x40

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <StopNativeMuxerAsync>d__36 : IDictionary<string, string>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<LckResult> <>t__builder; //Field offset: 0x8
		public LckRecorder <>4__this; //Field offset: 0x20
		private TaskAwaiter<LckResult> <>u__1; //Field offset: 0x28

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private static readonly ProfilerMarker _copyOutputFileToNativeGalleryMarker; //Field offset: 0x0
	private const EncoderConsumer ConsumerName = null; //Field offset: 0x0
	private readonly ILckNativeRecordingService _nativeRecordingService; //Field offset: 0x10
	private readonly ILckStorageWatcher _storageWatcher; //Field offset: 0x18
	private readonly ILckEncoder _encoder; //Field offset: 0x20
	private readonly ILckOutputConfigurer _outputConfigurer; //Field offset: 0x28
	private readonly ILckEventBus _eventBus; //Field offset: 0x30
	private readonly ILckTelemetryClient _telemetryClient; //Field offset: 0x38
	private readonly ILckTelemetryContextProvider _telemetryContextProvider; //Field offset: 0x40
	private MuxerConfig _muxerConfig; //Field offset: 0x48
	private float _recordingStartTime; //Field offset: 0x78
	private float _accumulatedRecordingDuration; //Field offset: 0x7C
	private float _lastActiveSegmentStartTime; //Field offset: 0x80
	private string _lastRecordingFilePath; //Field offset: 0x88
	private StopReason _stopReason; //Field offset: 0x90
	private CameraTrackDescriptor _currentRecordingDescriptor; //Field offset: 0x94
	private LckEncodedPacketHandler _recordingPacketHandler; //Field offset: 0xA8
	private Dictionary<string, object> _recordingTelemetryContext; //Field offset: 0xC0
	private bool _disposed; //Field offset: 0xC8
	[CompilerGenerated]
	private LckCaptureState <CurrentCaptureState>k__BackingField; //Field offset: 0xCC
	private WaitForSeconds _copyVideoSpinWait; //Field offset: 0xD0

	private float ActualRecordingDurationSeconds
	{
		 get { } //Length: 64
	}

	public LckCaptureState CurrentCaptureState
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	private static LckRecorder() { }

	[Preserve]
	public LckRecorder(ILckNativeRecordingService nativeRecordingService, ILckEncoder encoder, ILckOutputConfigurer outputConfigurer, ILckStorageWatcher storageWatcher, ILckEventBus eventBus, ILckTelemetryClient telemetryClient, ILckTelemetryContextProvider telemetryContextProvider) { }

	[CompilerGenerated]
	private void <CopyRecordingToGalleryWhenReady>b__39_0(bool success, string path) { }

	[CompilerGenerated]
	private LckResult <StartNativeMuxerAsync>b__32_0() { }

	[CompilerGenerated]
	private float <StartRecordingAsync>b__33_0() { }

	[CompilerGenerated]
	private LckResult <StopNativeMuxerAsync>b__36_0() { }

	[IteratorStateMachine(typeof(<CopyRecordingToGalleryWhenReady>d__39))]
	private IEnumerator CopyRecordingToGalleryWhenReady() { }

	private MuxerConfig CreateMuxerConfig() { }

	public void Dispose() { }

	private float get_ActualRecordingDurationSeconds() { }

	[CompilerGenerated]
	public LckCaptureState get_CurrentCaptureState() { }

	public LckResult<TimeSpan> GetRecordingDuration() { }

	public LckResult<bool> IsPaused() { }

	public LckResult<bool> IsRecording() { }

	private void OnCaptureError(CaptureErrorEvent captureErrorEvent) { }

	private void OnEncoderStopped(EncoderStoppedEvent encoderStoppedEvent) { }

	private void OnLowStorageSpaceDetected(LowStorageSpaceDetectedEvent lowStorageSpaceDetectedEvent) { }

	public LckResult PauseRecording() { }

	public LckResult ResumeRecording() { }

	private void SendRecordingStoppedTelemetry() { }

	[CompilerGenerated]
	private void set_CurrentCaptureState(LckCaptureState value) { }

	public void SetLogLevel(LogLevel logLevel) { }

	[AsyncStateMachine(typeof(<StartNativeMuxerAsync>d__32))]
	private Task<LckResult> StartNativeMuxerAsync() { }

	public LckResult StartRecording() { }

	[AsyncStateMachine(typeof(<StartRecordingAsync>d__33))]
	private Task StartRecordingAsync() { }

	private void StartRecordingProcess() { }

	[AsyncStateMachine(typeof(<StopNativeMuxerAsync>d__36))]
	private Task<LckResult> StopNativeMuxerAsync() { }

	public LckResult StopRecording(StopReason stopReason) { }

	[AsyncStateMachine(typeof(<StopRecordingAsync>d__37))]
	private Task StopRecordingAsync() { }

	private void StopRecordingProcess() { }

	private void TriggerRecordingPausedEvent(LckResult result) { }

	private void TriggerRecordingResumedEvent(LckResult result) { }

	private void TriggerRecordingSavedEvent(LckResult<RecordingData> result) { }

	private void TriggerRecordingStartedEvent(LckResult result) { }

	private void TriggerRecordingStoppedEvent(LckResult result) { }

	private void UpdateRecordingTelemetryContext() { }

}

