namespace System.Threading.Tasks;

[DebuggerDisplay("Id={Id}")]
[DebuggerTypeProxy(typeof(SystemThreadingTasks_TaskSchedulerDebugView))]
public abstract class TaskScheduler
{
	internal sealed class CompleteOnInvokePromise : T
	{
		private IList<Task> _tasks; //Field offset: 0x58

		public bool InvokeMayRunArbitraryCode
		{
			 get { } //Length: 8
		}

		public CompleteOnInvokePromise(IList<Task> tasks) { }

		public bool get_InvokeMayRunArbitraryCode() { }

		public void Invoke(Task completingTask) { }

	}

	private static readonly TaskScheduler s_defaultTaskScheduler; //Field offset: 0x0
	internal static int s_taskSchedulerIdCounter; //Field offset: 0x8
	private static EventHandler<UnobservedTaskExceptionEventArgs> _unobservedTaskException; //Field offset: 0x10
	private static readonly Lock _unobservedTaskExceptionLockObject; //Field offset: 0x18
	private int m_taskSchedulerId; //Field offset: 0x10

	public static TaskScheduler Current
	{
		 get { } //Length: 160
	}

	public static TaskScheduler Default
	{
		 get { } //Length: 88
	}

	public int Id
	{
		 get { } //Length: 148
	}

	internal static TaskScheduler InternalCurrent
	{
		 get { } //Length: 164
	}

	public virtual int MaximumConcurrencyLevel
	{
		 get { } //Length: 8
	}

	internal virtual bool RequiresAtomicStartTransition
	{
		 get { } //Length: 8
	}

	private static TaskScheduler() { }

	protected TaskScheduler() { }

	public static TaskScheduler FromCurrentSynchronizationContext() { }

	public static TaskScheduler get_Current() { }

	public static TaskScheduler get_Default() { }

	public int get_Id() { }

	internal static TaskScheduler get_InternalCurrent() { }

	public virtual int get_MaximumConcurrencyLevel() { }

	internal virtual bool get_RequiresAtomicStartTransition() { }

	protected abstract IEnumerable<Task> GetScheduledTasks() { }

	internal virtual void NotifyWorkItemProgress() { }

	internal static void PublishUnobservedTaskException(object sender, UnobservedTaskExceptionEventArgs ueea) { }

	protected internal abstract void QueueTask(Task task) { }

	protected internal virtual bool TryDequeue(Task task) { }

	protected bool TryExecuteTask(Task task) { }

	protected abstract bool TryExecuteTaskInline(Task task, bool taskWasPreviouslyQueued) { }

	internal bool TryRunInline(Task task, bool taskWasPreviouslyQueued) { }

}

