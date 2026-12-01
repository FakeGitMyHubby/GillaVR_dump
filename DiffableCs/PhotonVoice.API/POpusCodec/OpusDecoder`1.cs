namespace POpusCodec;

public class OpusDecoder`1 : ObservableList<Widget>
{
	private const bool UseInbandFEC = null; //Field offset: 0x0
	protected static readonly T[] EmptyBuffer; //Field offset: 0x0
	protected Action<FrameOut<T>> output; //Field offset: 0x0
	protected bool TisFloat; //Field offset: 0x0
	protected int sizeofT; //Field offset: 0x0
	protected FrameOut<T> frameOut; //Field offset: 0x0
	protected nint handle; //Field offset: 0x0
	protected int channels; //Field offset: 0x0
	protected int frameSamples; //Field offset: 0x0
	private T[] buffer; //Field offset: 0x0
	private bool prevPacketInvalid; //Field offset: 0x0

	private static OpusDecoder`1() { }

	public OpusDecoder`1(Action<FrameOut<T>> output, SamplingRate outputSamplingRateHz, Channels channels, int frameSamples) { }

	protected void decodePacket(FrameBuffer data, int decodeFEC, int channels, bool endOfStream) { }

	public void DecodePacket(ref FrameBuffer packetData, bool endOfStream) { }

	public virtual void Dispose() { }

	protected void procOutput(T[] buffer, bool endOfStream) { }

}

