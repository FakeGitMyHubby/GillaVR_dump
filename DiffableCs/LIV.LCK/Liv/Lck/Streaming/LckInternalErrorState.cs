namespace Liv.Lck.Streaming;

public class LckInternalErrorState : LckStreamingBaseState
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<ConstructorInfo, int> <>9__6_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int <CreateInstance>b__6_0(ConstructorInfo c) { }

	}

	private static int _enterInternalErrorStateCount; //Field offset: 0x0

	public LckInternalErrorState() { }

	[AsyncStateMachine(typeof(<CheckInternalError>d__2))]
	private Task CheckInternalError(LckStreamingController controller, CancellationToken cancellationToken) { }

	public override void EnterState(LckStreamingController controller) { }

}

