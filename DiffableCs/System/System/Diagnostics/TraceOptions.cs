namespace System.Diagnostics;

[Flags]
public enum TraceOptions : int
{
	None = null,
	LogicalOperationStack = null,
	DateTime = null,
	Timestamp = null,
	ProcessId = null,
	ThreadId = null,
	Callstack = null,
}

