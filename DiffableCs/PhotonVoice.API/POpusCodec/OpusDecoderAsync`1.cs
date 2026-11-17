namespace POpusCodec;

public class OpusDecoderAsync`1
{
	protected static Dictionary<nint, OpusDecoderAsync<T>> handles; //Field offset: 0x0
	private float[] bufOutFloat; //Field offset: 0x0
	private short[] bufOutShort; //Field offset: 0x0

	private static OpusDecoderAsync`1() { }

	public OpusDecoderAsync`1(Action<FrameOut<T>> output, SamplingRate outputSamplingRateHz, Channels numChannels, int frameDurationSamples) { }

	protected void dataCallback(nint p, int count, bool endOfStream) { }

	[MonoPInvokeCallback(typeof(System.Action`4<System.IntPtr, System.IntPtr, System.Int32, System.Boolean>))]
	public static void DataCallbackStatic(nint handle, nint p, int count, bool endOfStream) { }

	public override void Dispose() { }

}

