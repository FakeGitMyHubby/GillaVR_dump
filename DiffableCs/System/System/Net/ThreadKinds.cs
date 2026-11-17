namespace System.Net;

[Flags]
internal enum ThreadKinds : int
{
	Unknown = null,
	User = null,
	System = null,
	Sync = null,
	Async = null,
	Timer = null,
	CompletionPort = null,
	Worker = null,
	Finalization = null,
	Other = null,
	OwnerMask = null,
	SyncMask = null,
	SourceMask = null,
	SafeSources = null,
	ThreadPool = null,
}

