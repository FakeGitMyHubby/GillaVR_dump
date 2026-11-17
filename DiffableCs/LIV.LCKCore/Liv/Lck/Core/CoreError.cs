namespace Liv.Lck.Core;

public enum CoreError : int
{
	InternalError = null,
	MissingTrackingId = null,
	InvalidArgument = null,
	UserNotLoggedIn = null,
	FailedToCacheCosmetics = null,
	ServiceUnavailable = null,
	RateLimiterBackoff = null,
	LoginAttemptExpired = null,
	InvalidTrackingId = null,
	StreamingProviderError = null,
}

