namespace Photon.Voice;

internal class SpacingProfile
{
	public class ShortToFloat
	{
		private Action<FrameOut<float>> output; //Field offset: 0x10
		private float[] buf; //Field offset: 0x18

		public ShortToFloat(Action<FrameOut<float>> output) { }

		public void Output(FrameOut<short> shortBuf) { }

	}

	private short[] buf; //Field offset: 0x10
	private bool[] info; //Field offset: 0x18
	private int capacity; //Field offset: 0x20
	private int ptr; //Field offset: 0x24
	private Stopwatch watch; //Field offset: 0x28
	private long watchLast; //Field offset: 0x30
	private bool flushed; //Field offset: 0x38

	public string Dump
	{
		 get { } //Length: 648
	}

	public int Max
	{
		 get { } //Length: 296
	}

	public SpacingProfile(int capacity) { }

	[CompilerGenerated]
	private string <get_Dump>b__11_0(short v, int i) { }

	public string get_Dump() { }

	public int get_Max() { }

	public void Start() { }

	public void Update(bool lost, bool flush) { }

}

