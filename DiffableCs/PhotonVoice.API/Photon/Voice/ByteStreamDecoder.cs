namespace Photon.Voice;

public class ByteStreamDecoder : ParallelForJobStruct<RegisterNewMaterialsJob>, T
{
	public struct PlayDelayConfig
	{
		public static PlayDelayConfig Default; //Field offset: 0x0
		public int Low; //Field offset: 0x0
		public int High; //Field offset: 0x4
		public int Max; //Field offset: 0x8
		public int SpeedUpPerc; //Field offset: 0xC

		public int Delay
		{
			 get { } //Length: 8
			 set { } //Length: 112
		}

		private static PlayDelayConfig() { }

		public int get_Delay() { }

		public void set_Delay(int value) { }

	}

	private OutputDelegate output; //Field offset: 0x10
	private Action onMissingFrame; //Field offset: 0x18

	public string Error
	{
		 get { } //Length: 64
	}

	public ByteStreamDecoder(OutputDelegate output, Action onMissingFrame) { }

	public void Dispose() { }

	public string get_Error() { }

	public void Input(ref FrameBuffer buf) { }

	public void Open(VoiceInfo info) { }

}

