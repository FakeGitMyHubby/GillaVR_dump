namespace Liv.Lck.Core.FFI;

internal enum ReturnCode : uint
{
	Ok = null,
	Error = null,
	Panic = null,
	InvalidArgument = null,
	BackendUnavailable = null,
	Uninitialized = null,
	BackendDataParsingError = null,
	BackendClientError = null,
	UserNotLoggedIn = null,
	NullPointer = null,
	LoginAttemptExpired = null,
	Fatal = null,
	RateLimiterBackoff = null,
	InvalidTrackingId = null,
	StreamingProviderError = null,
	TrackingIdNotVerified = null,
}

