namespace System.Threading;

[ComVisible(False)]
[DebuggerDisplay("IsHeld = {IsHeld}")]
[DebuggerTypeProxy(typeof(SystemThreading_SpinLockDebugView))]
public struct SpinLock
{
	[CompilerGenerated]
	private struct <WaitUntilCountOrTimeoutAsync>d__32 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<bool> <>t__builder; //Field offset: 0x8
		public CancellationToken cancellationToken; //Field offset: 0x20
		public TaskNode asyncWaiter; //Field offset: 0x28
		public int millisecondsTimeout; //Field offset: 0x30
		public SemaphoreSlim <>4__this; //Field offset: 0x38
		private CancellationTokenSource <cts>5__2; //Field offset: 0x40
		private object <>7__wrap2; //Field offset: 0x48
		private ConfiguredTaskAwaiter<Task> <>u__1; //Field offset: 0x50
		private ConfiguredTaskAwaiter<bool> <>u__2; //Field offset: 0x60

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private static int MAXIMUM_WAITERS; //Field offset: 0x0
	private int m_owner; //Field offset: 0x0

	public bool IsHeldByCurrentThread
	{
		[ReliabilityContract(3, 2)]
		 get { } //Length: 208
	}

	public bool IsThreadOwnerTrackingEnabled
	{
		[ReliabilityContract(3, 2)]
		 get { } //Length: 28
	}

	private static SpinLock() { }

	public SpinLock(bool enableThreadOwnerTracking) { }

	private void ContinueTryEnter(int millisecondsTimeout, ref bool lockTaken) { }

	private void ContinueTryEnterWithThreadTracking(int millisecondsTimeout, uint startTime, ref bool lockTaken) { }

	private void DecrementWaiters() { }

	public void Enter(ref bool lockTaken) { }

	[ReliabilityContract(3, 2)]
	public void Exit() { }

	[ReliabilityContract(3, 2)]
	public void Exit(bool useMemoryBarrier) { }

	private void ExitSlowPath(bool useMemoryBarrier) { }

	[ReliabilityContract(3, 2)]
	public bool get_IsHeldByCurrentThread() { }

	[ReliabilityContract(3, 2)]
	public bool get_IsThreadOwnerTrackingEnabled() { }

	public void TryEnter(int millisecondsTimeout, ref bool lockTaken) { }

}

