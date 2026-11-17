namespace Photon.Voice;

public class Realtime5Transport2 : Realtime5Transport
{
	private const int MAX_DATA_OFFSET = null; //Field offset: 0x0

	protected override byte FrameCode
	{
		 get { } //Length: 8
	}

	public Realtime5Transport2(ILogger logger = null, ConnectionProtocol connectionProtocol = null, bool cppCompatibilityMode = null) { }

	protected override object buildFrameMessage(byte voiceId, ushort evNumber, byte frNumber, ArraySegment<byte> data, FrameFlags flags) { }

	protected override byte get_FrameCode() { }

	public override int GetPayloadFragmentSize(SendFrameParams par) { }

	protected override void onEventActionVoiceClient(EventData ev) { }

	internal void onVoiceFrameEvent(object content0, int channelId, int playerId, int localPlayerId) { }

}

