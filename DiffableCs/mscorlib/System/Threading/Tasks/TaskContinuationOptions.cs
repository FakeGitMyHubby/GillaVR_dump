namespace System.Threading.Tasks;

[Flags]
public enum TaskContinuationOptions : int
{
	None = null,
	PreferFairness = null,
	LongRunning = null,
	AttachedToParent = null,
	DenyChildAttach = null,
	HideScheduler = null,
	LazyCancellation = null,
	RunContinuationsAsynchronously = null,
	NotOnRanToCompletion = null,
	NotOnFaulted = null,
	NotOnCanceled = null,
	OnlyOnRanToCompletion = null,
	OnlyOnFaulted = null,
	OnlyOnCanceled = null,
	ExecuteSynchronously = null,
}

