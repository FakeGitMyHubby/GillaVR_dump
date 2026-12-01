namespace Photon.Voice;

public class OpusCodec
{
	public class Decoder`1 : PlayFabRequestEvent<AcceptGroupInvitationRequest>, T
	{
		protected OpusDecoder<I> decoder; //Field offset: 0x0
		private ILogger logger; //Field offset: 0x0
		private string <Error>k__BackingField; //Field offset: 0x0
		private Action<FrameOut<I>> output; //Field offset: 0x0

		public string Error
		{
			 get { } //Length: 8
			private set { } //Length: 8
		}

		public Decoder`1(Action<FrameOut<I>> output, ILogger logger) { }

		public void Dispose() { }

		public string get_Error() { }

		public void Input(ref FrameBuffer buf) { }

		public void Open(VoiceInfo i) { }

		private void set_Error(string value) { }

	}

	public abstract class Encoder`1 : T, PlayFabRequestEvent<AcceptGroupApplicationRequest>, T
	{
		private static readonly ArraySegment<byte> EmptyBuffer; //Field offset: 0x0
		protected OpusEncoder encoder; //Field offset: 0x0
		protected bool disposed; //Field offset: 0x0
		private string <Error>k__BackingField; //Field offset: 0x0
		private Action<ArraySegment<byte>, FrameFlags> output; //Field offset: 0x0

		public string Error
		{
			 get { } //Length: 8
			private set { } //Length: 8
		}

		public Action<ArraySegment<byte>, FrameFlags> Output
		{
			 get { } //Length: 8
			 set { } //Length: 60
		}

		private static Encoder`1() { }

		protected Encoder`1(VoiceInfo i, ILogger logger) { }

		public ArraySegment<byte> DequeueOutput(out FrameFlags flags) { }

		public void Dispose() { }

		protected abstract void encodeTyped(B[] buf) { }

		public void EndOfStream() { }

		public string get_Error() { }

		public Action<ArraySegment<byte>, FrameFlags> get_Output() { }

		public T GetPlatformAPI() { }

		public void Input(B[] buf) { }

		private void set_Error(string value) { }

		public void set_Output(Action<ArraySegment<byte>, FrameFlags> value) { }

	}

	public class EncoderFloat
	{

		internal EncoderFloat(VoiceInfo i, ILogger logger) { }

		protected override void encodeTyped(float[] buf) { }

	}

	public class EncoderShort
	{

		internal EncoderShort(VoiceInfo i, ILogger logger) { }

		protected override void encodeTyped(short[] buf) { }

	}

	public delegate Factory
	{

		public Factory(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(ImageBufferNativePool<T> pool, ImageBufferInfo info, AsyncCallback callback, object object) { }

		public virtual T EndInvoke(IAsyncResult result) { }

		public virtual T Invoke(ImageBufferNativePool<T> pool, ImageBufferInfo info) { }

	}

	public static class Factory
	{

		public static IEncoder CreateEncoder(VoiceInfo i, ILogger logger) { }

	}

	public enum FrameDuration : int
	{
		Frame2dot5ms = null,
		Frame5ms = null,
		Frame10ms = null,
		Frame20ms = null,
		Frame40ms = null,
		Frame60ms = null,
	}


	public static string Version
	{
		 get { } //Length: 4
	}

	public OpusCodec() { }

	public static string get_Version() { }

}

