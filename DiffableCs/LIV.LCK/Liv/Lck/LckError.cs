namespace Liv.Lck;

public enum LckError : int
{
	ServiceNotCreated = null,
	ServiceDisposed = null,
	InvalidDescriptor = null,
	CameraIdNotFound = null,
	MonitorIdNotFound = null,
	MicrophonePermissionDenied = null,
	CaptureAlreadyStarted = null,
	NotCurrentlyRecording = null,
	NotPaused = null,
	RecordingError = null,
	PhotoCaptureError = null,
	CantEditSettingsWhileCapturing = null,
	NotEnoughStorageSpace = null,
	FailedToCopyRecordingToGallery = null,
	FailedToCopyPhotoToGallery = null,
	UnsupportedGraphicsApi = null,
	UnsupportedPlatform = null,
	MicrophoneError = null,
	StreamerNotImplemented = null,
	StreamingError = null,
	EncodingError = null,
	EchoError = null,
	UnknownError = null,
}

