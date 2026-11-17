namespace Photon.Realtime;

public enum ClientState : int
{
	PeerCreated = null,
	Authenticating = null,
	Authenticated = null,
	JoiningLobby = null,
	JoinedLobby = null,
	DisconnectingFromMasterServer = null,
	ConnectingToGameServer = null,
	ConnectedToGameServer = null,
	Joining = null,
	Joined = null,
	Leaving = null,
	DisconnectingFromGameServer = null,
	ConnectingToMasterServer = null,
	Disconnecting = null,
	Disconnected = null,
	ConnectedToMasterServer = null,
	ConnectingToNameServer = null,
	ConnectedToNameServer = null,
	DisconnectingFromNameServer = null,
	ConnectWithFallbackProtocol = null,
}

