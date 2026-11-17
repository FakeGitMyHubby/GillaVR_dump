namespace Photon.Voice;

public class Realtime5Transport : RealtimeClient, IEnumerator<InputBinding>, T
{
	private enum EventParam : byte
	{
		VoiceId = null,
		SamplingRate = null,
		Channels = null,
		FrameDurationUs = null,
		Bitrate = null,
		Width = null,
		Height = null,
		FPS = null,
		KeyFrameInt = null,
		UserData = null,
		EventNumber = null,
		Codec = null,
		EventBufferSize = null,
	}

	internal const int REMOTE_VOICE_CHANNEL = null; //Field offset: 0x0
	protected VoiceClient voiceClient; //Field offset: 0x170
	private PhotonTransportProtocol protocol; //Field offset: 0x178
	protected readonly bool cppCompatibilityMode; //Field offset: 0x180
	protected readonly ILogger logger; //Field offset: 0x188

	protected virtual byte FrameCode
	{
		 get { } //Length: 8
	}

	public VoiceClient VoiceClient
	{
		 get { } //Length: 8
	}

	public Realtime5Transport(ILogger logger = null, ConnectionProtocol connectionProtocol = null, bool cppCompatibilityMode = null) { }

	private RaiseEventArgs buildEvOptFromTargets(bool targetMe, int[] targetPlayers) { }

	protected virtual object buildFrameMessage(byte voiceId, ushort evNumber, byte frNumber, ArraySegment<byte> data, FrameFlags flags) { }

	[Obsolete("Use RealtimePeer::OpChangeGroups().")]
	public virtual bool ChangeAudioGroups(byte[] groupsToRemove, byte[] groupsToAdd) { }

	public string ChannelIdStr(int channelId) { }

	public void Dispose() { }

	protected virtual byte get_FrameCode() { }

	public VoiceClient get_VoiceClient() { }

	public virtual int GetPayloadFragmentSize(SendFrameParams par) { }

	public bool IsChannelJoined(int channelId) { }

	protected virtual void onEventActionVoiceClient(EventData ev) { }

	private void onStateChangeVoiceClient(ClientState fromState, ClientState state) { }

	public string PlayerIdStr(int playerId) { }

	public void SendFrame(ArraySegment<byte> data, FrameFlags flags, ushort evNumber, byte frNumber, byte voiceId, int channelId, SendFrameParams par) { }

	public void SendVoiceInfo(LocalVoice voice, int channelId, bool targetMe, int[] targetPlayers) { }

	public void SendVoiceRemove(LocalVoice voice, int channelId, bool targetMe, int[] targetPlayers) { }

	public void Service() { }

}

