namespace System.Threading;

[ComVisible(True)]
public abstract class WaitHandle : MarshalByRefObject, T
{
	public const int WaitTimeout = null; //Field offset: 0x0
	private const int MAX_WAITHANDLES = null; //Field offset: 0x0
	private const int WAIT_OBJECT_0 = null; //Field offset: 0x0
	private const int WAIT_ABANDONED = null; //Field offset: 0x0
	private const int WAIT_FAILED = null; //Field offset: 0x0
	private const int ERROR_TOO_MANY_POSTS = null; //Field offset: 0x0
	private const int ERROR_NOT_OWNED_BY_CALLER = null; //Field offset: 0x0
	protected static readonly nint InvalidHandle; //Field offset: 0x0
	internal const int MaxWaitHandles = null; //Field offset: 0x0
	private nint waitHandle; //Field offset: 0x18
	internal SafeWaitHandle safeWaitHandle; //Field offset: 0x20
	internal bool hasThreadAffinity; //Field offset: 0x28

	[Obsolete("Use the SafeWaitHandle property instead.")]
	public virtual nint Handle
	{
		 get { } //Length: 128
		 set { } //Length: 248
	}

	public SafeWaitHandle SafeWaitHandle
	{
		[ReliabilityContract(3, 1)]
		 get { } //Length: 184
	}

	private static WaitHandle() { }

	protected WaitHandle() { }

	public virtual void Close() { }

	public void Dispose() { }

	protected virtual void Dispose(bool explicitDisposing) { }

	public virtual nint get_Handle() { }

	[ReliabilityContract(3, 1)]
	public SafeWaitHandle get_SafeWaitHandle() { }

	private void Init() { }

	internal static bool InternalWaitOne(SafeHandle waitableSafeHandle, long millisecondsTimeout, bool hasThreadAffinity, bool exitContext) { }

	public virtual void set_Handle(nint value) { }

	internal void SetHandleInternal(SafeWaitHandle handle) { }

	private static void ThrowAbandonedMutexException() { }

	private static void ThrowAbandonedMutexException(int location, WaitHandle handle) { }

	internal static int Wait_internal(nint* handles, int numHandles, bool waitAll, int ms) { }

	[ReliabilityContract(3, 1)]
	public static int WaitAny(WaitHandle[] waitHandles, TimeSpan timeout, bool exitContext) { }

	[ReliabilityContract(3, 1)]
	public static int WaitAny(WaitHandle[] waitHandles, int millisecondsTimeout, bool exitContext) { }

	private static int WaitMultiple(WaitHandle[] waitHandles, int millisecondsTimeout, bool exitContext, bool WaitAll) { }

	private bool WaitOne(long timeout, bool exitContext) { }

	public virtual bool WaitOne() { }

	public virtual bool WaitOne(int millisecondsTimeout, bool exitContext) { }

	public virtual bool WaitOne(int millisecondsTimeout) { }

	private static int WaitOneNative(SafeHandle waitableSafeHandle, uint millisecondsTimeout, bool hasThreadAffinity, bool exitContext) { }

}

