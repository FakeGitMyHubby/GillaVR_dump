namespace Liv.Lck.Encoding;

internal interface ILckEncoder : IComparable<Panel>
{

	public LckResult AcquireEncoder(EncoderConsumer consumer, CameraTrackDescriptor descriptor, IEnumerable<LckEncodedPacketHandler> handlers) { }

	public bool EncodeFrame(float videoTimeSeconds, AudioBuffer audioData, bool encodeVideo) { }

	public EncoderSessionData GetCurrentSessionData() { }

	public bool IsActive() { }

	public bool IsPaused() { }

	public Task<LckResult> ReleaseEncoderAsync(EncoderConsumer consumer, IEnumerable<LckEncodedPacketHandler> handlers) { }

	public void SetLogLevel(LogLevel logLevel) { }

}

