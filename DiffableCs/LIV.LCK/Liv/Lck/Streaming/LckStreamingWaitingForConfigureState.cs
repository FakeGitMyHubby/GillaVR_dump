namespace Liv.Lck.Streaming;

public class LckStreamingWaitingForConfigureState : LckStreamingBaseState
{
	[CompilerGenerated]
	private struct <WaitForUserToPairTablet>d__2 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public LckStreamingController controller; //Field offset: 0x20
		public LckStreamingShowCodeState <>4__this; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x30
		private DateTime <startTime>5__2; //Field offset: 0x38
		private int <consecutiveInternalErrors>5__3; //Field offset: 0x40
		private TaskAwaiter<Result<bool>> <>u__1; //Field offset: 0x48
		private TaskAwaiter <>u__2; //Field offset: 0x50

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}


	public LckStreamingWaitingForConfigureState() { }

	[AsyncStateMachine(typeof(<CheckConfiguredState>d__1))]
	private Task CheckConfiguredState(LckStreamingController controller, CancellationToken cancellationToken) { }

	public override void EnterState(LckStreamingController controller) { }

}

