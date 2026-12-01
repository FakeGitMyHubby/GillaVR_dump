namespace Photon.Voice;

public class RawCodec
{
	public class Decoder`1 : T, PlayFabRequestEvent<AddInventoryItemsRequest>
	{
		private string <Error>k__BackingField; //Field offset: 0x0
		private I[] buf; //Field offset: 0x0
		private int sizeofT; //Field offset: 0x0
		private Action<FrameOut<I>> output; //Field offset: 0x0

		public string Error
		{
			 get { } //Length: 8
			private set { } //Length: 8
		}

		public Decoder`1(Action<FrameOut<I>> output) { }

		public void Dispose() { }

		public string get_Error() { }

		public void Input(ref FrameBuffer byteBuf) { }

		public void Open(VoiceInfo info) { }

		private void set_Error(string value) { }

	}

	public class Encoder`1 : PlayFabRequestEvent<AddGenericIDRequest>, T, PlayFabRequestEvent<AddGenericIDRequest>
	{
		private static readonly ArraySegment<byte> EmptyBuffer; //Field offset: 0x0
		private string <Error>k__BackingField; //Field offset: 0x0
		private Action<ArraySegment<byte>, FrameFlags> <Output>k__BackingField; //Field offset: 0x0
		private int sizeofT; //Field offset: 0x0
		private byte[] byteBuf; //Field offset: 0x0

		public string Error
		{
			 get { } //Length: 8
			private set { } //Length: 8
		}

		public Action<ArraySegment<byte>, FrameFlags> Output
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		private static Encoder`1() { }

		public Encoder`1() { }

		public ArraySegment<byte> DequeueOutput(out FrameFlags flags) { }

		public void Dispose() { }

		public void EndOfStream() { }

		public string get_Error() { }

		public Action<ArraySegment<byte>, FrameFlags> get_Output() { }

		public T GetPlatformAPI() { }

		public void Input(T[] buf) { }

		private void set_Error(string value) { }

		public void set_Output(Action<ArraySegment<byte>, FrameFlags> value) { }

	}

	public class Util
	{

		public Util() { }

		internal static int bestEncoderSampleRate(int f) { }

	}


	public RawCodec() { }

}

