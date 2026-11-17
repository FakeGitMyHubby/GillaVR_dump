namespace Photon.Realtime;

public enum DisconnectCause : int
{
	None = null,
	ExceptionOnConnect = null,
	DnsExceptionOnConnect = null,
	ServerAddressInvalid = null,
	Exception = null,
	ServerTimeout = null,
	ClientTimeout = null,
	DisconnectByServerLogic = null,
	DisconnectByServerReasonUnknown = null,
	InvalidAuthentication = null,
	CustomAuthenticationFailed = null,
	AuthenticationTicketExpired = null,
	MaxCcuReached = null,
	InvalidRegion = null,
	OperationNotAllowedInCurrentState = null,
	DisconnectByClientLogic = null,
	DisconnectByOperationLimit = null,
	DisconnectByDisconnectMessage = null,
	ApplicationQuit = null,
	ClientServiceInactivity = null,
}

