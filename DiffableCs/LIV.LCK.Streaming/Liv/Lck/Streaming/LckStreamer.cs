namespace Liv.Lck.Streaming;

internal class LckStreamer : T, IEquatable<ManipulatorActivationFilter>, T
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass26_0
	{
		public LckStreamer <>4__this; //Field offset: 0x10
		public int width; //Field offset: 0x18
		public int height; //Field offset: 0x1C

		public <>c__DisplayClass26_0() { }

		internal LckResult <StartNativeStreamerAsync>b__0() { }

	}

	[CompilerGenerated]
	private struct <StartNativeStreamerAsync>d__26 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<LckResult> <>t__builder; //Field offset: 0x8
		public LckStreamer <>4__this; //Field offset: 0x20
		public int width; //Field offset: 0x28
		public int height; //Field offset: 0x2C
		private TaskAwaiter<LckResult> <>u__1; //Field offset: 0x30

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <StartStreamingAsync>d__27 : IEquatable<IntVec4>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public LckStreamer <>4__this; //Field offset: 0x20
		private int <width>5__2; //Field offset: 0x28
		private int <height>5__3; //Field offset: 0x2C
		private TaskAwaiter<LckResult> <>u__1; //Field offset: 0x30

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <StopNativeStreamerAsync>d__28 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<LckResult> <>t__builder; //Field offset: 0x8
		public LckStreamer <>4__this; //Field offset: 0x20
		private TaskAwaiter<LckResult> <>u__1; //Field offset: 0x28

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct MonoScriptData
	{
		public byte[] FilePathsData; //Field offset: 0x0
		public byte[] TypesData; //Field offset: 0x8
		public int TotalTypes; //Field offset: 0x10
		public int TotalFiles; //Field offset: 0x14
		public bool IsEditorOnly; //Field offset: 0x18

	}

	private const EncoderConsumer ConsumerName = null; //Field offset: 0x0
	private readonly ILckNativeStreamingService _nativeStreamingService; //Field offset: 0x10
	private readonly ILckEncoder _encoder; //Field offset: 0x18
	private readonly ILckOutputConfigurer _outputConfigurer; //Field offset: 0x20
	private readonly ILckEventBus _eventBus; //Field offset: 0x28
	private readonly ILckTelemetryClient _telemetryClient; //Field offset: 0x30
	private readonly ILckTelemetryContextProvider _telemetryContextProvider; //Field offset: 0x38
	private float _streamStartTime; //Field offset: 0x40
	private bool _disposed; //Field offset: 0x44
	private CameraTrackDescriptor _currentStreamDescriptor; //Field offset: 0x48
	private LckEncodedPacketHandler _streamingPacketHandler; //Field offset: 0x60
	private Dictionary<string, object> _streamingTelemetryContext; //Field offset: 0x78
	[CompilerGenerated]
	private LckCaptureState <CurrentCaptureState>k__BackingField; //Field offset: 0x80

	public LckCaptureState CurrentCaptureState
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	private float CurrentStreamDurationSeconds
	{
		 get { } //Length: 32
	}

	public bool IsStreaming
	{
		 get { } //Length: 16
	}

	public LckStreamer(ILckNativeStreamingService nativeStreamingService, ILckEncoder encoder, ILckOutputConfigurer outputConfigurer, ILckEventBus eventBus, ILckTelemetryClient telemetryClient, ILckTelemetryContextProvider telemetryContextProvider) { }

	[CompilerGenerated]
	private LckResult <StopNativeStreamerAsync>b__28_0() { }

	public void Dispose() { }

	[CompilerGenerated]
	public LckCaptureState get_CurrentCaptureState() { }

	private float get_CurrentStreamDurationSeconds() { }

	public bool get_IsStreaming() { }

	public LckResult<TimeSpan> GetStreamDuration() { }

	public LckResult<bool> IsPaused() { }

	private void OnCaptureError(CaptureErrorEvent captureErrorEvent) { }

	private void OnEncoderStopped(EncoderStoppedEvent encoderStoppedEvent) { }

	[CompilerGenerated]
	private void set_CurrentCaptureState(LckCaptureState value) { }

	public void SetLogLevel(LogLevel logLevel) { }

	private LckResult SetUpNativeStreamer() { }

	[AsyncStateMachine(typeof(<StartNativeStreamerAsync>d__26))]
	private Task<LckResult> StartNativeStreamerAsync(int width, int height) { }

	public LckResult StartStreaming() { }

	[AsyncStateMachine(typeof(<StartStreamingAsync>d__27))]
	private Task StartStreamingAsync() { }

	[AsyncStateMachine(typeof(<StopNativeStreamerAsync>d__28))]
	private Task<LckResult> StopNativeStreamerAsync() { }

	public LckResult StopStreaming(StopReason stopReason) { }

	[AsyncStateMachine(typeof(<StopStreamingAsync>d__29))]
	private Task StopStreamingAsync(StopReason stopReason) { }

	private void TriggerStreamingStartedEvent(LckResult result) { }

	private void TriggerStreamingStoppedEvent(LckResult result) { }

	private void UpdateStreamingTelemetryContext() { }

}

