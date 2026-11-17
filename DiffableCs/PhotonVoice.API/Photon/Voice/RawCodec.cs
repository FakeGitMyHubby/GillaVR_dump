namespace Photon.Voice;

public class RawCodec
{
	public class Decoder`1 : IEnumerator<Assembly>, T
	{
		[CompilerGenerated]
		private string <Error>k__BackingField; //Field offset: 0x0
		private T[] buf; //Field offset: 0x0
		private int sizeofT; //Field offset: 0x0
		private Action<FrameOut<T>> output; //Field offset: 0x0

		public string Error
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 8
		}

		public Decoder`1(Action<FrameOut<T>> output) { }

		public void Dispose() { }

		[CompilerGenerated]
		public string get_Error() { }

		public void Input(ref FrameBuffer byteBuf) { }

		public void Open(VoiceInfo info) { }

		[CompilerGenerated]
		private void set_Error(string value) { }

	}

	public class Encoder`1 : T, IEnumerator<Assembly>, T
	{
		private static readonly ArraySegment<byte> EmptyBuffer; //Field offset: 0x0
		[CompilerGenerated]
		private string <Error>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		private Action<ArraySegment<byte>, FrameFlags> <Output>k__BackingField; //Field offset: 0x0
		private int sizeofT; //Field offset: 0x0
		private byte[] byteBuf; //Field offset: 0x0

		public string Error
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 8
		}

		public Action<ArraySegment<byte>, FrameFlags> Output
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 8
		}

		private static Encoder`1() { }

		public Encoder`1() { }

		public ArraySegment<byte> DequeueOutput(out FrameFlags flags) { }

		public void Dispose() { }

		public void EndOfStream() { }

		[CompilerGenerated]
		public string get_Error() { }

		[CompilerGenerated]
		public Action<ArraySegment<byte>, FrameFlags> get_Output() { }

		public I GetPlatformAPI() { }

		public void Input(T[] buf) { }

		[CompilerGenerated]
		private void set_Error(string value) { }

		[CompilerGenerated]
		public void set_Output(Action<ArraySegment<byte>, FrameFlags> value) { }

	}

	public class Util
	{

		public Util() { }

		internal static int bestEncoderSampleRate(int f) { }

	}


	public RawCodec() { }

}

