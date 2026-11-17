namespace Liv.Lck.Streaming;

internal class LckNativeStreamingService : IEquatable<nint>
{
	private const string StreamingLib = null; //Field offset: 0x0
	private nint _streamerContext; //Field offset: 0x10
	private LogLevel _logLevel; //Field offset: 0x18

	public LckNativeStreamingService() { }

	public bool CreateNativeStreamer() { }

	private static nint CreateStreamer() { }

	public void DestroyNativeStreamer() { }

	private static void DestroyStreamer(nint streamerContext) { }

	private static nint GetStreamerCallbackFunction() { }

	public LckEncodedPacketCallback GetStreamPacketCallback() { }

	public bool HasNativeStreamer() { }

	public void SetNativeStreamerLogLevel(LogLevel logLevel) { }

	private static void SetPacketInterleaverEnabled(nint streamerContext, bool enabled) { }

	private static void SetStreamerLogLevel(nint streamerContext, uint level) { }

	public bool StartNativeStreamer(int width, int height) { }

	private static bool StartStreamer(nint streamerContext, int width, int height) { }

	public bool StopNativeStreamer() { }

	private static void StopStreamer(nint streamerContext) { }

	private void UpdateNativeStreamerLogLevel() { }

}

