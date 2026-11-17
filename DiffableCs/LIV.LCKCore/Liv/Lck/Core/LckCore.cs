namespace Liv.Lck.Core;

public static class LckCore
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action <>9__11_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <StartLoginAttemptAsync>b__11_0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_0
	{
		public ReturnCode returnCode; //Field offset: 0x10
		public nint isSubscribedPtr; //Field offset: 0x18

		public <>c__DisplayClass10_0() { }

		internal void <IsUserSubscribed>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass12_0
	{
		public ReturnCode returnCode; //Field offset: 0x10
		public bool isComplete; //Field offset: 0x14

		public <>c__DisplayClass12_0() { }

		internal void <CheckLoginCompletedAsync>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass13_0
	{
		public ReturnCode returnCode; //Field offset: 0x10
		public float remainingTime; //Field offset: 0x14

		public <>c__DisplayClass13_0() { }

		internal void <GetRemainingBackoffTimeSeconds>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		public ReturnCode returnCode; //Field offset: 0x10
		public nint hasConfiguredPtr; //Field offset: 0x18

		public <>c__DisplayClass6_0() { }

		internal void <HasUserConfiguredStreaming>b__0() { }

	}

	[CompilerGenerated]
	private struct <CheckLoginCompletedAsync>d__12 : IEquatable<AnimationScriptPlayable>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Result<bool>> <>t__builder; //Field offset: 0x8
		private <>c__DisplayClass12_0 <>8__1; //Field offset: 0x20
		private TaskAwaiter <>u__1; //Field offset: 0x28

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <GetRemainingBackoffTimeSeconds>d__13 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Result<float>> <>t__builder; //Field offset: 0x8
		private <>c__DisplayClass13_0 <>8__1; //Field offset: 0x20
		private TaskAwaiter <>u__1; //Field offset: 0x28

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <HasUserConfiguredStreaming>d__6 : IEquatable<AuthoringIdPath>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Result<bool>> <>t__builder; //Field offset: 0x8
		private <>c__DisplayClass6_0 <>8__1; //Field offset: 0x20
		private bool <hasConfigured>5__2; //Field offset: 0x28
		private TaskAwaiter <>u__1; //Field offset: 0x30

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <IsUserSubscribed>d__10 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Result<bool>> <>t__builder; //Field offset: 0x8
		private <>c__DisplayClass10_0 <>8__1; //Field offset: 0x20
		private bool <isSubscribed>5__2; //Field offset: 0x28
		private TaskAwaiter <>u__1; //Field offset: 0x30

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct MonoScriptData
	{
		public byte[] FilePathsData; //Field offset: 0x0
		public byte[] TypesData; //Field offset: 0x8
		public int TotalTypes; //Field offset: 0x10
		public int TotalFiles; //Field offset: 0x14
		public bool IsEditorOnly; //Field offset: 0x18

	}

	private static readonly object _loginLock; //Field offset: 0x0
	private static ReturnCode _lastReturnCode; //Field offset: 0x8
	private static string _loginCode; //Field offset: 0x10

	private static LckCore() { }

	[AsyncStateMachine(typeof(<CheckLoginCompletedAsync>d__12))]
	public static Task<Result<bool>> CheckLoginCompletedAsync() { }

	public static void Dispose() { }

	private static int get_last_streaming_error(byte[] outBuf, int bufLen) { }

	public static string GetLastStreamingError() { }

	[AsyncStateMachine(typeof(<GetRemainingBackoffTimeSeconds>d__13))]
	public static Task<Result<float>> GetRemainingBackoffTimeSeconds() { }

	[AsyncStateMachine(typeof(<HasUserConfiguredStreaming>d__6))]
	public static Task<Result<bool>> HasUserConfiguredStreaming() { }

	public static Result<bool> Initialize(string trackingId, GameInfo gameInfo, LckInfo lckInfo) { }

	[AsyncStateMachine(typeof(<IsUserSubscribed>d__10))]
	public static Task<Result<bool>> IsUserSubscribed() { }

	public static void Log(LogType level, string message, string memberName = null, string filePath = null, int lineNumber = null) { }

	private static ValueTuple<CoreError, string> MapReturnCodeToCoreError(ReturnCode returnCode) { }

	public static void SetMaxLogLevel(LevelFilter levelFilter) { }

	[AsyncStateMachine(typeof(<StartLoginAttemptAsync>d__11))]
	public static Task<Result<string>> StartLoginAttemptAsync() { }

	[MonoPInvokeCallback(typeof(start_login_attempt_callback_delegate))]
	private static void StartLoginAttemptCallback(ReturnCode returnCode, nint loginCodePtr) { }

}

