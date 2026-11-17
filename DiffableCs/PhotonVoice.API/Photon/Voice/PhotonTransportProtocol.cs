namespace Photon.Voice;

internal class PhotonTransportProtocol
{
	private enum EventSubcode : byte
	{
		VoiceInfo = null,
		VoiceRemove = null,
		Frame = null,
	}

	public enum Param : int
	{
		REVERSE_STREAM_DELAY_MS = null,
		AEC = null,
		AEC_HIGH_PASS_FILTER = null,
		AECM = null,
		HIGH_PASS_FILTER = null,
		NS = null,
		NS_LEVEL = null,
		AGC = null,
		AGC_TARGET_LEVEL_DBFS = null,
		AGC_COMPRESSION_GAIN = null,
		AGC_LIMITER = null,
		VAD = null,
		VAD_FRAME_SIZE_MS = null,
		VAD_LIKELIHOOD = null,
		AGC2 = null,
	}

	private VoiceClient voiceClient; //Field offset: 0x10
	private ILogger logger; //Field offset: 0x18

	public PhotonTransportProtocol(VoiceClient voiceClient, ILogger logger) { }

	internal object[] buildFrameMessage(byte voiceId, ushort evNumber, byte frNumber, ArraySegment<byte> data, FrameFlags flags) { }

	internal object[] buildVoiceRemoveMessage(LocalVoice v) { }

	internal object[] buildVoicesInfo(LocalVoice v) { }

	private VoiceInfo createVoiceInfoFromEventPayload(Dictionary<byte, object> h) { }

	internal void onVoiceEvent(object content0, int channelId, int playerId, bool isLocalPlayer) { }

	private void onVoiceInfo(int channelId, int playerId, object payload) { }

	private void onVoiceRemove(int channelId, int playerId, object payload) { }

}

