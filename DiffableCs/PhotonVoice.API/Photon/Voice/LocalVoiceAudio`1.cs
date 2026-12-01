namespace Photon.Voice;

public abstract class LocalVoiceAudio`1 : PlayFabRequestEvent<AndroidDevicePushNotificationRegistrationRequest>
{
	protected VoiceDetector<T> voiceDetector; //Field offset: 0x0
	protected VoiceDetectorCalibration<T> voiceDetectorCalibration; //Field offset: 0x0
	protected LevelMeter<T> levelMeter; //Field offset: 0x0
	protected int channels; //Field offset: 0x0

	public virtual ILevelMeter LevelMeter
	{
		 get { } //Length: 8
	}

	public virtual IVoiceDetector VoiceDetector
	{
		 get { } //Length: 8
	}

	public bool VoiceDetectorCalibrating
	{
		 get { } //Length: 32
	}

	internal LocalVoiceAudio`1(VoiceClient voiceClient, byte id, VoiceInfo voiceInfo, IAudioDesc audioSourceDesc, int channelId, VoiceCreateOptions opt) { }

	internal static LocalVoiceAudio<T> Create(VoiceClient voiceClient, byte voiceId, VoiceInfo voiceInfo, IAudioDesc audioSourceDesc, int channelId, VoiceCreateOptions options = null) { }

	public virtual ILevelMeter get_LevelMeter() { }

	public virtual IVoiceDetector get_VoiceDetector() { }

	public bool get_VoiceDetectorCalibrating() { }

	protected void initBuiltinProcessors() { }

	public void VoiceDetectorCalibrate(int durationMs, Action<float> onCalibrated = null) { }

}

