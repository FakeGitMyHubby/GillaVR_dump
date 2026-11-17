namespace Photon.Voice;

public class LocalVoiceAudioDummy : LocalVoice, IEnumerator<ColliderDrawInfo>
{
	public static LocalVoiceAudioDummy Dummy; //Field offset: 0x0
	private VoiceDetectorDummy voiceDetector; //Field offset: 0x100
	private LevelMeterDummy levelMeter; //Field offset: 0x108

	public ILevelMeter LevelMeter
	{
		 get { } //Length: 8
	}

	public IVoiceDetector VoiceDetector
	{
		 get { } //Length: 8
	}

	public bool VoiceDetectorCalibrating
	{
		 get { } //Length: 8
	}

	private static LocalVoiceAudioDummy() { }

	public LocalVoiceAudioDummy() { }

	public ILevelMeter get_LevelMeter() { }

	public IVoiceDetector get_VoiceDetector() { }

	public bool get_VoiceDetectorCalibrating() { }

	public void VoiceDetectorCalibrate(int durationMs, Action<float> onCalibrated = null) { }

}

