namespace Liv.Lck.Streaming;

public class LckServiceUnavailableState : LckStreamingBaseState
{
	[CompilerGenerated]
	private struct <WaitForRateLimiter>d__1 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public LckStreamingController controller; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		private TaskAwaiter<Result<float>> <>u__1; //Field offset: 0x30
		private TaskAwaiter <>u__2; //Field offset: 0x38

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private static int _enterServiceUnavailableStateCount; //Field offset: 0x0

	public LckServiceUnavailableState() { }

	[AsyncStateMachine(typeof(<CheckServiceStatus>d__2))]
	private Task CheckServiceStatus(LckStreamingController controller, CancellationToken cancellationToken) { }

	public override void EnterState(LckStreamingController controller) { }

}

