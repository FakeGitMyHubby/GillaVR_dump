namespace System.Net;

internal class ListenerAsyncResult : T4
{
	private static WaitCallback InvokeCB; //Field offset: 0x0
	private ManualResetEvent handle; //Field offset: 0x10
	private bool synch; //Field offset: 0x18
	private bool completed; //Field offset: 0x19
	private AsyncCallback cb; //Field offset: 0x20
	private object state; //Field offset: 0x28
	private Exception exception; //Field offset: 0x30
	private HttpListenerContext context; //Field offset: 0x38
	private object locker; //Field offset: 0x40
	private ListenerAsyncResult forward; //Field offset: 0x48
	internal bool EndCalled; //Field offset: 0x50
	internal bool InGet; //Field offset: 0x51

	public object AsyncState
	{
		 get { } //Length: 20
	}

	public WaitHandle AsyncWaitHandle
	{
		 get { } //Length: 376
	}

	public bool CompletedSynchronously
	{
		 get { } //Length: 20
	}

	public bool IsCompleted
	{
		 get { } //Length: 264
	}

	private static ListenerAsyncResult() { }

	public ListenerAsyncResult(AsyncCallback cb, object state) { }

	internal void Complete(Exception exc) { }

	internal void Complete(HttpListenerContext context) { }

	internal void Complete(HttpListenerContext context, bool synch) { }

	public object get_AsyncState() { }

	public WaitHandle get_AsyncWaitHandle() { }

	public bool get_CompletedSynchronously() { }

	public bool get_IsCompleted() { }

	internal HttpListenerContext GetContext() { }

	private static void InvokeCallback(object o) { }

}

