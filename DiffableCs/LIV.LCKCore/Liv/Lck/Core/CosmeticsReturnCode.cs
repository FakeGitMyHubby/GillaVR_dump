namespace Liv.Lck.Core;

internal enum CosmeticsReturnCode : uint
{
	Ok = null,
	Panic = null,
	FailedToRetrieveState = null,
	InvalidArgument = null,
	BackendError = null,
	FailedToCacheCosmetics = null,
	FailedToNotifyOnCosmeticAvailable = null,
	MutexLockError = null,
	Unauthorized = null,
}

