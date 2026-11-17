namespace Photon.Realtime;

[Extension]
public static class AsyncExtensions
{
	private struct <<CreateServiceTask>b__0>d : IEnumerator<NetworkObject>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public <>c__DisplayClass17_0 <>4__this; //Field offset: 0x20
		private CancellationTokenSource <linkedCancellationSource>5__2; //Field offset: 0x28
		private CancellationToken <combinedToken>5__3; //Field offset: 0x30
		private TaskAwaiter <>u__1; //Field offset: 0x38

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		public RealtimeClient client; //Field offset: 0x10
		public AsyncConfig config; //Field offset: 0x18
		public AppSettings appSettings; //Field offset: 0x20

		public <>c__DisplayClass1_0() { }

		internal Task <ConnectUsingSettingsAsync>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_1
	{
		public AsyncOperationHandler handler; //Field offset: 0x10

		public <>c__DisplayClass1_1() { }

		internal void <ConnectUsingSettingsAsync>b__1(OnDisconnectedMsg m) { }

		internal void <ConnectUsingSettingsAsync>b__2(OnCustomAuthenticationFailedMsg m) { }

		internal void <ConnectUsingSettingsAsync>b__3(OnConnectedToMasterMsg m) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_0
	{
		public RealtimeClient client; //Field offset: 0x10
		public bool throwOnError; //Field offset: 0x18
		public AsyncConfig config; //Field offset: 0x20
		public EnterRoomArgs enterRoomArgs; //Field offset: 0x28

		public <>c__DisplayClass10_0() { }

		internal Task<short> <JoinOrCreateRoomAsync>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_1
	{
		public AsyncOperationHandler handler; //Field offset: 0x10
		public <>c__DisplayClass10_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass10_1() { }

		internal void <JoinOrCreateRoomAsync>b__1(OnDisconnectedMsg m) { }

		internal void <JoinOrCreateRoomAsync>b__2(OnJoinedRoomMsg m) { }

		internal void <JoinOrCreateRoomAsync>b__3(OnCreateRoomFailedMsg m) { }

		internal void <JoinOrCreateRoomAsync>b__4(OnJoinRoomFailedMsg m) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass11_0
	{
		public RealtimeClient client; //Field offset: 0x10
		public bool throwOnError; //Field offset: 0x18
		public AsyncConfig config; //Field offset: 0x20
		public JoinRandomRoomArgs joinRandomRoomParams; //Field offset: 0x28
		public EnterRoomArgs enterRoomArgs; //Field offset: 0x30

		public <>c__DisplayClass11_0() { }

		internal Task<short> <JoinRandomOrCreateRoomAsync>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass11_1
	{
		public AsyncOperationHandler handler; //Field offset: 0x10
		public <>c__DisplayClass11_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass11_1() { }

		internal void <JoinRandomOrCreateRoomAsync>b__1(OnDisconnectedMsg m) { }

		internal void <JoinRandomOrCreateRoomAsync>b__2(OnJoinedRoomMsg m) { }

		internal void <JoinRandomOrCreateRoomAsync>b__3(OnCreateRoomFailedMsg m) { }

		internal void <JoinRandomOrCreateRoomAsync>b__4(OnJoinRandomFailedMsg m) { }

		internal void <JoinRandomOrCreateRoomAsync>b__5(OnJoinRoomFailedMsg m) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass12_0
	{
		public RealtimeClient client; //Field offset: 0x10
		public bool throwOnError; //Field offset: 0x18
		public AsyncConfig config; //Field offset: 0x20
		public JoinRandomRoomArgs joinRandomRoomParams; //Field offset: 0x28

		public <>c__DisplayClass12_0() { }

		internal Task<short> <JoinRandomRoomAsync>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass12_1
	{
		public AsyncOperationHandler handler; //Field offset: 0x10
		public <>c__DisplayClass12_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass12_1() { }

		internal void <JoinRandomRoomAsync>b__1(OnDisconnectedMsg m) { }

		internal void <JoinRandomRoomAsync>b__2(OnJoinedRoomMsg m) { }

		internal void <JoinRandomRoomAsync>b__3(OnJoinRandomFailedMsg m) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass13_0
	{
		public RealtimeClient client; //Field offset: 0x10
		public bool throwOnError; //Field offset: 0x18
		public AsyncConfig config; //Field offset: 0x20
		public bool becomeInactive; //Field offset: 0x28

		public <>c__DisplayClass13_0() { }

		internal Task <LeaveRoomAsync>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass13_1
	{
		public AsyncOperationHandler handler; //Field offset: 0x10

		public <>c__DisplayClass13_1() { }

		internal void <LeaveRoomAsync>b__1(OnDisconnectedMsg m) { }

		internal void <LeaveRoomAsync>b__2(OnConnectedToMasterMsg m) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass14_0
	{
		public RealtimeClient client; //Field offset: 0x10
		public bool throwOnError; //Field offset: 0x18
		public AsyncConfig config; //Field offset: 0x20
		public TypedLobby lobby; //Field offset: 0x28

		public <>c__DisplayClass14_0() { }

		internal Task<short> <JoinLobbyAsync>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass14_1
	{
		public AsyncOperationHandler handler; //Field offset: 0x10

		public <>c__DisplayClass14_1() { }

		internal void <JoinLobbyAsync>b__1(OnDisconnectedMsg m) { }

		internal void <JoinLobbyAsync>b__2(OnJoinedLobbyMsg m) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass15_0
	{
		public RealtimeClient client; //Field offset: 0x10
		public bool throwOnError; //Field offset: 0x18
		public AsyncConfig config; //Field offset: 0x20

		public <>c__DisplayClass15_0() { }

		internal Task<short> <LeaveLobbyAsync>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass15_1
	{
		public AsyncOperationHandler handler; //Field offset: 0x10

		public <>c__DisplayClass15_1() { }

		internal void <LeaveLobbyAsync>b__1(OnDisconnectedMsg m) { }

		internal void <LeaveLobbyAsync>b__2(OnLeftLobbyMsg m) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass17_0
	{
		private struct MonoScriptData
		{
			public byte[] FilePathsData; //Field offset: 0x0
			public byte[] TypesData; //Field offset: 0x8
			public int TotalTypes; //Field offset: 0x10
			public int TotalFiles; //Field offset: 0x14
			public bool IsEditorOnly; //Field offset: 0x18

		}

		public CancellationToken token; //Field offset: 0x10
		public AsyncConfig config; //Field offset: 0x18
		public TaskCompletionSource<short> completionSource; //Field offset: 0x20
		public RealtimeClient client; //Field offset: 0x28
		public IDisposable disposable; //Field offset: 0x30

		public <>c__DisplayClass17_0() { }

		[AsyncStateMachine(typeof(<<CreateServiceTask>b__0>d))]
		internal Task <CreateServiceTask>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass18_0
	{
		public RealtimeClient client; //Field offset: 0x10

		public <>c__DisplayClass18_0() { }

		internal Task <WaitForDisconnect>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass18_1
	{
		public AsyncOperationHandler handler; //Field offset: 0x10

		public <>c__DisplayClass18_1() { }

		internal void <WaitForDisconnect>b__1(OnDisconnectedMsg m) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public RealtimeClient client; //Field offset: 0x10
		public bool throwOnError; //Field offset: 0x18
		public AsyncConfig config; //Field offset: 0x20
		public object ticket; //Field offset: 0x28

		public <>c__DisplayClass2_0() { }

		internal Task<short> <ReconnectAndRejoinAsync>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_1
	{
		public AsyncOperationHandler handler; //Field offset: 0x10
		public <>c__DisplayClass2_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass2_1() { }

		internal void <ReconnectAndRejoinAsync>b__1(OnDisconnectedMsg m) { }

		internal void <ReconnectAndRejoinAsync>b__2(OnJoinedRoomMsg m) { }

		internal void <ReconnectAndRejoinAsync>b__3(OnJoinRoomFailedMsg m) { }

		internal void <ReconnectAndRejoinAsync>b__4(OnJoinRandomFailedMsg m) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		public RealtimeClient client; //Field offset: 0x10
		public AsyncConfig config; //Field offset: 0x18

		public <>c__DisplayClass4_0() { }

		internal Task <ReconnectToMasterAsync>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_1
	{
		public AsyncOperationHandler handler; //Field offset: 0x10

		public <>c__DisplayClass4_1() { }

		internal void <ReconnectToMasterAsync>b__1(OnDisconnectedMsg m) { }

		internal void <ReconnectToMasterAsync>b__2(OnConnectedToMasterMsg m) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		public RealtimeClient client; //Field offset: 0x10
		public AsyncConfig config; //Field offset: 0x18

		public <>c__DisplayClass5_0() { }

		internal Task <DisconnectAsync>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_1
	{
		public AsyncOperationHandler handler; //Field offset: 0x10

		public <>c__DisplayClass5_1() { }

		internal void <DisconnectAsync>b__1(OnDisconnectedMsg m) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		public RealtimeClient client; //Field offset: 0x10
		public AsyncConfig asyncConfig; //Field offset: 0x18
		public bool pingRegions; //Field offset: 0x20
		public AppSettings appSettings; //Field offset: 0x28
		public Func<Task<short>, RegionHandler> <>9__3; //Field offset: 0x30
		public Func<Task<RegionHandler>, Task> <>9__4; //Field offset: 0x38

		public <>c__DisplayClass6_0() { }

		internal Task<RegionHandler> <ConnectToNameserverAndWaitForRegionsAsync>b__0() { }

		internal RegionHandler <ConnectToNameserverAndWaitForRegionsAsync>b__3(Task<short> c) { }

		internal Task <ConnectToNameserverAndWaitForRegionsAsync>b__4(Task<RegionHandler> c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_1
	{
		public bool regionListReceived; //Field offset: 0x10
		public AsyncOperationHandler handler; //Field offset: 0x18
		public <>c__DisplayClass6_0 CS$<>8__locals1; //Field offset: 0x20
		public Action<RegionHandler> <>9__5; //Field offset: 0x28

		public <>c__DisplayClass6_1() { }

		internal void <ConnectToNameserverAndWaitForRegionsAsync>b__1(OnRegionListReceivedMsg m) { }

		internal void <ConnectToNameserverAndWaitForRegionsAsync>b__2(OnDisconnectedMsg m) { }

		internal void <ConnectToNameserverAndWaitForRegionsAsync>b__5(RegionHandler r) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0
	{
		public RealtimeClient client; //Field offset: 0x10
		public bool throwOnError; //Field offset: 0x18
		public AsyncConfig config; //Field offset: 0x20
		public EnterRoomArgs enterRoomArgs; //Field offset: 0x28

		public <>c__DisplayClass7_0() { }

		internal Task<short> <CreateAndJoinRoomAsync>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_1
	{
		public AsyncOperationHandler handler; //Field offset: 0x10
		public <>c__DisplayClass7_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass7_1() { }

		internal void <CreateAndJoinRoomAsync>b__1(OnDisconnectedMsg m) { }

		internal void <CreateAndJoinRoomAsync>b__2(OnJoinedRoomMsg m) { }

		internal void <CreateAndJoinRoomAsync>b__3(OnCreateRoomFailedMsg m) { }

		internal void <CreateAndJoinRoomAsync>b__4(OnJoinRoomFailedMsg m) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_0
	{
		public RealtimeClient client; //Field offset: 0x10
		public bool throwOnError; //Field offset: 0x18
		public AsyncConfig config; //Field offset: 0x20
		public EnterRoomArgs enterRoomArgs; //Field offset: 0x28

		public <>c__DisplayClass8_0() { }

		internal Task<short> <JoinRoomAsync>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_1
	{
		public AsyncOperationHandler handler; //Field offset: 0x10
		public <>c__DisplayClass8_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass8_1() { }

		internal void <JoinRoomAsync>b__1(OnDisconnectedMsg m) { }

		internal void <JoinRoomAsync>b__2(OnJoinedRoomMsg m) { }

		internal void <JoinRoomAsync>b__3(OnJoinRoomFailedMsg m) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0
	{
		public RealtimeClient client; //Field offset: 0x10
		public bool throwOnError; //Field offset: 0x18
		public AsyncConfig config; //Field offset: 0x20
		public string roomName; //Field offset: 0x28
		public object ticket; //Field offset: 0x30

		public <>c__DisplayClass9_0() { }

		internal Task<short> <RejoinRoomAsync>b__0() { }

	}


	[Extension]
	public static Task<RegionHandler> ConnectToNameserverAndWaitForRegionsAsync(RealtimeClient client, AppSettings appSettings, bool pingRegions = null, AsyncConfig config = null) { }

	[Extension]
	public static Task ConnectUsingSettingsAsync(RealtimeClient client, AppSettings appSettings, AsyncConfig config = null) { }

	[Extension]
	public static Task<short> CreateAndJoinRoomAsync(RealtimeClient client, EnterRoomArgs enterRoomArgs, bool throwOnError = null, AsyncConfig config = null) { }

	[Extension]
	public static AsyncOperationHandler CreateConnectionHandler(RealtimeClient client, bool throwOnErrors = null, AsyncConfig config = null) { }

	[Extension]
	public static void CreateServiceTask(RealtimeClient client, CancellationToken token, TaskCompletionSource<short> completionSource = null, IDisposable disposable = null, AsyncConfig config = null) { }

	[Extension]
	public static Task DisconnectAsync(RealtimeClient client, AsyncConfig config = null) { }

	[Extension]
	public static Task<short> JoinLobbyAsync(RealtimeClient client, TypedLobby lobby = null, bool throwOnError = null, AsyncConfig config = null) { }

	[Extension]
	public static Task<short> JoinOrCreateRoomAsync(RealtimeClient client, EnterRoomArgs enterRoomArgs, bool throwOnError = null, AsyncConfig config = null) { }

	[Extension]
	public static Task<short> JoinRandomOrCreateRoomAsync(RealtimeClient client, JoinRandomRoomArgs joinRandomRoomParams = null, EnterRoomArgs enterRoomArgs = null, bool throwOnError = null, AsyncConfig config = null) { }

	[Extension]
	public static Task<short> JoinRandomRoomAsync(RealtimeClient client, JoinRandomRoomArgs joinRandomRoomParams = null, bool throwOnError = null, AsyncConfig config = null) { }

	[Extension]
	public static Task<short> JoinRoomAsync(RealtimeClient client, EnterRoomArgs enterRoomArgs, bool throwOnError = null, AsyncConfig config = null) { }

	[Extension]
	public static Task<short> LeaveLobbyAsync(RealtimeClient client, bool throwOnError = null, AsyncConfig config = null) { }

	[Extension]
	public static Task LeaveRoomAsync(RealtimeClient client, bool becomeInactive = null, bool throwOnError = null, AsyncConfig config = null) { }

	[Extension]
	[Obsolete("Use ReconnectAndRejoinAsync(this RealtimeClient client, object ticket, bool throwOnError, AsyncConfig config) instead")]
	public static Task<short> ReconnectAndRejoinAsync(RealtimeClient client, bool throwOnError = null, AsyncConfig config = null) { }

	[Extension]
	public static Task<short> ReconnectAndRejoinAsync(RealtimeClient client, object ticket = null, bool throwOnError = null, AsyncConfig config = null) { }

	[Extension]
	public static Task ReconnectToMasterAsync(RealtimeClient client, AsyncConfig config = null) { }

	[Extension]
	public static Task<short> RejoinRoomAsync(RealtimeClient client, string roomName, object ticket = null, bool throwOnError = null, AsyncConfig config = null) { }

	[Extension]
	internal static AsyncConfig Resolve(AsyncConfig config) { }

	[Extension]
	public static Task WaitForDisconnect(RealtimeClient client, AsyncConfig config = null) { }

}

