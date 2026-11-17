namespace System.Net.WebSockets;

public enum WebSocketError : int
{
	Success = null,
	InvalidMessageType = null,
	Faulted = null,
	NativeError = null,
	NotAWebSocket = null,
	UnsupportedVersion = null,
	UnsupportedProtocol = null,
	HeaderError = null,
	ConnectionClosedPrematurely = null,
	InvalidState = null,
}

