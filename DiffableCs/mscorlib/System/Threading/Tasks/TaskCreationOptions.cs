namespace System.Threading.Tasks;

[Flags]
public enum TaskCreationOptions : int
{
	None = null,
	PreferFairness = null,
	LongRunning = null,
	AttachedToParent = null,
	DenyChildAttach = null,
	HideScheduler = null,
	RunContinuationsAsynchronously = null,
}

