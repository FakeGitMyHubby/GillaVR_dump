namespace Photon.Voice.Unity;

public class RecorderPreset : VoiceComponent
{
	private sealed class <>c__DisplayClass127_0
	{
		public Recorder <>4__this; //Field offset: 0x10
		public Action<float> detectionEndedCallback; //Field offset: 0x18

		public <>c__DisplayClass127_0() { }

		internal void <VoiceDetectorCalibrate>b__0(float newThreshold) { }

	}

	public RuntimePlatform Platform; //Field offset: 0x28
	public MicType MicrophoneType; //Field offset: 0x2C
	public bool DSPEnabled; //Field offset: 0x30
	public DSP DSPSettings; //Field offset: 0x31

	public RecorderPreset() { }

	protected override void Awake() { }

}

