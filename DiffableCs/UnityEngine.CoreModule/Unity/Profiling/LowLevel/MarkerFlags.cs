namespace Unity.Profiling.LowLevel;

[Flags]
public enum MarkerFlags : ushort
{
	Default = null,
	Script = null,
	ScriptInvoke = null,
	ScriptDeepProfiler = null,
	AvailabilityEditor = null,
	AvailabilityNonDevelopment = null,
	Warning = null,
	Counter = null,
	SampleGPU = null,
	VerbosityDebug = null,
	VerbosityInternal = null,
	VerbosityExternal = null,
	VerbosityAdvanced = null,
}

