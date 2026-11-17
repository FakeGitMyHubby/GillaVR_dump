namespace Liv.Lck.Core;

internal enum TelemetryReturnCode : uint
{
	Ok = null,
	Panic = null,
	FailedToClearContext = null,
	FailedToSetContext = null,
	FailedToRetrieveState = null,
	FailedToDeserializeContext = null,
	InvalidArgument = null,
}

