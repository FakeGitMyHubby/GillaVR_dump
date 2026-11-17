namespace Liv.Lck.Recorder;

internal class LckNativeRecordingService : T
{
	private const string RecordingLib = null; //Field offset: 0x0
	private nint _nativeMuxerContext; //Field offset: 0x10
	private LogLevel _logLevel; //Field offset: 0x18

	[Preserve]
	public LckNativeRecordingService() { }

	private static nint CreateMuxer() { }

	public bool CreateNativeMuxer() { }

	private static void DestroyMuxer(nint muxerContext) { }

	public void DestroyNativeMuxer() { }

	private static nint GetMuxerCallbackFunction() { }

	public LckEncodedPacketCallback GetMuxPacketCallback() { }

	public bool HasNativeMuxer() { }

	private static void SetMuxerLogLevel(nint muxerContext, uint level) { }

	public void SetNativeMuxerLogLevel(LogLevel logLevel) { }

	private static bool StartMuxer(nint muxerContext, ref MuxerConfig config) { }

	public bool StartNativeMuxer(ref MuxerConfig config) { }

	private static void StopMuxer(nint muxerContext) { }

	public bool StopNativeMuxer() { }

	private void UpdateNativeMuxerLogLevel() { }

}

