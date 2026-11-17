namespace Unity.Profiling;

[Flags]
public enum ProfilerRecorderOptions : int
{
	None = null,
	StartImmediately = null,
	KeepAliveDuringDomainReload = null,
	CollectOnlyOnCurrentThread = null,
	WrapAroundWhenCapacityReached = null,
	SumAllSamplesInFrame = null,
	GpuRecorder = null,
	Default = null,
}

