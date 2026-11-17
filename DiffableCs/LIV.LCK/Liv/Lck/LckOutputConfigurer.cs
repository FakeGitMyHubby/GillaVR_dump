namespace Liv.Lck;

internal class LckOutputConfigurer : T
{
	[CompilerGenerated]
	private sealed class <StartEncodingAfterWarmupFrames>d__21 : T, IComparable<JValue>, T
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public LckEncodeLooper <>4__this; //Field offset: 0x20
		public int warmupFrameCount; //Field offset: 0x28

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
		public <StartEncodingAfterWarmupFrames>d__21(int <>1__state) { }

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

	private readonly ILckEventBus _eventBus; //Field offset: 0x10
	private CameraTrackDescriptor _recordingCameraTrackDescriptor; //Field offset: 0x18
	private CameraTrackDescriptor _streamingCameraTrackDescriptor; //Field offset: 0x2C
	private LckCaptureType _activeCaptureType; //Field offset: 0x40

	[Preserve]
	public LckOutputConfigurer(ILckQualityConfig qualityConfig, ILckEventBus eventBus) { }

	private void ConfigureDefaultSettings(ILckQualityConfig qualityConfig) { }

	public LckResult ConfigureFromQualityConfig(QualityOption qualityOption) { }

	private static LckResult CreateQualityConfigurationResult(QualityOption qualityOption, bool isRecordingValid, bool isStreamingValid) { }

	private static int DetermineAudioSystemSampleRate() { }

	public LckResult<CameraTrackDescriptor> GetActiveCameraTrackDescriptor() { }

	public LckResult<LckCaptureType> GetActiveCaptureType() { }

	public LckResult<uint> GetAudioSampleRate() { }

	private static LckCameraOrientation GetCameraOrientation(CameraResolutionDescriptor resolution) { }

	public LckResult<CameraTrackDescriptor> GetCameraTrackDescriptor(LckCaptureType captureType) { }

	public LckResult<uint> GetNumberOfAudioChannels() { }

	private CameraResolutionDescriptor GetResolution(LckCaptureType captureType) { }

	private static bool IsValidDescriptor(CameraTrackDescriptor descriptor) { }

	private static LckResult NewUnknownCaptureTypeError() { }

	private static LckResult<T> NewUnknownCaptureTypeError() { }

	private void OnActiveCameraTrackDescriptorChanged() { }

	public LckResult SetActiveAudioBitrate(uint bitrate) { }

	public LckResult SetActiveCameraTrackDescriptor(CameraTrackDescriptor trackDescriptor) { }

	public LckResult SetActiveCaptureType(LckCaptureType captureType) { }

	public LckResult SetActiveResolution(CameraResolutionDescriptor resolution) { }

	public LckResult SetActiveVideoBitrate(uint bitrate) { }

	public LckResult SetActiveVideoFramerate(uint framerate) { }

	public LckResult SetCameraOrientation(LckCameraOrientation orientation) { }

	private LckResult SetCameraOrientation(LckCaptureType captureType, LckCameraOrientation orientation) { }

	public LckResult SetCameraTrackDescriptor(LckCaptureType captureType, CameraTrackDescriptor trackDescriptor) { }

	private LckResult SetResolution(LckCaptureType captureType, CameraResolutionDescriptor resolution) { }

	private void TriggerCameraFramerateChangedEvent(uint framerate) { }

	private void TriggerCameraResolutionChangedEvent(CameraResolutionDescriptor resolution) { }

}

