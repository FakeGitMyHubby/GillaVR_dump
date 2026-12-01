namespace Photon.Voice.Unity;

public class PhotonVoiceCreatedParams
{
	private LocalVoice <Voice>k__BackingField; //Field offset: 0x10
	private IAudioDesc <AudioDesc>k__BackingField; //Field offset: 0x18

	public IAudioDesc AudioDesc
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public LocalVoice Voice
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public PhotonVoiceCreatedParams() { }

	public IAudioDesc get_AudioDesc() { }

	public LocalVoice get_Voice() { }

	public void set_AudioDesc(IAudioDesc value) { }

	public void set_Voice(LocalVoice value) { }

}

