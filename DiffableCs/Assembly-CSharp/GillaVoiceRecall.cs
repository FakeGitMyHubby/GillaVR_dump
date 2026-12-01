//Type is in global namespace

public static class GillaVoiceRecall
{
	private class Drop`1 : Func<Renderer, Canvas>, T
	{

		public Drop`1() { }

		public void Dispose() { }

		public T[] Process(T[] buf) { }

	}

	public sealed class Recording
	{
		private readonly object gate; //Field offset: 0x10
		private byte[] ring; //Field offset: 0x18
		private int head; //Field offset: 0x20
		private int count; //Field offset: 0x24
		private long talked; //Field offset: 0x28
		private long lastTalk; //Field offset: 0x30
		private double at; //Field offset: 0x38
		private float last; //Field offset: 0x40
		private float low; //Field offset: 0x44
		private int lowRate; //Field offset: 0x48
		private float lowIn; //Field offset: 0x4C
		private int quiet; //Field offset: 0x50
		private float[] mono; //Field offset: 0x58
		private int voices; //Field offset: 0x60
		private long gone; //Field offset: 0x68

		public int Bytes
		{
			 get { } //Length: 240
		}

		public long GoneTicks
		{
			 get { } //Length: 232
		}

		public float Seconds
		{
			 get { } //Length: 260
		}

		public long Talked
		{
			 get { } //Length: 232
		}

		public Recording() { }

		public void Add(float[] frame, int rate, int channels) { }

		public int get_Bytes() { }

		public long get_GoneTicks() { }

		public float get_Seconds() { }

		public long get_Talked() { }

		internal void Linked() { }

		public void Unlinked() { }

		public byte[] Wav(out float seconds, out float ago) { }

		public byte[] Wav(out float seconds, out float ago, float newest) { }

	}

	private static readonly Dictionary<string, Recording> kept; //Field offset: 0x0
	private static Recording self; //Field offset: 0x8

	public static long BytesHeld
	{
		 get { } //Length: 712
	}

	public static int Count
	{
		 get { } //Length: 376
	}

	public static Recording Self
	{
		 get { } //Length: 412
	}

	private static GillaVoiceRecall() { }

	internal static void <WavHeader>g__Int|23_1(int at, int v, ref <>c__DisplayClass23_0 unnamed_param_2) { }

	internal static void <WavHeader>g__Short|23_2(int at, int v, ref <>c__DisplayClass23_0 unnamed_param_2) { }

	internal static void <WavHeader>g__Text|23_0(int at, string s, ref <>c__DisplayClass23_0 unnamed_param_2) { }

	public static byte[] Clip(string user, out float seconds, out float ago) { }

	public static void Forget() { }

	public static short FromMuLaw(byte u) { }

	public static long get_BytesHeld() { }

	public static int get_Count() { }

	public static Recording get_Self() { }

	public static byte MuLaw(float v) { }

	public static void Prune(long now) { }

	public static float Seconds(string user) { }

	public static Recording Track(string user) { }

	public static void WavHeader(byte[] wav, int samples, int rate) { }

}

