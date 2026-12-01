namespace Liv.Lck.Streaming;

public class LckStreamingShowCodeState : LckStreamingBaseState
{
	private struct <GetCodeFromCore>d__1 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public LckStreamingController controller; //Field offset: 0x20
		public LckStreamingShowCodeState <>4__this; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x30
		private TaskAwaiter<Result<string>> <>u__1; //Field offset: 0x38
		private TaskAwaiter <>u__2; //Field offset: 0x40

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct <GetCurrentState>d__1 : List<VisualElement>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public LckStreamingController controller; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		private TaskAwaiter<Result<bool>> <>u__1; //Field offset: 0x30
		private TaskAwaiter <>u__2; //Field offset: 0x38

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}


	public LckStreamingShowCodeState() { }

	public override void EnterState(LckStreamingController controller) { }

	private Task GetCodeFromCore(LckStreamingController controller, CancellationToken cancellationToken) { }

	private void LoginAttemptExpired(LckStreamingController controller) { }

	private Task WaitForUserToPairTablet(LckStreamingController controller, CancellationToken cancellationToken) { }

}

