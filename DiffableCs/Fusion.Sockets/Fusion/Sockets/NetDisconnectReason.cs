namespace Fusion.Sockets;

public enum NetDisconnectReason : byte
{
	Unknown = null,
	Timeout = null,
	Requested = null,
	SequenceOutOfBounds = null,
	SendWindowFull = null,
	ByRemote = null,
	ProtocolError = null,
}

