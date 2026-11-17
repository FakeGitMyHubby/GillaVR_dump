namespace System.Threading;

[ComVisible(False)]
[DebuggerDisplay("Current Count = {m_currentCount}")]
public class SemaphoreSlim : T
{
	private sealed class TaskNode : T
	{
		internal TaskNode Prev; //Field offset: 0x58
		internal TaskNode Next; //Field offset: 0x60

		internal TaskNode() { }

		private void System.Threading.IThreadPoolWorkItem.ExecuteWorkItem() { }

		private void System.Threading.IThreadPoolWorkItem.MarkAborted(ThreadAbortException tae) { }

	}

	internal sealed class WithSyncContext : CancellationCallbackInfo
	{
		internal readonly SynchronizationContext TargetSyncContext; //Field offset: 0x30

		internal WithSyncContext(Action<object> callback, object stateForCallback, ExecutionContext targetExecutionContext, CancellationTokenSource cancellationTokenSource, SynchronizationContext targetSyncContext) { }

	}

	private static readonly Task<bool> s_trueTask; //Field offset: 0x0
	private static readonly Task<bool> s_falseTask; //Field offset: 0x8
	private static Action<object> s_cancellationTokenCanceledEventHandler; //Field offset: 0x10
	private int m_currentCount; //Field offset: 0x10
	private readonly int m_maxCount; //Field offset: 0x14
	private int m_waitCount; //Field offset: 0x18
	private object m_lockObj; //Field offset: 0x20
	private ManualResetEvent m_waitHandle; //Field offset: 0x28
	private TaskNode m_asyncHead; //Field offset: 0x30
	private TaskNode m_asyncTail; //Field offset: 0x38

	private static SemaphoreSlim() { }

	public SemaphoreSlim(int initialCount, int maxCount) { }

	private static void CancellationTokenCanceledEventHandler(object obj) { }

	private void CheckDispose() { }

	private TaskNode CreateAndAddAsyncWaiter() { }

	protected virtual void Dispose(bool disposing) { }

	public void Dispose() { }

	private static string GetResourceString(string str) { }

	private static void QueueWaiterTask(TaskNode waiterTask) { }

	public int Release() { }

	public int Release(int releaseCount) { }

	private bool RemoveAsyncWaiter(TaskNode task) { }

	public bool Wait(int millisecondsTimeout) { }

	public bool Wait(int millisecondsTimeout, CancellationToken cancellationToken) { }

	public void Wait() { }

	public Task<bool> WaitAsync(int millisecondsTimeout, CancellationToken cancellationToken) { }

	public Task WaitAsync() { }

	private bool WaitUntilCountOrTimeout(int millisecondsTimeout, uint startTime, CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<WaitUntilCountOrTimeoutAsync>d__32))]
	private Task<bool> WaitUntilCountOrTimeoutAsync(TaskNode asyncWaiter, int millisecondsTimeout, CancellationToken cancellationToken) { }

}

