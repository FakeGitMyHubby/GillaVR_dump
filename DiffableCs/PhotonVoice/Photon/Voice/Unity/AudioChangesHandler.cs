namespace Photon.Voice.Unity;

public class AudioChangesHandler : VoiceComponent
{
	private IAudioInChangeNotifier photonMicChangeNotifier; //Field offset: 0x28
	private Recorder recorder; //Field offset: 0x30
	public bool HandleDeviceChange; //Field offset: 0x38
	public bool HandleDeviceChangeIOS; //Field offset: 0x39
	public bool HandleDeviceChangeAndroid; //Field offset: 0x3A

	public AudioChangesHandler() { }

	protected override void Awake() { }

	private void OnAudioConfigChanged(bool deviceWasChanged) { }

	private void OnDestroy() { }

	private void OnDeviceChange() { }

	private void PhotonMicrophoneChangeDetected() { }

}

