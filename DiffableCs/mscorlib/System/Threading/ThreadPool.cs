namespace System.Threading;

public static class ThreadPool
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass17_0`1
	{
		public Action<TState> callBack; //Field offset: 0x0

		public <>c__DisplayClass17_0`1() { }

		internal void <QueueUserWorkItem>b__0(object x) { }

	}

	internal class QueueSegment
	{
		internal readonly IThreadPoolWorkItem[] nodes; //Field offset: 0x10
		private int indexes; //Field offset: 0x18
		public QueueSegment Next; //Field offset: 0x20

		[ReliabilityContract(3, 1)]
		public QueueSegment() { }

		private bool CompareExchangeIndexes(ref int prevUpper, int newUpper, ref int prevLower, int newLower) { }

		private void GetIndexes(out int upper, out int lower) { }

		public bool IsUsedUp() { }

		public bool TryDequeue(out IThreadPoolWorkItem node) { }

		public bool TryEnqueue(IThreadPoolWorkItem node) { }

	}


	internal static bool IsThreadPoolThread
	{
		 get { } //Length: 32
	}

	private static void EnsureVMInitialized() { }

	[IteratorStateMachine(typeof(<EnumerateQueuedWorkItems>d__23))]
	internal static IEnumerable<IThreadPoolWorkItem> EnumerateQueuedWorkItems(WorkStealingQueue[] wsQueues, QueueSegment globalQueueTail) { }

	internal static bool get_IsThreadPoolThread() { }

	public static void GetAvailableThreads(out int workerThreads, out int completionPortThreads) { }

	private static void GetAvailableThreadsNative(out int workerThreads, out int completionPortThreads) { }

	internal static IEnumerable<IThreadPoolWorkItem> GetQueuedWorkItems() { }

	private static void InitializeVMTp(ref bool enableWorkerTracking) { }

	internal static bool NotifyWorkItemComplete() { }

	internal static void NotifyWorkItemProgress() { }

	internal static void NotifyWorkItemProgressNative() { }

	internal static void NotifyWorkItemQueued() { }

	public static bool QueueUserWorkItem(WaitCallback callBack, object state) { }

	public static bool QueueUserWorkItem(WaitCallback callBack) { }

	public static bool QueueUserWorkItem(Action<TState> callBack, TState state, bool preferLocal) { }

	private static bool QueueUserWorkItemHelper(WaitCallback callBack, object state, ref StackCrawlMark stackMark, bool compressStack, bool forceGlobal = null) { }

	private static RegisteredWaitHandle RegisterWaitForSingleObject(WaitHandle waitObject, WaitOrTimerCallback callBack, object state, uint millisecondsTimeOutInterval, bool executeOnlyOnce, ref StackCrawlMark stackMark, bool compressStack) { }

	public static RegisteredWaitHandle RegisterWaitForSingleObject(WaitHandle waitObject, WaitOrTimerCallback callBack, object state, TimeSpan timeout, bool executeOnlyOnce) { }

	internal static void ReportThreadStatus(bool isWorking) { }

	internal static bool RequestWorkerThread() { }

	internal static bool TryPopCustomWorkItem(IThreadPoolWorkItem workItem) { }

	internal static void UnsafeQueueCustomWorkItem(IThreadPoolWorkItem workItem, bool forceGlobal) { }

	public static bool UnsafeQueueUserWorkItem(WaitCallback callBack, object state) { }

}

