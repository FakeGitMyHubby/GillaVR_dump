namespace Oculus.Platform;

public static class Parties
{

	public static Request<PartyID> Create() { }

	public static Request<PartyID> GatherInApplication(ulong partyId, ulong appId) { }

	public static Request<Party> Get(ulong partyId) { }

	public static Request<Party> GetCurrentForUser(ulong userId) { }

	public static Request<PartyID> Invite(ulong partyId, ulong userId) { }

	public static Request<PartyID> Join(ulong partyId) { }

	public static Request Leave(ulong partyId) { }

	public static Request<int> PluginGetSharedMemHandle() { }

	public static Request<VoipMuteState> PluginGetVoipMicrophoneMuted() { }

	public static Request<bool> PluginGetVoipPassthrough() { }

	public static Request<SystemVoipStatus> PluginGetVoipStatus() { }

	public static void SetPartyUpdateNotificationCallback(Callback<PartyUpdateNotification> callback) { }

}

