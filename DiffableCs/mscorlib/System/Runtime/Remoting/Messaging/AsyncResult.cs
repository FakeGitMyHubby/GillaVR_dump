namespace System.Runtime.Remoting.Messaging;

public class AsyncResult : T, IDictionary<TKey, TItem>, T
{
	private object async_state; //Field offset: 0x10
	private WaitHandle handle; //Field offset: 0x18
	private object async_delegate; //Field offset: 0x20
	private nint data; //Field offset: 0x28
	private object object_data; //Field offset: 0x30
	private bool sync_completed; //Field offset: 0x38
	private bool completed; //Field offset: 0x39
	private bool endinvoke_called; //Field offset: 0x3A
	private object async_callback; //Field offset: 0x40
	private ExecutionContext current; //Field offset: 0x48
	private ExecutionContext original; //Field offset: 0x50
	private long add_time; //Field offset: 0x58
	private MonoMethodMessage call_message; //Field offset: 0x60
	private IMessageCtrl message_ctrl; //Field offset: 0x68
	private IMessage reply_message; //Field offset: 0x70
	private WaitCallback orig_cb; //Field offset: 0x78

	public virtual object AsyncDelegate
	{
		 get { } //Length: 8
	}

	public virtual object AsyncState
	{
		 get { } //Length: 8
	}

	public virtual WaitHandle AsyncWaitHandle
	{
		 get { } //Length: 344
	}

	internal MonoMethodMessage CallMessage
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public virtual bool CompletedSynchronously
	{
		 get { } //Length: 8
	}

	public bool EndInvokeCalled
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public virtual bool IsCompleted
	{
		 get { } //Length: 8
	}

	public IMessageSink NextSink
	{
		 get { } //Length: 8
	}

	internal AsyncResult() { }

	public virtual IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink) { }

	internal IMessage EndInvoke() { }

	public virtual object get_AsyncDelegate() { }

	public virtual object get_AsyncState() { }

	public virtual WaitHandle get_AsyncWaitHandle() { }

	internal MonoMethodMessage get_CallMessage() { }

	public virtual bool get_CompletedSynchronously() { }

	public bool get_EndInvokeCalled() { }

	public virtual bool get_IsCompleted() { }

	public IMessageSink get_NextSink() { }

	public virtual IMessage GetReplyMessage() { }

	internal object Invoke() { }

	internal void set_CallMessage(MonoMethodMessage value) { }

	public void set_EndInvokeCalled(bool value) { }

	internal void SetCompletedSynchronously(bool completed) { }

	public virtual void SetMessageCtrl(IMessageCtrl mc) { }

	public virtual IMessage SyncProcessMessage(IMessage msg) { }

	private void System.Threading.IThreadPoolWorkItem.ExecuteWorkItem() { }

	private void System.Threading.IThreadPoolWorkItem.MarkAborted(ThreadAbortException tae) { }

}

