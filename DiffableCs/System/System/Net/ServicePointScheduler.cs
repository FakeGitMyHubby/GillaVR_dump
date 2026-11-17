namespace System.Net;

internal class ServicePointScheduler
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<object, bool> <>9__4_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <Set>b__4_0(object s) { }

	}

	[CompilerGenerated]
	private struct <RunScheduler>d__32 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public ServicePointScheduler <>4__this; //Field offset: 0x20
		private ValueTuple<ConnectionGroup, WebOperation>[] <operationArray>5__2; //Field offset: 0x28
		private ValueTuple<ConnectionGroup, WebConnection, Task>[] <idleArray>5__3; //Field offset: 0x30
		private List<Task> <taskList>5__4; //Field offset: 0x38
		private Task<bool> <schedulerTask>5__5; //Field offset: 0x40
		private bool <finalCleanup>5__6; //Field offset: 0x48
		private ConfiguredTaskAwaiter<Task> <>u__1; //Field offset: 0x50

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private class AsyncManualResetEvent
	{
		internal class SPKey
		{
			private Uri uri; //Field offset: 0x10
			private Uri proxy; //Field offset: 0x18
			private bool use_connect; //Field offset: 0x20

			public Uri Uri
			{
				 get { } //Length: 8
			}

			public bool UseConnect
			{
				 get { } //Length: 8
			}

			public bool UsesProxy
			{
				 get { } //Length: 96
			}

			public SPKey(Uri uri, Uri proxy, bool use_connect) { }

			public override bool Equals(object obj) { }

			public Uri get_Uri() { }

			public bool get_UseConnect() { }

			public bool get_UsesProxy() { }

			public override int GetHashCode() { }

		}

		private TaskCompletionSource<bool> m_tcs; //Field offset: 0x10

		public AsyncManualResetEvent(bool state) { }

		public void Reset() { }

		public void Set() { }

		public Task WaitAsync() { }

		public Task<bool> WaitAsync(int millisecondTimeout) { }

		public bool WaitOne(int millisecondTimeout) { }

	}

	private class ConnectionGroup
	{
		private static int nextId; //Field offset: 0x0
		[CompilerGenerated]
		private readonly ServicePointScheduler <Scheduler>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private readonly string <Name>k__BackingField; //Field offset: 0x18
		public readonly int ID; //Field offset: 0x20
		private LinkedList<WebConnection> connections; //Field offset: 0x28
		private LinkedList<WebOperation> queue; //Field offset: 0x30

		public bool IsDefault
		{
			 get { } //Length: 12
		}

		public string Name
		{
			[CompilerGenerated]
			 get { } //Length: 8
		}

		public ServicePointScheduler Scheduler
		{
			[CompilerGenerated]
			 get { } //Length: 8
		}

		public ConnectionGroup(ServicePointScheduler scheduler, string name) { }

		public void Cleanup() { }

		public void Close() { }

		public ValueTuple<WebConnection, bool> CreateOrReuseConnection(WebOperation operation, bool force) { }

		public void EnqueueOperation(WebOperation operation) { }

		public WebConnection FindIdleConnection(WebOperation operation) { }

		public bool get_IsDefault() { }

		[CompilerGenerated]
		public string get_Name() { }

		[CompilerGenerated]
		public ServicePointScheduler get_Scheduler() { }

		public WebOperation GetNextOperation() { }

		public bool IsEmpty() { }

		public void RemoveConnection(WebConnection connection) { }

	}

	private static int nextId; //Field offset: 0x0
	[CompilerGenerated]
	private ServicePoint <ServicePoint>k__BackingField; //Field offset: 0x10
	private int running; //Field offset: 0x18
	private int maxIdleTime; //Field offset: 0x1C
	private AsyncManualResetEvent schedulerEvent; //Field offset: 0x20
	private ConnectionGroup defaultGroup; //Field offset: 0x28
	private Dictionary<string, ConnectionGroup> groups; //Field offset: 0x30
	private LinkedList<ValueTuple<ConnectionGroup, WebOperation>> operations; //Field offset: 0x38
	private LinkedList<ValueTuple<ConnectionGroup, WebConnection, Task>> idleConnections; //Field offset: 0x40
	private int currentConnections; //Field offset: 0x48
	private int connectionLimit; //Field offset: 0x4C
	private DateTime idleSince; //Field offset: 0x50
	public readonly int ID; //Field offset: 0x58
	[CompilerGenerated]
	private readonly string <ME>k__BackingField; //Field offset: 0x60

	public int ConnectionLimit
	{
		 get { } //Length: 8
		 set { } //Length: 88
	}

	public int CurrentConnections
	{
		 get { } //Length: 8
	}

	public DateTime IdleSince
	{
		 get { } //Length: 8
	}

	public int MaxIdleTime
	{
		 get { } //Length: 8
		 set { } //Length: 88
	}

	internal string ME
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	private ServicePoint ServicePoint
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public ServicePointScheduler(ServicePoint servicePoint, int connectionLimit, int maxIdleTime) { }

	[CompilerGenerated]
	private Task <Run>b__31_0() { }

	private void Cleanup() { }

	public bool CloseConnectionGroup(string groupName) { }

	private void CloseIdleConnection(ConnectionGroup group, WebConnection connection) { }

	[Conditional("MONO_WEB_DEBUG")]
	private void Debug(string message) { }

	private void FinalCleanup() { }

	public int get_ConnectionLimit() { }

	public int get_CurrentConnections() { }

	public DateTime get_IdleSince() { }

	public int get_MaxIdleTime() { }

	[CompilerGenerated]
	internal string get_ME() { }

	[CompilerGenerated]
	private ServicePoint get_ServicePoint() { }

	private ConnectionGroup GetConnectionGroup(string name) { }

	private void OnConnectionClosed(WebConnection connection) { }

	private void OnConnectionCreated(WebConnection connection) { }

	private bool OperationCompleted(ConnectionGroup group, WebOperation operation) { }

	private void RemoveIdleConnection(WebConnection connection) { }

	private void RemoveOperation(WebOperation operation) { }

	public void Run() { }

	[AsyncStateMachine(typeof(<RunScheduler>d__32))]
	private Task RunScheduler() { }

	private void RunSchedulerIteration() { }

	private bool SchedulerIteration(ConnectionGroup group) { }

	public void SendRequest(WebOperation operation, string groupName) { }

	public void set_ConnectionLimit(int value) { }

	public void set_MaxIdleTime(int value) { }

	[CompilerGenerated]
	private void set_ServicePoint(ServicePoint value) { }

	[AsyncStateMachine(typeof(<WaitAsync>d__46))]
	public static Task<bool> WaitAsync(Task workerTask, int millisecondTimeout) { }

}

