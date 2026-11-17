namespace System.Threading.Tasks;

internal sealed class ThreadPoolTaskScheduler : TaskScheduler
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal void <.cctor>b__8_0(object s) { }

	}

	[CompilerGenerated]
	private sealed class <FilterTasksFromWorkItems>d__6 : T0, T, T0, T, T0
	{
		private int <>1__state; //Field offset: 0x10
		private Task <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		private IEnumerable<IThreadPoolWorkItem> tpwItems; //Field offset: 0x28
		public IEnumerable<IThreadPoolWorkItem> <>3__tpwItems; //Field offset: 0x30
		private IEnumerator<IThreadPoolWorkItem> <>7__wrap1; //Field offset: 0x38

		private Task System.Collections.Generic.IEnumerator<System.Threading.Tasks.Task>.Current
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
		public <FilterTasksFromWorkItems>d__6(int <>1__state) { }

		private void <>m__Finally1() { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<Task> System.Collections.Generic.IEnumerable<System.Threading.Tasks.Task>.GetEnumerator() { }

		[DebuggerHidden]
		private Task System.Collections.Generic.IEnumerator<System.Threading.Tasks.Task>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	private static readonly ParameterizedThreadStart s_longRunningThreadWork; //Field offset: 0x0

	internal override bool RequiresAtomicStartTransition
	{
		 get { } //Length: 8
	}

	private static ThreadPoolTaskScheduler() { }

	internal ThreadPoolTaskScheduler() { }

	[IteratorStateMachine(typeof(<FilterTasksFromWorkItems>d__6))]
	private IEnumerable<Task> FilterTasksFromWorkItems(IEnumerable<IThreadPoolWorkItem> tpwItems) { }

	internal override bool get_RequiresAtomicStartTransition() { }

	protected override IEnumerable<Task> GetScheduledTasks() { }

	internal override void NotifyWorkItemProgress() { }

	protected internal override void QueueTask(Task task) { }

	protected internal override bool TryDequeue(Task task) { }

	protected override bool TryExecuteTaskInline(Task task, bool taskWasPreviouslyQueued) { }

}

