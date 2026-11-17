namespace Oculus.Platform;

public static class Voip
{

	public static void Accept(ulong userID) { }

	public static Request AcceptRequest(ulong userId) { }

	public static VoipDtxState GetIsConnectionUsingDtx(ulong peerID) { }

	public static Request<VoipDtxState> GetIsConnectionUsingDtxRequest(ulong peerId) { }

	public static VoipBitrate GetLocalBitrate(ulong peerID) { }

	public static Request<VoipBitrate> GetLocalBitrateRequest(ulong peerId) { }

	public static Request<MicrophoneAvailabilityState> GetMicrophoneAvailability() { }

	public static Request<nuint> GetOutputBufferMaxSize() { }

	public static Request<nuint> GetPcmSize(ulong senderId) { }

	public static VoipBitrate GetRemoteBitrate(ulong peerID) { }

	public static Request<VoipBitrate> GetRemoteBitrateRequest(ulong peerId) { }

	public static Request<uint> GetSyncTimestamp(ulong userId) { }

	public static Request<long> GetSyncTimestampDifference(uint lhs, uint rhs) { }

	public static VoipMuteState GetSystemVoipMicrophoneMuted() { }

	public static Request<VoipMuteState> GetSystemVoipMicrophoneMutedRequest() { }

	public static SystemVoipStatus GetSystemVoipStatus() { }

	public static Request<SystemVoipStatus> GetSystemVoipStatusRequest() { }

	public static void SetMicrophoneAvailabilityStateUpdateNotificationCallback(Callback<string> callback) { }

	public static void SetMicrophoneMuted(VoipMuteState state) { }

	public static Request SetMicrophoneMutedRequest(VoipMuteState state) { }

	public static void SetNewConnectionOptions(VoipOptions voipOptions) { }

	public static Request SetNewConnectionOptionsRequest(VoipOptions voipOptions) { }

	public static Request SetOutputSampleRate(VoipSampleRate rate) { }

	public static void SetSystemVoipStateNotificationCallback(Callback<SystemVoipState> callback) { }

	public static void Start(ulong userID) { }

	public static Request StartRequest(ulong userId) { }

	public static void Stop(ulong userID) { }

	public static Request StopRequest(ulong userId) { }

}

