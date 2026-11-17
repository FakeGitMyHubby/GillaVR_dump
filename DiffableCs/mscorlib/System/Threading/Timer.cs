namespace System.Threading;

[ComVisible(True)]
public sealed class Timer : MarshalByRefObject, T
{
	[CompilerGenerated]
	private sealed class <EnumerateQueuedWorkItems>d__23 : T, T, T, T, T
	{
		private int <>1__state; //Field offset: 0x10
		private IThreadPoolWorkItem <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private WorkStealingQueue[] wsQueues; //Field offset: 0x28
		public WorkStealingQueue[] <>3__wsQueues; //Field offset: 0x30
		private QueueSegment globalQueueTail; //Field offset: 0x38
		public QueueSegment <>3__globalQueueTail; //Field offset: 0x40
		private WorkStealingQueue[] <>7__wrap1; //Field offset: 0x48
		private int <>7__wrap2; //Field offset: 0x50
		private IThreadPoolWorkItem[] <items>5__4; //Field offset: 0x58
		private int <i>5__5; //Field offset: 0x60
		private QueueSegment <segment>5__6; //Field offset: 0x68

		private IThreadPoolWorkItem System.Collections.Generic.IEnumerator<System.Threading.IThreadPoolWorkItem>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		[DebuggerHidden]
		public <EnumerateQueuedWorkItems>d__23(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<IThreadPoolWorkItem> System.Collections.Generic.IEnumerable<System.Threading.IThreadPoolWorkItem>.GetEnumerator() { }

		[DebuggerHidden]
		private IThreadPoolWorkItem System.Collections.Generic.IEnumerator<System.Threading.IThreadPoolWorkItem>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	private struct TimerComparer : T, T
	{

		public int Compare(Timer tx, Timer ty) { }

		private int System.Collections.IComparer.Compare(object x, object y) { }

	}

	private TimerCallback callback; //Field offset: 0x18
	private object state; //Field offset: 0x20
	private long due_time_ms; //Field offset: 0x28
	private long period_ms; //Field offset: 0x30
	private long next_run; //Field offset: 0x38
	private bool disposed; //Field offset: 0x40
	private bool is_dead; //Field offset: 0x41
	private bool is_added; //Field offset: 0x42

	private static Scheduler scheduler
	{
		 get { } //Length: 136
	}

	public Timer(TimerCallback callback, object state, int dueTime, int period) { }

	public Timer(TimerCallback callback, object state, TimeSpan dueTime, TimeSpan period) { }

	public bool Change(int dueTime, int period) { }

	public bool Change(TimeSpan dueTime, TimeSpan period) { }

	private bool Change(long dueTime, long period, bool first) { }

	public void Dispose() { }

	private static Scheduler get_scheduler() { }

	private static long GetTimeMonotonic() { }

	private void Init(TimerCallback callback, object state, long dueTime, long period) { }

	internal void KeepRootedWhileScheduled() { }

}

