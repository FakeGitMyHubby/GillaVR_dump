namespace System.Threading;

internal sealed class ThreadPoolWorkQueue
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static CreateValueCallback<object, OSSpecificSynchronizationContext> <>9__3_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal OSSpecificSynchronizationContext <Get>b__3_0(object _osContext) { }

	}

	internal class SparseArray`1
	{
		private T[] m_array; //Field offset: 0x0

		internal T[] Current
		{
			 get { } //Length: 24
		}

		internal SparseArray`1(int initialSize) { }

		internal int Add(T e) { }

		internal T[] get_Current() { }

		internal void Remove(T e) { }

	}

	internal class WorkStealingQueue
	{
		internal IThreadPoolWorkItem[] m_array; //Field offset: 0x10
		private int m_mask; //Field offset: 0x18
		private int m_headIndex; //Field offset: 0x1C
		private int m_tailIndex; //Field offset: 0x20
		private SpinLock m_foreignLock; //Field offset: 0x24

		public WorkStealingQueue() { }

		public bool LocalFindAndPop(IThreadPoolWorkItem obj) { }

		public bool LocalPop(out IThreadPoolWorkItem obj) { }

		public void LocalPush(IThreadPoolWorkItem obj) { }

		public bool TrySteal(out IThreadPoolWorkItem obj, ref bool missedSteal) { }

		private bool TrySteal(out IThreadPoolWorkItem obj, ref bool missedSteal, int millisecondsTimeout) { }

	}

	internal static SparseArray<WorkStealingQueue> allThreadQueues; //Field offset: 0x0
	internal QueueSegment queueHead; //Field offset: 0x10
	internal QueueSegment queueTail; //Field offset: 0x18
	private int numOutstandingThreadRequests; //Field offset: 0x20

	private static ThreadPoolWorkQueue() { }

	public ThreadPoolWorkQueue() { }

	public void Dequeue(ThreadPoolWorkQueueThreadLocals tl, out IThreadPoolWorkItem callback, out bool missedSteal) { }

	internal static bool Dispatch() { }

	public void Enqueue(IThreadPoolWorkItem callback, bool forceGlobal) { }

	public ThreadPoolWorkQueueThreadLocals EnsureCurrentThreadHasQueue() { }

	internal void EnsureThreadRequested() { }

	internal bool LocalFindAndPop(IThreadPoolWorkItem callback) { }

	internal void MarkThreadRequestSatisfied() { }

}

