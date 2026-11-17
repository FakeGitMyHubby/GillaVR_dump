namespace Oculus.Platform;

[Preserve]
public class Request
{
	[CompilerGenerated]
	private struct <Gen>d__9 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Message<T>> <>t__builder; //Field offset: 0x0
		public Request<T> <>4__this; //Field offset: 0x0
		private TaskAwaiter<Message<T>> <>u__1; //Field offset: 0x0

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private ulong <RequestID>k__BackingField; //Field offset: 0x10
	protected Callback _callback; //Field offset: 0x18
	private TaskCompletionSource<Message> _tcs; //Field offset: 0x20

	public ulong RequestID
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Request(ulong requestID) { }

	[AsyncStateMachine(typeof(<Gen>d__8))]
	public Task<Message> Gen() { }

	[CompilerGenerated]
	public ulong get_RequestID() { }

	public TaskAwaiter<Message> GetAwaiter() { }

	public virtual void HandleMessage(Message msg) { }

	public Request OnComplete(Callback callback) { }

	public static void RunCallbacks(uint limit = null) { }

	[CompilerGenerated]
	public void set_RequestID(ulong value) { }

}

