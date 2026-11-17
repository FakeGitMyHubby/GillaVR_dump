namespace System.Threading.Tasks;

internal class AwaitTaskContinuation : TaskContinuation, T
{
	private static ContextCallback s_invokeActionCallback; //Field offset: 0x0
	private readonly ExecutionContext m_capturedContext; //Field offset: 0x10
	protected readonly Action m_action; //Field offset: 0x18

	internal static bool IsValidLocationForInlining
	{
		 get { } //Length: 292
	}

	internal AwaitTaskContinuation(Action action, bool flowExecutionContext) { }

	protected Task CreateTask(Action<object> action, object state, TaskScheduler scheduler) { }

	internal static bool get_IsValidLocationForInlining() { }

	protected static ContextCallback GetInvokeActionCallback() { }

	private static void InvokeAction(object state) { }

	public void MarkAborted(ThreadAbortException e) { }

	internal override void Run(Task ignored, bool canInlineContinuationTask) { }

	protected void RunCallback(ContextCallback callback, object state, ref Task currentTask) { }

	internal static void RunOrScheduleAction(Action action, bool allowInlining, ref Task currentTask) { }

	private void System.Threading.IThreadPoolWorkItem.ExecuteWorkItem() { }

	protected static void ThrowAsyncIfNecessary(Exception exc) { }

	internal static void UnsafeScheduleAction(Action action) { }

}

