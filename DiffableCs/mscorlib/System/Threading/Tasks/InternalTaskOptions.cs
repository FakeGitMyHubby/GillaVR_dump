namespace System.Threading.Tasks;

[Flags]
internal enum InternalTaskOptions : int
{
	None = null,
	InternalOptionsMask = null,
	ContinuationTask = null,
	PromiseTask = null,
	LazyCancellation = null,
	QueuedByRuntime = null,
	DoNotDispose = null,
}

