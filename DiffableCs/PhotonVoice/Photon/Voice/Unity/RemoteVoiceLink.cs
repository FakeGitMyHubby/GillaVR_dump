namespace Photon.Voice.Unity;

public class RemoteVoiceLink
{
	public readonly VoiceInfo VoiceInfo; //Field offset: 0x10
	public readonly int PlayerId; //Field offset: 0x40
	public readonly byte VoiceId; //Field offset: 0x44
	public readonly int ChannelId; //Field offset: 0x48
	private Action<FrameOut<float>> FloatFrameDecoded; //Field offset: 0x50
	private Action RemoteVoiceRemoved; //Field offset: 0x58
	private string cached; //Field offset: 0x60

	public event Action<FrameOut<float>> FloatFrameDecoded
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event Action RemoteVoiceRemoved
	{
		 add { } //Length: 156
		 remove { } //Length: 156
	}

	public RemoteVoiceLink(VoiceInfo info, int playerId, byte voiceId, int channelId, ref RemoteVoiceOptions options) { }

	public void add_FloatFrameDecoded(Action<FrameOut<float>> value) { }

	public void add_RemoteVoiceRemoved(Action value) { }

	private void OnDecodedFrameFloatAction(FrameOut<float> floats) { }

	private void OnRemoteVoiceRemoveAction() { }

	public void remove_FloatFrameDecoded(Action<FrameOut<float>> value) { }

	public void remove_RemoteVoiceRemoved(Action value) { }

	public override string ToString() { }

}

