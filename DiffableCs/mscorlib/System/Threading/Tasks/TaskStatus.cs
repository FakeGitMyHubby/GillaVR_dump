namespace System.Threading.Tasks;

public enum TaskStatus : int
{
	Created = null,
	WaitingForActivation = null,
	WaitingToRun = null,
	Running = null,
	WaitingForChildrenToComplete = null,
	RanToCompletion = null,
	Canceled = null,
	Faulted = null,
}

