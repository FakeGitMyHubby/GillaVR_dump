namespace Liv.Lck.Encoding;

internal class LckEncoder : T, IComparable<Cell>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<LckEncodedPacketHandler, bool> <>9__30_0; //Field offset: 0x8
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"track", "trackIndex"})]
		public static Func<TrackInfo, int, ValueTuple<TrackInfo, int>> <>9__50_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal ValueTuple<TrackInfo, int> <InitCameraRenderData>b__50_0(TrackInfo track, int trackIndex) { }

		internal bool <IsPaused>b__30_0(LckEncodedPacketHandler encodedPacketHandler) { }

	}

	[CompilerGenerated]
	private struct <ReleaseEncoderAsync>d__32 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<LckResult> <>t__builder; //Field offset: 0x8
		public LckEncoder <>4__this; //Field offset: 0x20
		public EncoderConsumer consumer; //Field offset: 0x28
		public IEnumerable<LckEncodedPacketHandler> handlers; //Field offset: 0x30
		private TaskAwaiter<LckResult> <>u__1; //Field offset: 0x38

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private sealed class <Update>d__11 : T, IComparable<Version>, T
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public MainThreadCaptureErrorDispatcher <>4__this; //Field offset: 0x20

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
		public <Update>d__11(int <>1__state) { }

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

	private struct CaptureData
	{
		public NativeRenderBuffer nativeRenderBuffer; //Field offset: 0x0
		public uint trackIndex; //Field offset: 0x8

	}

	private static readonly ProfilerMarker _allocateFrameSubmissionMarker; //Field offset: 0x0
	private static readonly ProfilerMarker _commandBufferMarker; //Field offset: 0x8
	private static readonly ProfilerMarker _releaseNativeRenderBufferMarker; //Field offset: 0x10
	[CompilerGenerated]
	private static ILckCaptureErrorDispatcher <CaptureErrorDispatcher>k__BackingField; //Field offset: 0x18
	private readonly ILckOutputConfigurer _outputConfigurer; //Field offset: 0x10
	private readonly ILckVideoTextureProvider _videoTextureProvider; //Field offset: 0x18
	private readonly ILckEventBus _eventBus; //Field offset: 0x20
	private readonly ILckTelemetryClient _telemetryClient; //Field offset: 0x28
	private readonly ILckCaptureErrorDispatcher _captureErrorDispatcher; //Field offset: 0x30
	private readonly IList<LckEncodedPacketHandler> _registeredPacketHandlers; //Field offset: 0x38
	private readonly HashSet<EncoderConsumer> _activeConsumers; //Field offset: 0x40
	private readonly Dictionary<EncoderConsumer, List<LckEncodedPacketHandler>> _consumerHandlers; //Field offset: 0x48
	private readonly AudioTrack[] _audioTracks; //Field offset: 0x50
	private readonly bool[] _readyVideoTracks; //Field offset: 0x58
	private LogLevel _logLevel; //Field offset: 0x60
	private nint _encoderContext; //Field offset: 0x68
	private Handle<FrameTexture[]> _textureIds; //Field offset: 0x70
	private List<FrameTexture> _texturesList; //Field offset: 0x78
	private Handle<ResourceData> _resourceInitData; //Field offset: 0x80
	private List<CaptureData> _cameraRenderData; //Field offset: 0x88
	private bool _isActive; //Field offset: 0x90
	private nint _resourceContext; //Field offset: 0x98
	private bool _disposed; //Field offset: 0xA0
	private EncoderSessionData _currentEncoderSessionData; //Field offset: 0xA8

	private static ILckCaptureErrorDispatcher CaptureErrorDispatcher
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		 set { } //Length: 96
	}

	private static LckEncoder() { }

	[Preserve]
	public LckEncoder(ILckOutputConfigurer outputConfigurer, ILckVideoTextureProvider videoTextureProvider, ILckEventBus eventBus, ILckTelemetryClient telemetryClient, ILckCaptureErrorDispatcher captureErrorDispatcher) { }

	public LckResult AcquireEncoder(EncoderConsumer consumer, CameraTrackDescriptor descriptor, IEnumerable<LckEncodedPacketHandler> handlers) { }

	private void AddEncodedPacketHandler(LckEncodedPacketHandler handler) { }

	private void AddEncodedPacketHandlers(IEnumerable<LckEncodedPacketHandler> encodedPacketHandlers) { }

	private nint AllocateFrameSubmission(float frameTime, bool[] readyTracks, AudioTrack[] audioTracks) { }

	private bool CreateEncoderInstance() { }

	private static TrackInfo[] CreateTrackInfoInteropData(CameraTrackDescriptor cameraTrackDescriptor, uint audioSampleRate, uint numberOfAudioChannels) { }

	public void Dispose() { }

	public bool EncodeFrame(float videoTimeSeconds, AudioBuffer audioData, bool encodeVideo) { }

	private static void EncodeFrameData(nint framePtr) { }

	private void ExecuteNativeInitResourcesFunction() { }

	private LckResult FinalizeEncoderStop() { }

	[CompilerGenerated]
	private static ILckCaptureErrorDispatcher get_CaptureErrorDispatcher() { }

	public int GetAudioFrameSize() { }

	public EncoderSessionData GetCurrentSessionData() { }

	private void HandleEncodeFrameError(string errorMessage) { }

	private CaptureData InitCameraRenderData(int trackIndex) { }

	private LckResult InitCameraRenderData(TrackInfo[] trackInfo) { }

	private void InitTextureHandles() { }

	public bool IsActive() { }

	public bool IsPaused() { }

	[MonoPInvokeCallback(typeof(CaptureErrorCallback))]
	private static void OnNativeCaptureError(CaptureErrorType errorType, string errorMessage) { }

	private void ProvideDataToEncoder(float videoTime, AudioBuffer audioData, bool encodeVideo) { }

	[AsyncStateMachine(typeof(<ReleaseEncoderAsync>d__32))]
	public Task<LckResult> ReleaseEncoderAsync(EncoderConsumer consumer, IEnumerable<LckEncodedPacketHandler> handlers) { }

	public void ReleaseNativeRenderBuffers() { }

	private void ReleaseResources() { }

	private void RemoveEncodedPacketHandler(LckEncodedPacketHandler handler) { }

	[CompilerGenerated]
	private static void set_CaptureErrorDispatcher(ILckCaptureErrorDispatcher value) { }

	public void SetLogLevel(LogLevel logLevel) { }

	private LckResult StartEncoderInternal(CameraTrackDescriptor cameraTrackDescriptor, IEnumerable<LckEncodedPacketHandler> initialHandlers = null) { }

	[AsyncStateMachine(typeof(<StopEncoderInternal>d__36))]
	private Task<LckResult> StopEncoderInternal() { }

	private LckResult StopNativeEncoder() { }

	private void UnregisterEncodedPacketHandlers() { }

}

