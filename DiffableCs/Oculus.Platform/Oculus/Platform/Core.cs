namespace Oculus.Platform;

public sealed class Core
{
	private struct <<AsyncInitialize>b__0>d : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public <>c__DisplayClass5_0 <>4__this; //Field offset: 0x20
		private <>c__DisplayClass5_1 <>8__1; //Field offset: 0x28
		private TaskAwaiter<HorizonStatus> <>u__1; //Field offset: 0x30

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static SendOrPostCallback <>9__4_2; //Field offset: 0x8
		public static SendOrPostCallback <>9__5_2; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal void <AsyncInitialize>b__4_2(object _) { }

		internal void <AsyncInitialize>b__5_2(object _) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		private sealed class RequestCallback`1 : RequestCallback
		{
			private Callback<T> callback; //Field offset: 0x0

			public RequestCallback`1(Callback<T> callback) { }

			public override void HandleMessage(Message msg) { }

		}

		public string finalAppId; //Field offset: 0x10
		public string finalRuntimeMode; //Field offset: 0x18
		public string accessToken; //Field offset: 0x20
		public Request<PlatformInitialize> request; //Field offset: 0x28
		public SynchronizationContext unityContext; //Field offset: 0x30

		public <>c__DisplayClass4_0() { }

		[AsyncStateMachine(typeof(<<AsyncInitialize>b__0>d))]
		internal Task <AsyncInitialize>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_1
	{
		public Message<PlatformInitialize> message; //Field offset: 0x10
		public <>c__DisplayClass4_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass4_1() { }

		internal void <AsyncInitialize>b__1(object _) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		private struct <<AsyncInitialize>b__0>d : IEnumerable<KeyValuePair<TKey, TValue>>
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
			public <>c__DisplayClass4_0 <>4__this; //Field offset: 0x20
			private <>c__DisplayClass4_1 <>8__1; //Field offset: 0x28
			private TaskAwaiter<HorizonStatus> <>u__1; //Field offset: 0x30

			private void MoveNext() { }

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		public string finalAppId; //Field offset: 0x10
		public string finalRuntimeMode; //Field offset: 0x18
		public string accessToken; //Field offset: 0x20
		public Request<PlatformInitialize> request; //Field offset: 0x28
		public SynchronizationContext unityContext; //Field offset: 0x30

		public <>c__DisplayClass5_0() { }

		[AsyncStateMachine(typeof(<<AsyncInitialize>b__0>d))]
		internal Task <AsyncInitialize>b__0() { }

	}

	private static bool IsPlatformInitialized; //Field offset: 0x0
	public static bool LogMessages; //Field offset: 0x1
	public static string PlatformUninitializedError; //Field offset: 0x8

	private static Core() { }

	public Core() { }

	public static Request<PlatformInitialize> AsyncInitialize(string appId = null, string runtimeMode = null) { }

	public static Request<PlatformInitialize> AsyncInitialize(string accessToken, Dictionary<InitConfigOptions, bool> initConfigOptions, string appId = null) { }

	private static void CreateCallbackRunner() { }

	private static string GetAccessToken(string runtimeMode) { }

	private static string GetAppId(string appId, string runtimeMode) { }

	private static string GetPlatformName(string runtimeMode) { }

	private static string GetRuntimeMode() { }

	public static HorizonStatus Initialize(string appId = null, string runtimeMode = null) { }

	public static bool IsInitialized() { }

	private static void OnInitializationSuccess() { }

}

