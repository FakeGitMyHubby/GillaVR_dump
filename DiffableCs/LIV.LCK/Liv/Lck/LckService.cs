namespace Liv.Lck;

[Preserve]
public class LckService : IComparable<NetworkPrefabRef>, T
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<QualityOption> <>9__19_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <ConfigureDefaultSettings>b__19_0(QualityOption option) { }

	}

	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<RecordingSavedEvent, LckResult<RecordingData>> <>9__58_8; //Field offset: 0x8
		public static Func<EchoSavedEvent, LckResult<RecordingData>> <>9__58_10; //Field offset: 0x10
		public static Func<ActiveCameraChangedEvent, LckResult<ILckCamera>> <>9__58_14; //Field offset: 0x18
		public static Action<ILckResult> <>9__58_16; //Field offset: 0x20
		public static Action<Task<LckResult>> <>9__93_0; //Field offset: 0x28

		private static <>c() { }

		public <>c() { }

		internal LckResult<RecordingData> <.ctor>b__58_10(EchoSavedEvent evt) { }

		internal LckResult<ILckCamera> <.ctor>b__58_14(ActiveCameraChangedEvent evt) { }

		internal void <.ctor>b__58_16(ILckResult result) { }

		internal LckResult<RecordingData> <.ctor>b__58_8(RecordingSavedEvent evt) { }

		internal void <SetEchoEnabled>b__93_0(Task<LckResult> t) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass58_0
	{
		public LckResult r; //Field offset: 0x10
		public LckService <>4__this; //Field offset: 0x18

		public <>c__DisplayClass58_0() { }

		internal void <.ctor>b__17() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass58_1
	{
		public LckResult r; //Field offset: 0x10
		public LckService <>4__this; //Field offset: 0x18

		public <>c__DisplayClass58_1() { }

		internal void <.ctor>b__18() { }

	}

	public enum StopReason : int
	{
		UserStopped = null,
		LowStorageSpace = null,
		Error = null,
		ApplicationLifecycle = null,
	}

	private readonly ILckOutputConfigurer _outputConfigurer; //Field offset: 0x10
	private ILckEncodeLooper _encodeLooper; //Field offset: 0x18
	private INativeAudioPlayer _nativeAudioPlayer; //Field offset: 0x20
	private ILckEncoder _encoder; //Field offset: 0x28
	private ILckEcho _echo; //Field offset: 0x30
	private bool _disposed; //Field offset: 0x38
	private ILckRecorder _recorder; //Field offset: 0x40
	private ILckStreamer _streamer; //Field offset: 0x48
	private ILckPhotoCapture _photoCapture; //Field offset: 0x50
	private ILckStorageWatcher _storageWatcher; //Field offset: 0x58
	private ILckVideoMixer _videoMixer; //Field offset: 0x60
	private ILckAudioMixer _audioMixer; //Field offset: 0x68
	private ILckPreviewer _previewer; //Field offset: 0x70
	private ILckEventBus _eventBus; //Field offset: 0x78
	private ILckVideoCapturer _videoCapturer; //Field offset: 0x80
	private readonly ILckTelemetryClient _telemetryClient; //Field offset: 0x88
	private readonly LckPublicApiEventBridge _eventBridge; //Field offset: 0x90
	private readonly LckEventErrorLogger _eventErrorLogger; //Field offset: 0x98
	[CompilerGenerated]
	private Action<LckResult> OnRecordingStarted; //Field offset: 0xA0
	[CompilerGenerated]
	private Action<LckResult> OnRecordingStopped; //Field offset: 0xA8
	[CompilerGenerated]
	private Action<LckResult> OnRecordingPaused; //Field offset: 0xB0
	[CompilerGenerated]
	private Action<LckResult> OnRecordingResumed; //Field offset: 0xB8
	[CompilerGenerated]
	private Action<LckResult> OnStreamingStarted; //Field offset: 0xC0
	[CompilerGenerated]
	private Action<LckResult> OnStreamingStopped; //Field offset: 0xC8
	[CompilerGenerated]
	private Action<LckResult> OnLowStorageSpace; //Field offset: 0xD0
	[CompilerGenerated]
	private Action<LckResult<RecordingData>> OnRecordingSaved; //Field offset: 0xD8
	[CompilerGenerated]
	private Action<LckResult> OnPhotoSaved; //Field offset: 0xE0
	[CompilerGenerated]
	private Action<LckResult<RecordingData>> OnEchoSaved; //Field offset: 0xE8
	[CompilerGenerated]
	private Action<LckResult> OnEchoEnabled; //Field offset: 0xF0
	[CompilerGenerated]
	private Action<LckResult, EchoDisableReason> OnEchoDisabled; //Field offset: 0xF8
	[CompilerGenerated]
	private Action<LckResult<ILckCamera>> OnActiveCameraSet; //Field offset: 0x100

	public event Action<LckResult<ILckCamera>> OnActiveCameraSet
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public event Action<LckResult, EchoDisableReason> OnEchoDisabled
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public event Action<LckResult> OnEchoEnabled
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public event Action<LckResult<RecordingData>> OnEchoSaved
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public event Action<LckResult> OnLowStorageSpace
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public event Action<LckResult> OnPhotoSaved
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public event Action<LckResult> OnRecordingPaused
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public event Action<LckResult> OnRecordingResumed
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public event Action<LckResult<RecordingData>> OnRecordingSaved
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public event Action<LckResult> OnRecordingStarted
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public event Action<LckResult> OnRecordingStopped
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public event Action<LckResult> OnStreamingStarted
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public event Action<LckResult> OnStreamingStopped
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	[Preserve]
	internal LckService(ILckEncoder encoder, ILckRecorder recorder, ILckStreamer streamer, ILckEcho echo, ILckEncodeLooper encodeLooper, ILckPhotoCapture photoCapture, ILckStorageWatcher storageWatcher, ILckVideoCapturer videoCapturer, ILckVideoMixer videoMixer, ILckAudioMixer audioMixer, ILckOutputConfigurer outputConfigurer, ILckPreviewer previewer, INativeAudioPlayer nativeAudioPlayer, ILckEventBus eventBus, ILckTelemetryClient telemetryClient) { }

	[CompilerGenerated]
	private void <.ctor>b__58_0(LckResult r) { }

	[CompilerGenerated]
	private void <.ctor>b__58_1(LckResult r) { }

	[CompilerGenerated]
	private void <.ctor>b__58_11(LckResult<RecordingData> r) { }

	[CompilerGenerated]
	private void <.ctor>b__58_12(LckResult r) { }

	[CompilerGenerated]
	private void <.ctor>b__58_13(EchoDisabledEvent e) { }

	[CompilerGenerated]
	private void <.ctor>b__58_15(LckResult<ILckCamera> r) { }

	[CompilerGenerated]
	private void <.ctor>b__58_2(LckResult r) { }

	[CompilerGenerated]
	private void <.ctor>b__58_3(LckResult r) { }

	[CompilerGenerated]
	private void <.ctor>b__58_4(LckResult r) { }

	[CompilerGenerated]
	private void <.ctor>b__58_5(LckResult r) { }

	[CompilerGenerated]
	private void <.ctor>b__58_6(LckResult r) { }

	[CompilerGenerated]
	private void <.ctor>b__58_7(LckResult r) { }

	[CompilerGenerated]
	private void <.ctor>b__58_9(LckResult<RecordingData> r) { }

	[CompilerGenerated]
	public void add_OnActiveCameraSet(Action<LckResult<ILckCamera>> value) { }

	[CompilerGenerated]
	public void add_OnEchoDisabled(Action<LckResult, EchoDisableReason> value) { }

	[CompilerGenerated]
	public void add_OnEchoEnabled(Action<LckResult> value) { }

	[CompilerGenerated]
	public void add_OnEchoSaved(Action<LckResult<RecordingData>> value) { }

	[CompilerGenerated]
	public void add_OnLowStorageSpace(Action<LckResult> value) { }

	[CompilerGenerated]
	public void add_OnPhotoSaved(Action<LckResult> value) { }

	[CompilerGenerated]
	public void add_OnRecordingPaused(Action<LckResult> value) { }

	[CompilerGenerated]
	public void add_OnRecordingResumed(Action<LckResult> value) { }

	[CompilerGenerated]
	public void add_OnRecordingSaved(Action<LckResult<RecordingData>> value) { }

	[CompilerGenerated]
	public void add_OnRecordingStarted(Action<LckResult> value) { }

	[CompilerGenerated]
	public void add_OnRecordingStopped(Action<LckResult> value) { }

	[CompilerGenerated]
	public void add_OnStreamingStarted(Action<LckResult> value) { }

	[CompilerGenerated]
	public void add_OnStreamingStopped(Action<LckResult> value) { }

	public LckResult CapturePhoto() { }

	protected virtual void Dispose(bool disposing) { }

	public void Dispose() { }

	protected override void Finalize() { }

	public LckResult<ILckCamera> GetActiveCamera() { }

	public LckResult<LckCaptureType> GetActiveCaptureType() { }

	public LckResult<LckDescriptor> GetDescriptor() { }

	public LckResult<TimeSpan> GetEchoBufferDuration() { }

	public LckResult<TimeSpan> GetEchoMaxBufferDuration() { }

	public LckResult<float> GetGameOutputLevel() { }

	public LckResult<float> GetMicrophoneOutputLevel() { }

	public LckResult<TimeSpan> GetRecordingDuration() { }

	public static LckResult<LckService> GetService() { }

	public LckResult<TimeSpan> GetStreamDuration() { }

	public LckResult<bool> IsCapturing() { }

	public LckResult<bool> IsEchoEnabled() { }

	public LckResult<bool> IsGameAudioMute() { }

	public LckResult<bool> IsPaused() { }

	public LckResult<bool> IsRecording() { }

	public LckResult<bool> IsStreaming() { }

	public LckResult PauseRecording() { }

	public LckResult PlayDiscreetAudioClip(AudioClip audioClip) { }

	public LckResult PreloadDiscreetAudio(AudioClip audioClip, float volume, bool forceReload = null) { }

	[CompilerGenerated]
	public void remove_OnActiveCameraSet(Action<LckResult<ILckCamera>> value) { }

	[CompilerGenerated]
	public void remove_OnEchoDisabled(Action<LckResult, EchoDisableReason> value) { }

	[CompilerGenerated]
	public void remove_OnEchoEnabled(Action<LckResult> value) { }

	[CompilerGenerated]
	public void remove_OnEchoSaved(Action<LckResult<RecordingData>> value) { }

	[CompilerGenerated]
	public void remove_OnLowStorageSpace(Action<LckResult> value) { }

	[CompilerGenerated]
	public void remove_OnPhotoSaved(Action<LckResult> value) { }

	[CompilerGenerated]
	public void remove_OnRecordingPaused(Action<LckResult> value) { }

	[CompilerGenerated]
	public void remove_OnRecordingResumed(Action<LckResult> value) { }

	[CompilerGenerated]
	public void remove_OnRecordingSaved(Action<LckResult<RecordingData>> value) { }

	[CompilerGenerated]
	public void remove_OnRecordingStarted(Action<LckResult> value) { }

	[CompilerGenerated]
	public void remove_OnRecordingStopped(Action<LckResult> value) { }

	[CompilerGenerated]
	public void remove_OnStreamingStarted(Action<LckResult> value) { }

	[CompilerGenerated]
	public void remove_OnStreamingStopped(Action<LckResult> value) { }

	public LckResult ResumeRecording() { }

	public LckResult SetActiveCamera(string cameraId, string monitorId = null) { }

	public LckResult SetActiveCaptureType(LckCaptureType captureType) { }

	public LckResult SetCameraOrientation(LckCameraOrientation orientation) { }

	public LckResult SetEchoEnabled(bool enabled) { }

	[AsyncStateMachine(typeof(<SetEchoEnabledAsync>d__94))]
	public Task<LckResult> SetEchoEnabledAsync(bool enabled) { }

	public LckResult SetGameAudioCaptureActive(bool isActive) { }

	public LckResult SetGameAudioGain(float gain) { }

	public LckResult SetMicrophoneCaptureActive(bool isActive) { }

	public LckResult SetMicrophoneGain(float gain) { }

	public LckResult SetPreviewActive(bool isActive) { }

	public LckResult SetTrackAudioBitrate(uint audioBitrate) { }

	public LckResult SetTrackBitrate(uint bitrate) { }

	public LckResult SetTrackDescriptor(CameraTrackDescriptor cameraTrackDescriptor) { }

	public LckResult SetTrackDescriptor(LckCaptureType captureType, CameraTrackDescriptor cameraTrackDescriptor) { }

	public LckResult SetTrackFramerate(uint framerate) { }

	public LckResult SetTrackResolution(CameraResolutionDescriptor cameraResolutionDescriptor) { }

	public LckResult StartRecording() { }

	public LckResult StartStreaming() { }

	public LckResult StopAllDiscreetAudio() { }

	public LckResult StopRecording() { }

	internal LckResult StopRecording(StopReason stopReason = null) { }

	public LckResult StopStreaming(StopReason stopReason) { }

	public LckResult StopStreaming() { }

	public LckResult TriggerEchoSave() { }

	internal static bool VerifyGraphicsApi() { }

	internal static bool VerifyPlatform() { }

}

