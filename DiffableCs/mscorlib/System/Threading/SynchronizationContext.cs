namespace System.Threading;

public class SynchronizationContext
{
	private SynchronizationContextProperties _props; //Field offset: 0x10

	public static SynchronizationContext Current
	{
		 get { } //Length: 60
	}

	internal static SynchronizationContext CurrentExplicit
	{
		 get { } //Length: 4
	}

	internal static SynchronizationContext CurrentNoFlow
	{
		 get { } //Length: 60
	}

	public SynchronizationContext() { }

	public virtual SynchronizationContext CreateCopy() { }

	public static SynchronizationContext get_Current() { }

	internal static SynchronizationContext get_CurrentExplicit() { }

	internal static SynchronizationContext get_CurrentNoFlow() { }

	private static SynchronizationContext GetThreadLocalContext() { }

	public bool IsWaitNotificationRequired() { }

	public virtual void OperationCompleted() { }

	public virtual void OperationStarted() { }

	public virtual void Post(SendOrPostCallback d, object state) { }

	public virtual void Send(SendOrPostCallback d, object state) { }

	public static void SetSynchronizationContext(SynchronizationContext syncContext) { }

	public virtual int Wait(nint[] waitHandles, bool waitAll, int millisecondsTimeout) { }

	protected static int WaitHelper(nint[] waitHandles, bool waitAll, int millisecondsTimeout) { }

}

