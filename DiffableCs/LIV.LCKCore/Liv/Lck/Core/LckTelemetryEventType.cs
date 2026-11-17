namespace Liv.Lck.Core;

public enum LckTelemetryEventType : uint
{
	GameInitialized = null,
	RecordingStarted = null,
	StreamingStarted = null,
	ServiceCreated = null,
	ServiceDisposed = null,
	CameraEnabled = null,
	CameraDisabled = null,
	RecordingStopped = null,
	StreamingStopped = null,
	StreamingError = null,
	PhotoCaptured = null,
	RecorderError = null,
	PhotoCaptureError = null,
	SdkError = null,
	Performance = null,
	EchoEnabled = null,
	EchoSaved = null,
}

