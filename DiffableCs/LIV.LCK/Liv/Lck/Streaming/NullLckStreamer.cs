namespace Liv.Lck.Streaming;

internal class NullLckStreamer : T, List<VolumeComponent>, T
{

	public LckCaptureState CurrentCaptureState
	{
		 get { } //Length: 8
	}

	public bool IsStreaming
	{
		 get { } //Length: 8
	}

	public NullLckStreamer() { }

	public void Dispose() { }

	public LckCaptureState get_CurrentCaptureState() { }

	public bool get_IsStreaming() { }

	public LckResult<TimeSpan> GetStreamDuration() { }

	public LckResult<bool> IsPaused() { }

	public void SetLogLevel(LogLevel logLevel) { }

	public LckResult StartStreaming() { }

	public LckResult StopStreaming(StopReason stopReason) { }

}

