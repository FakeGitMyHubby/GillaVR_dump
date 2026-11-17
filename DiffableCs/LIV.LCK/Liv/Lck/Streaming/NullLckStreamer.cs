namespace Liv.Lck.Streaming;

internal class NullLckStreamer : IComparable<TimeSpan>, T, IComparable<ushort>
{

	public LckCaptureState CurrentCaptureState
	{
		 get { } //Length: 8
	}

	public bool IsStreaming
	{
		 get { } //Length: 8
	}

	[Preserve]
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

