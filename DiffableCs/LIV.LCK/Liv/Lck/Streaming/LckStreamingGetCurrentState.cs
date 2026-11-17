namespace Liv.Lck.Streaming;

public class LckStreamingGetCurrentState : LckStreamingBaseState
{
	[CompilerGenerated]
	private struct <CheckServiceStatus>d__2 : IComparable<Specificity>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public LckStreamingController controller; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		private TaskAwaiter <>u__1; //Field offset: 0x30
		private TaskAwaiter<Result<bool>> <>u__2; //Field offset: 0x38

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}


	public LckStreamingGetCurrentState() { }

	public override void EnterState(LckStreamingController controller) { }

	[AsyncStateMachine(typeof(<GetCurrentState>d__1))]
	private Task GetCurrentState(LckStreamingController controller, CancellationToken cancellationToken) { }

}

