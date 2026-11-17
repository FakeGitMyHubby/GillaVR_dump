namespace Liv.Lck.Streaming;

internal interface ILckNativeStreamingService
{

	public bool CreateNativeStreamer() { }

	public void DestroyNativeStreamer() { }

	public LckEncodedPacketCallback GetStreamPacketCallback() { }

	public bool HasNativeStreamer() { }

	public void SetNativeStreamerLogLevel(LogLevel logLevel) { }

	public bool StartNativeStreamer(int width, int height) { }

	public bool StopNativeStreamer() { }

}

