namespace Oculus.Platform;

[Preserve]
public enum LaunchResult : int
{
	Unknown = null,
	Success = null,
	FailedRoomFull = null,
	FailedGameAlreadyStarted = null,
	FailedRoomNotFound = null,
	FailedUserDeclined = null,
	FailedOtherReason = null,
}

