namespace Fusion;

public enum ShutdownReason : int
{
	Ok = null,
	Error = null,
	IncompatibleConfiguration = null,
	ServerInRoom = null,
	DisconnectedByPluginLogic = null,
	GameClosed = null,
	GameNotFound = null,
	MaxCcuReached = null,
	InvalidRegion = null,
	GameIdAlreadyExists = null,
	GameIsFull = null,
	InvalidAuthentication = null,
	CustomAuthenticationFailed = null,
	AuthenticationTicketExpired = null,
	PhotonCloudTimeout = null,
	AlreadyRunning = null,
	InvalidArguments = null,
	HostMigration = null,
	ConnectionTimeout = null,
	ConnectionRefused = null,
	OperationTimeout = null,
	OperationCanceled = null,
}

