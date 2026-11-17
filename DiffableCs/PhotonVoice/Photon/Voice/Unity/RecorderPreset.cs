namespace Photon.Voice.Unity;

[AddComponentMenu("Photon Voice/Recorder Preset")]
public class RecorderPreset : VoiceComponent
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass127_0
	{
		public Recorder <>4__this; //Field offset: 0x10
		public Action<float> detectionEndedCallback; //Field offset: 0x18

		public <>c__DisplayClass127_0() { }

		internal void <VoiceDetectorCalibrate>b__0(float newThreshold) { }

	}

	[Tooltip("On which platform to apply the filter.")]
	public RuntimePlatform Platform; //Field offset: 0x28
	[Header("Overrides:")]
	[Tooltip("Which microphone API to use when the Source is set to Microphone.")]
	public MicType MicrophoneType; //Field offset: 0x2C
	[Tooltip("Enable WebRtcAudioDsp component.")]
	public bool DSPEnabled; //Field offset: 0x30
	public DSP DSPSettings; //Field offset: 0x31

	public RecorderPreset() { }

	protected override void Awake() { }

}

