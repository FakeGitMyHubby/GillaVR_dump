namespace Photon.Voice;

public struct RemoteVoiceOptions
{
	private Action <OnRemoteVoiceRemoveAction>k__BackingField; //Field offset: 0x0
	private IDecoder <Decoder>k__BackingField; //Field offset: 0x8
	private readonly ILogger logger; //Field offset: 0x10
	private readonly VoiceInfo voiceInfo; //Field offset: 0x18
	private readonly string <logPrefix>k__BackingField; //Field offset: 0x48

	public IDecoder Decoder
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal string logPrefix
	{
		 get { } //Length: 8
	}

	public Action OnRemoteVoiceRemoveAction
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public RemoteVoiceOptions(ILogger logger, string logPrefix, VoiceInfo voiceInfo) { }

	public IDecoder get_Decoder() { }

	internal string get_logPrefix() { }

	public Action get_OnRemoteVoiceRemoveAction() { }

	public void set_Decoder(IDecoder value) { }

	public void set_OnRemoteVoiceRemoveAction(Action value) { }

	private void setOutput(Action<FrameOut<T>> output) { }

	public void SetOutput(Action<FrameOut<float>> output) { }

	public void SetOutput(Action<FrameOut<short>> output) { }

}

