namespace System.IO;

internal class FileStreamAsyncResult : T
{
	private object state; //Field offset: 0x10
	private bool completed; //Field offset: 0x18
	private ManualResetEvent wh; //Field offset: 0x20
	private AsyncCallback cb; //Field offset: 0x28
	private bool completedSynch; //Field offset: 0x30
	public int Count; //Field offset: 0x34
	public int OriginalCount; //Field offset: 0x38
	public int BytesRead; //Field offset: 0x3C
	private AsyncCallback realcb; //Field offset: 0x40

	public object AsyncState
	{
		 get { } //Length: 8
	}

	public WaitHandle AsyncWaitHandle
	{
		 get { } //Length: 8
	}

	public bool CompletedSynchronously
	{
		 get { } //Length: 8
	}

	public bool IsCompleted
	{
		 get { } //Length: 8
	}

	public FileStreamAsyncResult(AsyncCallback cb, object state) { }

	private static void CBWrapper(IAsyncResult ares) { }

	public object get_AsyncState() { }

	public WaitHandle get_AsyncWaitHandle() { }

	public bool get_CompletedSynchronously() { }

	public bool get_IsCompleted() { }

}

