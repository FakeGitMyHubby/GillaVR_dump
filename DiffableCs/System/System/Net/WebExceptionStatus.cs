namespace System.Net;

public enum WebExceptionStatus : int
{
	Success = null,
	NameResolutionFailure = null,
	ConnectFailure = null,
	ReceiveFailure = null,
	SendFailure = null,
	PipelineFailure = null,
	RequestCanceled = null,
	ProtocolError = null,
	ConnectionClosed = null,
	TrustFailure = null,
	SecureChannelFailure = null,
	ServerProtocolViolation = null,
	KeepAliveFailure = null,
	Pending = null,
	Timeout = null,
	ProxyNameResolutionFailure = null,
	UnknownError = null,
	MessageLengthLimitExceeded = null,
	CacheEntryNotFound = null,
	RequestProhibitedByCachePolicy = null,
	RequestProhibitedByProxy = null,
}

