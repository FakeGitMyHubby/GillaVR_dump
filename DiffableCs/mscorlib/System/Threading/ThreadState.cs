namespace System.Threading;

[Flags]
public enum ThreadState : int
{
	Running = null,
	StopRequested = null,
	SuspendRequested = null,
	Background = null,
	Unstarted = null,
	Stopped = null,
	WaitSleepJoin = null,
	Suspended = null,
	AbortRequested = null,
	Aborted = null,
}

