namespace Unity.IO.LowLevel.Unsafe;

[NativeHeader("Runtime/File/AsyncReadManagerMetrics.h")]
public enum ProcessingState : int
{
	Unknown = null,
	InQueue = null,
	Reading = null,
	Completed = null,
	Failed = null,
	Canceled = null,
}

