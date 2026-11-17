namespace Photon.Voice.Unity;

[AddComponentMenu("Photon Voice/Unity Voice Client")]
[HelpURL("https://doc.photonengine.com/en-us/voice/v2/getting-started/voice-intro")]
public class UnityVoiceClient : VoiceConnection
{
	[SerializeField]
	public bool UseVoiceAppSettings; //Field offset: 0xDD

	public override bool AlwaysUsePrimaryRecorder
	{
		 get { } //Length: 8
	}

	public UnityVoiceClient() { }

	public override bool ConnectUsingSettings(AppSettings overwriteSettings = null) { }

	public override bool get_AlwaysUsePrimaryRecorder() { }

	protected override Speaker InstantiateSpeakerForRemoteVoice(int playerId, byte voiceId, object userData) { }

	protected override void Start() { }

}

