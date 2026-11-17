namespace Liv.Lck;

internal interface ILckOutputConfigurer
{

	public LckResult ConfigureFromQualityConfig(QualityOption qualityOption) { }

	public LckResult<CameraTrackDescriptor> GetActiveCameraTrackDescriptor() { }

	public LckResult<LckCaptureType> GetActiveCaptureType() { }

	public LckResult<uint> GetAudioSampleRate() { }

	public LckResult<CameraTrackDescriptor> GetCameraTrackDescriptor(LckCaptureType captureType) { }

	public LckResult<uint> GetNumberOfAudioChannels() { }

	public LckResult SetActiveAudioBitrate(uint bitrate) { }

	public LckResult SetActiveCameraTrackDescriptor(CameraTrackDescriptor trackDescriptor) { }

	public LckResult SetActiveCaptureType(LckCaptureType captureType) { }

	public LckResult SetActiveResolution(CameraResolutionDescriptor resolution) { }

	public LckResult SetActiveVideoBitrate(uint bitrate) { }

	public LckResult SetActiveVideoFramerate(uint framerate) { }

	public LckResult SetCameraOrientation(LckCameraOrientation orientation) { }

	public LckResult SetCameraTrackDescriptor(LckCaptureType captureType, CameraTrackDescriptor trackDescriptor) { }

}

