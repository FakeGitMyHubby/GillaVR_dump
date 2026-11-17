namespace System;

internal abstract class IOAsyncResult : T
{
	private AsyncCallback async_callback; //Field offset: 0x10
	private object async_state; //Field offset: 0x18
	private ManualResetEvent wait_handle; //Field offset: 0x20
	private bool completed_synchronously; //Field offset: 0x28
	private bool completed; //Field offset: 0x29

	public AsyncCallback AsyncCallback
	{
		 get { } //Length: 8
	}

	public object AsyncState
	{
		 get { } //Length: 8
	}

	public WaitHandle AsyncWaitHandle
	{
		 get { } //Length: 344
	}

	public bool CompletedSynchronously
	{
		 get { } //Length: 8
		protected set { } //Length: 8
	}

	public bool IsCompleted
	{
		 get { } //Length: 8
		protected set { } //Length: 252
	}

	protected IOAsyncResult() { }

	protected IOAsyncResult(AsyncCallback async_callback, object async_state) { }

	internal abstract void CompleteDisposed() { }

	public AsyncCallback get_AsyncCallback() { }

	public object get_AsyncState() { }

	public WaitHandle get_AsyncWaitHandle() { }

	public bool get_CompletedSynchronously() { }

	public bool get_IsCompleted() { }

	protected void Init(AsyncCallback async_callback, object async_state) { }

	protected void set_CompletedSynchronously(bool value) { }

	protected void set_IsCompleted(bool value) { }

}

