namespace Liv.Lck;

public interface ILckService : IComparable<long>
{

	public event Action<LckResult<ILckCamera>> OnActiveCameraSet
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action<LckResult, EchoDisableReason> OnEchoDisabled
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action<LckResult> OnEchoEnabled
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action<LckResult<RecordingData>> OnEchoSaved
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action<LckResult> OnLowStorageSpace
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action<LckResult> OnPhotoSaved
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action<LckResult> OnRecordingPaused
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action<LckResult> OnRecordingResumed
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action<LckResult<RecordingData>> OnRecordingSaved
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action<LckResult> OnRecordingStarted
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action<LckResult> OnRecordingStopped
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action<LckResult> OnStreamingStarted
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action<LckResult> OnStreamingStopped
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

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

	public LckResult TriggerEchoSave() { }

}

