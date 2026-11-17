namespace System.Threading.Tasks.Sources;

[Flags]
public enum ValueTaskSourceOnCompletedFlags : int
{
	None = null,
	UseSchedulingContext = null,
	FlowExecutionContext = null,
}

