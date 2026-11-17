namespace Photon.Client;

public enum ConnectionStateValue : byte
{
	Disconnected = null,
	Connecting = null,
	ConnectingHandleVerifyConnect = null,
	Connected = null,
	Disconnecting = null,
	AcknowledgingDisconnect = null,
	Zombie = null,
}

