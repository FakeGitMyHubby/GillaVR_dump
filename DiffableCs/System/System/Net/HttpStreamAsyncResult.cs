namespace System.Net;

internal class HttpStreamAsyncResult : T4
{
	private object locker; //Field offset: 0x10
	private ManualResetEvent handle; //Field offset: 0x18
	private bool completed; //Field offset: 0x20
	internal byte[] Buffer; //Field offset: 0x28
	internal int Offset; //Field offset: 0x30
	internal int Count; //Field offset: 0x34
	internal AsyncCallback Callback; //Field offset: 0x38
	internal object State; //Field offset: 0x40
	internal int SynchRead; //Field offset: 0x48
	internal Exception Error; //Field offset: 0x50

	public object AsyncState
	{
		 get { } //Length: 8
	}

	public WaitHandle AsyncWaitHandle
	{
		 get { } //Length: 364
	}

	public bool CompletedSynchronously
	{
		 get { } //Length: 20
	}

	public bool IsCompleted
	{
		 get { } //Length: 240
	}

	public HttpStreamAsyncResult() { }

	public void Complete(Exception e) { }

	public void Complete() { }

	public object get_AsyncState() { }

	public WaitHandle get_AsyncWaitHandle() { }

	public bool get_CompletedSynchronously() { }

	public bool get_IsCompleted() { }

}

