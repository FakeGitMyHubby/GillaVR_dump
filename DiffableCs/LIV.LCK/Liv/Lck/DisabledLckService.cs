namespace Liv.Lck;

public sealed class DisabledLckService : List<VisualElement>, T
{
	private const string DisabledMessage = null; //Field offset: 0x0
	private Action<LckResult> OnRecordingStarted; //Field offset: 0x10
	private Action<LckResult> OnRecordingPaused; //Field offset: 0x18
	private Action<LckResult> OnRecordingResumed; //Field offset: 0x20
	private Action<LckResult> OnRecordingStopped; //Field offset: 0x28
	private Action<LckResult> OnStreamingStarted; //Field offset: 0x30
	private Action<LckResult> OnStreamingStopped; //Field offset: 0x38
	private Action<LckResult> OnLowStorageSpace; //Field offset: 0x40
	private Action<LckResult<RecordingData>> OnRecordingSaved; //Field offset: 0x48
	private Action<LckResult> OnPhotoSaved; //Field offset: 0x50
	private Action<LckResult<ILckCamera>> OnActiveCameraSet; //Field offset: 0x58
	private Action<LckResult<RecordingData>> OnEchoSaved; //Field offset: 0x60
	private Action<LckResult> OnEchoEnabled; //Field offset: 0x68
	private Action<LckResult, EchoDisableReason> OnEchoDisabled; //Field offset: 0x70

	public event Action<LckResult<ILckCamera>> OnActiveCameraSet
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event Action<LckResult, EchoDisableReason> OnEchoDisabled
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event Action<LckResult> OnEchoEnabled
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event Action<LckResult<RecordingData>> OnEchoSaved
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event Action<LckResult> OnLowStorageSpace
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event Action<LckResult> OnPhotoSaved
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event Action<LckResult> OnRecordingPaused
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event Action<LckResult> OnRecordingResumed
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event Action<LckResult<RecordingData>> OnRecordingSaved
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event Action<LckResult> OnRecordingStarted
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event Action<LckResult> OnRecordingStopped
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event Action<LckResult> OnStreamingStarted
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event Action<LckResult> OnStreamingStopped
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public DisabledLckService() { }

	public void add_OnActiveCameraSet(Action<LckResult<ILckCamera>> value) { }

	public void add_OnEchoDisabled(Action<LckResult, EchoDisableReason> value) { }

	public void add_OnEchoEnabled(Action<LckResult> value) { }

	public void add_OnEchoSaved(Action<LckResult<RecordingData>> value) { }

	public void add_OnLowStorageSpace(Action<LckResult> value) { }

	public void add_OnPhotoSaved(Action<LckResult> value) { }

	public void add_OnRecordingPaused(Action<LckResult> value) { }

	public void add_OnRecordingResumed(Action<LckResult> value) { }

	public void add_OnRecordingSaved(Action<LckResult<RecordingData>> value) { }

	public void add_OnRecordingStarted(Action<LckResult> value) { }

	public void add_OnRecordingStopped(Action<LckResult> value) { }

	public void add_OnStreamingStarted(Action<LckResult> value) { }

	public void add_OnStreamingStopped(Action<LckResult> value) { }

	public LckResult CapturePhoto() { }

	private static LckResult<T> Disabled() { }

	private static LckResult Disabled() { }

	public void Dispose() { }

	public LckResult<ILckCamera> GetActiveCamera() { }

	public LckResult<LckCaptureType> GetActiveCaptureType() { }

	public LckResult<LckDescriptor> GetDescriptor() { }

	public LckResult<TimeSpan> GetEchoBufferDuration() { }

	public LckResult<TimeSpan> GetEchoMaxBufferDuration() { }

	public LckResult<float> GetGameOutputLevel() { }

	public LckResult<float> GetMicrophoneOutputLevel() { }

	public LckResult<TimeSpan> GetRecordingDuration() { }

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

	public void remove_OnActiveCameraSet(Action<LckResult<ILckCamera>> value) { }

	public void remove_OnEchoDisabled(Action<LckResult, EchoDisableReason> value) { }

	public void remove_OnEchoEnabled(Action<LckResult> value) { }

	public void remove_OnEchoSaved(Action<LckResult<RecordingData>> value) { }

	public void remove_OnLowStorageSpace(Action<LckResult> value) { }

	public void remove_OnPhotoSaved(Action<LckResult> value) { }

	public void remove_OnRecordingPaused(Action<LckResult> value) { }

	public void remove_OnRecordingResumed(Action<LckResult> value) { }

	public void remove_OnRecordingSaved(Action<LckResult<RecordingData>> value) { }

	public void remove_OnRecordingStarted(Action<LckResult> value) { }

	public void remove_OnRecordingStopped(Action<LckResult> value) { }

	public void remove_OnStreamingStarted(Action<LckResult> value) { }

	public void remove_OnStreamingStopped(Action<LckResult> value) { }

	public LckResult ResumeRecording() { }

	public LckResult SetActiveCamera(string cameraId, string monitorId = null) { }

	public LckResult SetActiveCaptureType(LckCaptureType captureType) { }

	public LckResult SetCameraOrientation(LckCameraOrientation orientation) { }

	public LckResult SetEchoEnabled(bool enabled) { }

	public Task<LckResult> SetEchoEnabledAsync(bool enabled) { }

	public LckResult SetGameAudioCaptureActive(bool isActive) { }

	public LckResult SetGameAudioGain(float gain) { }

	public LckResult SetMicrophoneCaptureActive(bool isActive) { }

	public LckResult SetMicrophoneGain(float gain) { }

	public LckResult SetPreviewActive(bool isActive) { }

	public LckResult SetTrackAudioBitrate(uint audioBitrate) { }

	public LckResult SetTrackBitrate(uint bitrate) { }

	public LckResult SetTrackDescriptor(LckCaptureType captureType, CameraTrackDescriptor cameraTrackDescriptor) { }

	public LckResult SetTrackDescriptor(CameraTrackDescriptor cameraTrackDescriptor) { }

	public LckResult SetTrackFramerate(uint framerate) { }

	public LckResult SetTrackResolution(CameraResolutionDescriptor cameraResolutionDescriptor) { }

	public LckResult StartRecording() { }

	public LckResult StartStreaming() { }

	public LckResult StopAllDiscreetAudio() { }

	public LckResult StopRecording() { }

	public LckResult StopStreaming() { }

	private static LckResult Success() { }

	private static LckResult<T> Success(T result) { }

	public LckResult TriggerEchoSave() { }

}

