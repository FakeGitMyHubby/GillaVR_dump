namespace System.Net;

internal static class TimerThread
{
	internal delegate Callback
	{

		public Callback(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(Timer timer, int timeNoticed, object context, AsyncCallback callback, object object) { }

		public virtual void EndInvoke(IAsyncResult result) { }

		public virtual void Invoke(Timer timer, int timeNoticed, object context) { }

	}

	private class InfiniteTimerQueue : Queue
	{

		internal InfiniteTimerQueue() { }

		internal override Timer CreateTimer(Callback callback, object context) { }

	}

	internal abstract class Queue
	{
		private readonly int m_DurationMilliseconds; //Field offset: 0x10

		internal int Duration
		{
			 get { } //Length: 8
		}

		internal Queue(int durationMilliseconds) { }

		internal Timer CreateTimer() { }

		internal abstract Timer CreateTimer(Callback callback, object context) { }

		internal int get_Duration() { }

	}

	internal abstract class Timer : T4
	{
		private readonly int m_StartTimeMilliseconds; //Field offset: 0x10
		private readonly int m_DurationMilliseconds; //Field offset: 0x14

		internal int Duration
		{
			 get { } //Length: 8
		}

		internal int Expiration
		{
			 get { } //Length: 12
		}

		internal abstract bool HasExpired
		{
			 get { } //Length: 0
		}

		internal int StartTime
		{
			 get { } //Length: 8
		}

		internal int TimeRemaining
		{
			 get { } //Length: 272
		}

		internal Timer(int durationMilliseconds) { }

		internal abstract bool Cancel() { }

		public void Dispose() { }

		internal int get_Duration() { }

		internal int get_Expiration() { }

		internal abstract bool get_HasExpired() { }

		internal int get_StartTime() { }

		internal int get_TimeRemaining() { }

	}

	private class TimerNode : Timer
	{
		private class MemoryChunk
		{
			internal byte[] Buffer; //Field offset: 0x10
			internal int FreeOffset; //Field offset: 0x18
			internal MemoryChunk Next; //Field offset: 0x20

			internal MemoryChunk(int bufferSize) { }

		}

		private TimerState m_TimerState; //Field offset: 0x18
		private Callback m_Callback; //Field offset: 0x20
		private object m_Context; //Field offset: 0x28
		private object m_QueueLock; //Field offset: 0x30
		private TimerNode next; //Field offset: 0x38
		private TimerNode prev; //Field offset: 0x40

		internal override bool HasExpired
		{
			 get { } //Length: 16
		}

		internal TimerNode Next
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		internal TimerNode Prev
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		internal TimerNode(Callback callback, object context, int durationMilliseconds, object queueLock) { }

		internal TimerNode() { }

		internal override bool Cancel() { }

		internal bool Fire() { }

		internal override bool get_HasExpired() { }

		internal TimerNode get_Next() { }

		internal TimerNode get_Prev() { }

		internal void set_Next(TimerNode value) { }

		internal void set_Prev(TimerNode value) { }

	}

	private class TimerQueue : Queue
	{
		private nint m_ThisHandle; //Field offset: 0x18
		private readonly TimerNode m_Timers; //Field offset: 0x20

		internal TimerQueue(int durationMilliseconds) { }

		internal override Timer CreateTimer(Callback callback, object context) { }

		internal bool Fire(out int nextExpiration) { }

	}

	private enum TimerState : int
	{
		Ready = null,
		Fired = null,
		Cancelled = null,
		Sentinel = null,
	}

	private enum TimerThreadState : int
	{
		Idle = null,
		Running = null,
		Stopped = null,
	}

	private const int c_ThreadIdleTimeoutMilliseconds = null; //Field offset: 0x0
	private const int c_CacheScanPerIterations = null; //Field offset: 0x0
	private const int c_TickCountResolution = null; //Field offset: 0x0
	private static LinkedList<WeakReference> s_Queues; //Field offset: 0x0
	private static LinkedList<WeakReference> s_NewQueues; //Field offset: 0x8
	private static int s_ThreadState; //Field offset: 0x10
	private static AutoResetEvent s_ThreadReadyEvent; //Field offset: 0x18
	private static ManualResetEvent s_ThreadShutdownEvent; //Field offset: 0x20
	private static WaitHandle[] s_ThreadEvents; //Field offset: 0x28
	private static int s_CacheScanIteration; //Field offset: 0x30
	private static Hashtable s_QueuesCache; //Field offset: 0x38

	private static TimerThread() { }

	internal static Queue CreateQueue(int durationMilliseconds) { }

	internal static Queue GetOrCreateQueue(int durationMilliseconds) { }

	private static bool IsTickBetween(int start, int end, int comparand) { }

	private static void OnDomainUnload(object sender, EventArgs e) { }

	private static void Prod() { }

	private static void StopTimerThread() { }

	private static void ThreadProc() { }

}

