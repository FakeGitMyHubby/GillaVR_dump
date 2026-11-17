namespace Liv.Lck.Streaming;

internal interface ILckStreamer : T, IComparable<Tick>
{

	public bool IsStreaming
	{
		 get { } //Length: 0
	}

	public bool get_IsStreaming() { }

	public LckResult<TimeSpan> GetStreamDuration() { }

	public void SetLogLevel(LogLevel logLevel) { }

	public LckResult StartStreaming() { }

	public LckResult StopStreaming(StopReason stopReason) { }

}

