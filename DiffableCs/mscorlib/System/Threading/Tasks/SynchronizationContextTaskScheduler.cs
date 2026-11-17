namespace System.Threading.Tasks;

internal sealed class SynchronizationContextTaskScheduler : TaskScheduler
{
	internal sealed class SystemThreadingTasks_TaskSchedulerDebugView
	{

	}

	private static readonly SendOrPostCallback s_postCallback; //Field offset: 0x0
	private SynchronizationContext m_synchronizationContext; //Field offset: 0x18

	public override int MaximumConcurrencyLevel
	{
		 get { } //Length: 8
	}

	private static SynchronizationContextTaskScheduler() { }

	internal SynchronizationContextTaskScheduler() { }

	public override int get_MaximumConcurrencyLevel() { }

	protected override IEnumerable<Task> GetScheduledTasks() { }

	protected internal override void QueueTask(Task task) { }

	protected override bool TryExecuteTaskInline(Task task, bool taskWasPreviouslyQueued) { }

}

