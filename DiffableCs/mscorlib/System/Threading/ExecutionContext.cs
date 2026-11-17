namespace System.Threading;

public sealed class ExecutionContext : T, TSource
{
	private class FinalizationHelper
	{
		internal LinkedSlotVolatile<T>[] SlotArray; //Field offset: 0x0
		private bool m_trackAllValues; //Field offset: 0x0

		internal FinalizationHelper(LinkedSlotVolatile<T>[] slotArray, bool trackAllValues) { }

		protected override void Finalize() { }

	}

	private enum Flags : int
	{
		None = null,
		IsNewCapture = null,
		IsFlowSuppressed = null,
		IsPreAllocatedDefault = null,
	}

	internal struct Reader
	{
		private ExecutionContext m_ec; //Field offset: 0x0

		public bool IsFlowSuppressed
		{
			 get { } //Length: 28
		}

		public bool IsNull
		{
			 get { } //Length: 16
		}

		public Reader LogicalCallContext
		{
			 get { } //Length: 52
		}

		public SynchronizationContext SynchronizationContext
		{
			 get { } //Length: 24
		}

		public SynchronizationContext SynchronizationContextNoFlow
		{
			 get { } //Length: 24
		}

		public Reader(ExecutionContext ec) { }

		public ExecutionContext DangerousGetRawExecutionContext() { }

		public bool get_IsFlowSuppressed() { }

		public bool get_IsNull() { }

		public Reader get_LogicalCallContext() { }

		public SynchronizationContext get_SynchronizationContext() { }

		public SynchronizationContext get_SynchronizationContextNoFlow() { }

		public object GetLocalValue(IAsyncLocal local) { }

		public bool HasSameLocalValues(ExecutionContext other) { }

		public bool IsDefaultFTContext(bool ignoreSyncCtx) { }

	}

	private static readonly ExecutionContext s_dummyDefaultEC; //Field offset: 0x0
	internal static readonly ExecutionContext Default; //Field offset: 0x8
	private SynchronizationContext _syncContext; //Field offset: 0x10
	private SynchronizationContext _syncContextNoFlow; //Field offset: 0x18
	private LogicalCallContext _logicalCallContext; //Field offset: 0x20
	private IllogicalCallContext _illogicalCallContext; //Field offset: 0x28
	private Flags _flags; //Field offset: 0x30
	private Dictionary<IAsyncLocal, object> _localValues; //Field offset: 0x38
	private List<IAsyncLocal> _localChangeNotifications; //Field offset: 0x40

	internal IllogicalCallContext IllogicalCallContext
	{
		 get { } //Length: 112
		 set { } //Length: 8
	}

	internal bool isFlowSuppressed
	{
		 get { } //Length: 12
		 set { } //Length: 32
	}

	internal bool isNewCapture
	{
		 get { } //Length: 20
		 set { } //Length: 16
	}

	internal bool IsPreAllocatedDefault
	{
		 get { } //Length: 12
	}

	internal LogicalCallContext LogicalCallContext
	{
		 get { } //Length: 112
		 set { } //Length: 8
	}

	internal SynchronizationContext SynchronizationContext
	{
		[ReliabilityContract(3, 2)]
		 get { } //Length: 8
		[ReliabilityContract(3, 2)]
		 set { } //Length: 8
	}

	internal SynchronizationContext SynchronizationContextNoFlow
	{
		[ReliabilityContract(3, 2)]
		 get { } //Length: 8
		[ReliabilityContract(3, 2)]
		 set { } //Length: 8
	}

	private static ExecutionContext() { }

	private ExecutionContext(SerializationInfo info, StreamingContext context) { }

	[ReliabilityContract(3, 2)]
	internal ExecutionContext() { }

	[ReliabilityContract(3, 2)]
	internal ExecutionContext(bool isPreAllocatedDefault) { }

	internal static ExecutionContext Capture(ref StackCrawlMark stackMark, CaptureOptions options) { }

	public static ExecutionContext Capture() { }

	public ExecutionContext CreateCopy() { }

	internal ExecutionContext CreateMutableCopy() { }

	public void Dispose() { }

	private static void EstablishCopyOnWriteScope(Thread currentThread, bool knownNullWindowsIdentity, ref ExecutionContextSwitcher ecsw) { }

	internal static void EstablishCopyOnWriteScope(ref ExecutionContextSwitcher ecsw) { }

	[FriendAccessAllowed]
	internal static ExecutionContext FastCapture() { }

	internal IllogicalCallContext get_IllogicalCallContext() { }

	internal bool get_isFlowSuppressed() { }

	internal bool get_isNewCapture() { }

	internal bool get_IsPreAllocatedDefault() { }

	internal LogicalCallContext get_LogicalCallContext() { }

	[ReliabilityContract(3, 2)]
	internal SynchronizationContext get_SynchronizationContext() { }

	[ReliabilityContract(3, 2)]
	internal SynchronizationContext get_SynchronizationContextNoFlow() { }

	internal static object GetLocalValue(IAsyncLocal local) { }

	public void GetObjectData(SerializationInfo info, StreamingContext context) { }

	internal bool IsDefaultFTContext(bool ignoreSyncCtx) { }

	public static bool IsFlowSuppressed() { }

	[HandleProcessCorruptedStateExceptions]
	internal static void OnAsyncLocalContextChanged(ExecutionContext previous, ExecutionContext current) { }

	public static void Run(ExecutionContext executionContext, ContextCallback callback, object state) { }

	[FriendAccessAllowed]
	internal static void Run(ExecutionContext executionContext, ContextCallback callback, object state, bool preserveSyncCtx) { }

	internal static void RunInternal(ExecutionContext executionContext, ContextCallback callback, object state) { }

	[HandleProcessCorruptedStateExceptions]
	internal static void RunInternal(ExecutionContext executionContext, ContextCallback callback, object state, bool preserveSyncCtx) { }

	internal void set_IllogicalCallContext(IllogicalCallContext value) { }

	internal void set_isFlowSuppressed(bool value) { }

	internal void set_isNewCapture(bool value) { }

	internal void set_LogicalCallContext(LogicalCallContext value) { }

	[ReliabilityContract(3, 2)]
	internal void set_SynchronizationContext(SynchronizationContext value) { }

	[ReliabilityContract(3, 2)]
	internal void set_SynchronizationContextNoFlow(SynchronizationContext value) { }

	[HandleProcessCorruptedStateExceptions]
	internal static ExecutionContextSwitcher SetExecutionContext(ExecutionContext executionContext, bool preserveSyncCtx) { }

	internal static void SetLocalValue(IAsyncLocal local, object newValue, bool needChangeNotifications) { }

}

