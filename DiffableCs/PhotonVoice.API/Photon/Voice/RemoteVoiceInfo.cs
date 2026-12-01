namespace Photon.Voice;

public class RemoteVoiceInfo
{
	private VoiceInfo <Info>k__BackingField; //Field offset: 0x10
	private int <ChannelId>k__BackingField; //Field offset: 0x40
	private int <PlayerId>k__BackingField; //Field offset: 0x44
	private byte <VoiceId>k__BackingField; //Field offset: 0x48

	public int ChannelId
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public VoiceInfo Info
	{
		 get { } //Length: 20
		private set { } //Length: 36
	}

	public int PlayerId
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public byte VoiceId
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	internal RemoteVoiceInfo(int channelId, int playerId, byte voiceId, VoiceInfo info) { }

	public int get_ChannelId() { }

	public VoiceInfo get_Info() { }

	public int get_PlayerId() { }

	public byte get_VoiceId() { }

	private void set_ChannelId(int value) { }

	private void set_Info(VoiceInfo value) { }

	private void set_PlayerId(int value) { }

	private void set_VoiceId(byte value) { }

}

