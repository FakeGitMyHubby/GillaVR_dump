namespace Oculus.Platform;

[Preserve]
public class Request`1 : Request
{
	[CompilerGenerated]
	private struct <InitAsync>d__1 : IEnumerable<KeyValuePair<TKey, TValue>>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<HorizonStatus> <>t__builder; //Field offset: 0x8
		public string AppID; //Field offset: 0x20
		private TaskAwaiter<HorizonStatus> <>u__1; //Field offset: 0x28

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	public readonly Type requestType; //Field offset: 0x0
	private Callback<T> _genericCallback; //Field offset: 0x0
	private TaskCompletionSource<Message<T>> _tcs; //Field offset: 0x0
	private Message<T> _pendingMessage; //Field offset: 0x0
	private readonly object _handlerLock; //Field offset: 0x0

	public bool HasCallback
	{
		 get { } //Length: 40
	}

	public Request`1(ulong requestID) { }

	private void Deliver(Message<T> typedMessage) { }

	[AsyncStateMachine(typeof(<Gen>d__9))]
	public Task<Message<T>> Gen() { }

	public bool get_HasCallback() { }

	public TaskAwaiter<Message<T>> GetAwaiter() { }

	public override void HandleMessage(Message msg) { }

	public Request<T> OnComplete(Callback<T> callback) { }

	private Message<T> TakePendingMessage() { }

}

