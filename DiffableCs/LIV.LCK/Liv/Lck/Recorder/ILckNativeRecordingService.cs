namespace Liv.Lck.Recorder;

internal interface ILckNativeRecordingService
{

	public bool CreateNativeMuxer() { }

	public void DestroyNativeMuxer() { }

	public LckEncodedPacketCallback GetMuxPacketCallback() { }

	public bool HasNativeMuxer() { }

	public void SetNativeMuxerLogLevel(LogLevel logLevel) { }

	public bool StartNativeMuxer(ref MuxerConfig config) { }

	public bool StopNativeMuxer() { }

}

