namespace Oculus.Platform;

public static class NetSync
{

	public static Request<NetSyncConnection> Connect(NetSyncOptions connectOptions) { }

	public static Request<NetSyncConnection> Disconnect(long connectionId) { }

	public static Request<nuint> GetAmbisonicFloatPcm(long connectionId, float[] outputBuffer, nuint outputBufferNumElements) { }

	public static Request<nuint> GetAmbisonicInt16Pcm(long connectionId, short[] outputBuffer, nuint outputBufferNumElements) { }

	public static Request<nuint> GetAmbisonicInterleavedFloatPcm(long connectionId, float[] outputBuffer, nuint outputBufferNumElements) { }

	public static Request<nuint> GetAmbisonicInterleavedInt16Pcm(long connectionId, short[] outputBuffer, nuint outputBufferNumElements) { }

	public static Request<bool> GetListenerPosition(long connectionId, ulong sessionId, NetSyncVector3 position) { }

	public static Request<nuint> GetMonostreamFloatPcm(long connectionId, ulong sessionId, float[] outputBuffer, nuint outputBufferNumElements) { }

	public static Request<nuint> GetMonostreamInt16Pcm(long connectionId, ulong sessionId, short[] outputBuffer, nuint outputBufferNumElements) { }

	public static Request<NetSyncSessionList> GetNextNetSyncSessionListPage(NetSyncSessionList list) { }

	public static Request<NetSyncVoipAttenuationValueList> GetNextNetSyncVoipAttenuationValueListPage(NetSyncVoipAttenuationValueList list) { }

	public static Request<nuint> GetPcmBufferMaxSamples() { }

	public static Request<NetSyncSessionList> GetPreviousNetSyncSessionListPage(NetSyncSessionList list) { }

	public static Request<NetSyncVoipAttenuationValueList> GetPreviousNetSyncVoipAttenuationValueListPage(NetSyncVoipAttenuationValueList list) { }

	public static Request<NetSyncSessionList> GetSessions(long connectionId) { }

	public static Request<bool> GetVoipAmplitude(long connectionId, ulong sessionId, NetSyncVector3 amplitude) { }

	public static Request<NetSyncVoipAttenuationValueList> GetVoipAttenuation(long connectionId) { }

	public static Request<NetSyncVoipAttenuationValueList> GetVoipAttenuationDefault() { }

	public static void SetConnectionStatusChangedNotificationCallback(Callback<NetSyncConnection> callback) { }

	public static Request SetListenerPosition(long connectionId, NetSyncVector3 position) { }

	public static void SetSessionsChangedNotificationCallback(Callback<NetSyncSessionsChangedNotification> callback) { }

	public static Request SetVoipAttenuation(long connectionId, float[] distances, float[] decibels) { }

	public static Request SetVoipAttenuationModel(long connectionId, string name, float[] distances, float[] decibels) { }

	public static Request SetVoipChannelCfg(long connectionId, string channelName, string attnmodel, bool disableSpatialization) { }

	public static Request SetVoipGroup(long connectionId, string groupId) { }

	public static Request SetVoipListentoChannels(long connectionId, string[] listentoChannels) { }

	public static Request SetVoipMicSource(long connectionId, NetSyncVoipMicSource micSource) { }

	public static Request<NetSyncSetSessionPropertyResult> SetVoipSessionMuted(long connectionId, ulong sessionId, bool muted) { }

	public static Request SetVoipSpeaktoChannels(long connectionId, string[] speaktoChannels) { }

	public static Request<NetSyncSetSessionPropertyResult> SetVoipStreamMode(long connectionId, ulong sessionId, NetSyncVoipStreamMode streamMode) { }

}

