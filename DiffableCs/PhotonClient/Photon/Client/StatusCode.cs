namespace Photon.Client;

public enum StatusCode : int
{
	Connect = null,
	Disconnect = null,
	Exception = null,
	ExceptionOnConnect = null,
	ServerAddressInvalid = null,
	DnsExceptionOnConnect = null,
	SecurityExceptionOnConnect = null,
	SendError = null,
	ExceptionOnReceive = null,
	TimeoutDisconnect = null,
	DisconnectByServerTimeout = null,
	DisconnectByServerUserLimit = null,
	DisconnectByServerLogic = null,
	DisconnectByServerReasonUnknown = null,
	EncryptionEstablished = null,
	EncryptionFailedToEstablish = null,
}

