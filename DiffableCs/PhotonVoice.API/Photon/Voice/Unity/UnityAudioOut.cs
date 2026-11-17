namespace Photon.Voice.Unity;

public class UnityAudioOut
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_0
	{
		public Action<float[]> callback; //Field offset: 0x10

		public <>c__DisplayClass8_0() { }

		internal void <SetCallback>b__0(float[] buf, int ch) { }

	}

	protected readonly AudioSource source; //Field offset: 0xA8
	protected AudioClip clip; //Field offset: 0xB0

	public override long OutPos
	{
		 get { } //Length: 36
	}

	public UnityAudioOut(AudioSource audioSource, PlayDelayConfig playDelayConfig, ILogger logger, string logPrefix, bool debugInfo) { }

	public override long get_OutPos() { }

	public override void OutCreate(int frequency, int channels, int bufferSamples) { }

	public override void OutStart() { }

	public override void OutWrite(float[] data, int offsetSamples) { }

	public override void Stop() { }

}

