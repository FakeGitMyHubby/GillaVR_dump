namespace Photon.Realtime;

[Extension]
public static class MatchmakingExtensions
{
	private struct <<ReconnectToRoomAsync>b__0>d : IEnumerator<SkinnedMeshRenderer>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<RealtimeClient> <>t__builder; //Field offset: 0x8
		public <>c__DisplayClass3_0 <>4__this; //Field offset: 0x20
		private Nullable<short> <result>5__2; //Field offset: 0x28
		private bool <canRejoin>5__3; //Field offset: 0x2C
		private int <joinIterations>5__4; //Field offset: 0x30
		private TaskAwaiter<short> <>u__1; //Field offset: 0x38
		private TaskAwaiter <>u__2; //Field offset: 0x40

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9; //Field offset: 0x0
			public static Action<string> <>9__10_0; //Field offset: 0x8
			public static Action<string> <>9__10_1; //Field offset: 0x10
			public static Action<string> <>9__10_2; //Field offset: 0x18
			public static Action<string> <>9__10_3; //Field offset: 0x20
			public static Action<string> <>9__10_4; //Field offset: 0x28
			public static Action<string> <>9__10_5; //Field offset: 0x30
			public static Action<string> <>9__10_6; //Field offset: 0x38
			public static Action<string> <>9__10_7; //Field offset: 0x40

			private static <>c() { }

			public <>c() { }

			internal void <Init>b__10_0(string msg) { }

			internal void <Init>b__10_1(string msg) { }

			internal void <Init>b__10_2(string msg) { }

			internal void <Init>b__10_3(string msg) { }

			internal void <Init>b__10_4(string msg) { }

			internal void <Init>b__10_5(string msg) { }

			internal void <Init>b__10_6(string msg) { }

			internal void <Init>b__10_7(string msg) { }

		}

		public RealtimeClient client; //Field offset: 0x10
		public MatchmakingArguments arguments; //Field offset: 0x18
		public AsyncConfig asyncConfig; //Field offset: 0xA8

		public <>c__DisplayClass1_0() { }

		[AsyncStateMachine(typeof(<<ConnectToRoomAsync>b__0>d))]
		internal Task<RealtimeClient> <ConnectToRoomAsync>b__0() { }

	}


	[Extension]
	private static EnterRoomArgs BuildEnterRoomArgs(MatchmakingArguments arguments) { }

	[Extension]
	private static JoinRandomRoomArgs BuildJoinRandomRoomArgs(MatchmakingArguments arguments) { }

	[Extension]
	public static Task<RealtimeClient> ConnectToRoomAsync(RealtimeClient client, MatchmakingArguments arguments) { }

	public static Task<RealtimeClient> ConnectToRoomAsync(MatchmakingArguments arguments, RealtimeClient client = null) { }

	[Extension]
	public static Task<RealtimeClient> ReconnectToRoomAsync(RealtimeClient client, MatchmakingArguments arguments) { }

	public static Task<RealtimeClient> ReconnectToRoomAsync(MatchmakingArguments arguments, RealtimeClient client = null) { }

	[Extension]
	private static EnterRoomArgs SetRoomName(EnterRoomArgs args, string roomName) { }

}

