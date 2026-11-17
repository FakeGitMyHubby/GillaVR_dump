namespace Liv.Lck.Streaming;

public class LckMissingTrackingIdState : LckStreamingBaseState
{
	[CompilerGenerated]
	private struct <SwitchStateAfterDelay>d__1 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken cancellationToken; //Field offset: 0x20
		public LckStreamingController controller; //Field offset: 0x28
		private TaskAwaiter <>u__1; //Field offset: 0x30

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}


	public LckMissingTrackingIdState() { }

	public override void EnterState(LckStreamingController controller) { }

	[AsyncStateMachine(typeof(<SwitchStateAfterDelay>d__1))]
	private Task SwitchStateAfterDelay(LckStreamingController controller, CancellationToken cancellationToken) { }

}

