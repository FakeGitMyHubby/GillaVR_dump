namespace Photon.Voice.Unity;

[HelpURL("https://doc.photonengine.com/en-us/voice/v2")]
public abstract class VoiceComponent : MonoBehaviour
{
	private VoiceComponentImpl impl; //Field offset: 0x20

	protected ILogger Logger
	{
		 get { } //Length: 24
	}

	public string Name
	{
		 set { } //Length: 64
	}

	public VoiceLogger VoiceLogger
	{
		 get { } //Length: 24
	}

	protected VoiceComponent() { }

	protected virtual void Awake() { }

	protected ILogger get_Logger() { }

	public VoiceLogger get_VoiceLogger() { }

	public void set_Name(string value) { }

}

