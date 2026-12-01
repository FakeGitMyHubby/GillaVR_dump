namespace Oculus.Platform;

public class Request
{
	private struct <Gen>d__9 : NativeArray<T>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Message<T>> <>t__builder; //Field offset: 0x0
		public Request<T> <>4__this; //Field offset: 0x0
		private TaskAwaiter<Message<T>> <>u__1; //Field offset: 0x0

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private ulong <RequestID>k__BackingField; //Field offset: 0x10
	protected Callback _callback; //Field offset: 0x18
	private TaskCompletionSource<Message> _tcs; //Field offset: 0x20

	public ulong RequestID
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Request(ulong requestID) { }

	public Task<Message> Gen() { }

	public ulong get_RequestID() { }

	public TaskAwaiter<Message> GetAwaiter() { }

	public virtual void HandleMessage(Message msg) { }

	public Request OnComplete(Callback callback) { }

	public static void RunCallbacks(uint limit = null) { }

	public void set_RequestID(ulong value) { }

}

