namespace Fusion;

public class NetworkDelegates : Action<UnlinkGoogleAccountResult>, T
{
	[CompilerGenerated]
	private sealed class <StartGameModeSinglePlayer>d__485 : T
	{
		public int <>1__state; //Field offset: 0x10
		public AsyncTaskMethodBuilder<StartGameResult> <>t__builder; //Field offset: 0x18
		public StartGameArgs args; //Field offset: 0x30
		public NetworkRunner <>4__this; //Field offset: 0x208
		private object <>s__1; //Field offset: 0x210
		private int <>s__2; //Field offset: 0x218
		private NetworkRunnerInitializeArgs <runnerArgs>5__3; //Field offset: 0x220
		private ShutdownReason <result>5__4; //Field offset: 0x3B0
		private ShutdownReason <>s__5; //Field offset: 0x3B4
		private Exception <e>5__6; //Field offset: 0x3B8
		private StartGameResult <>s__7; //Field offset: 0x3C0
		private TaskAwaiter<bool> <>u__1; //Field offset: 0x3C8
		private TaskAwaiter<ShutdownReason> <>u__2; //Field offset: 0x3D0
		private TaskAwaiter<StartGameResult> <>u__3; //Field offset: 0x3D8

		public <StartGameModeSinglePlayer>d__485() { }

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	public Action<NetworkRunner, PlayerRef> OnPlayerJoined; //Field offset: 0x10
	public Action<NetworkRunner, PlayerRef> OnPlayerLeft; //Field offset: 0x18
	public Action<NetworkRunner, NetworkInput> OnInput; //Field offset: 0x20
	public Action<NetworkRunner, PlayerRef, NetworkInput> OnInputMissing; //Field offset: 0x28
	public Action<NetworkRunner, ShutdownReason> OnShutdown; //Field offset: 0x30
	public Action<NetworkRunner, NetDisconnectReason> OnDisconnectedFromServer; //Field offset: 0x38
	public Action<NetworkRunner, ConnectRequest, byte[]> OnConnectRequest; //Field offset: 0x40
	public Action<NetworkRunner, NetAddress, NetConnectFailedReason> OnConnectFailed; //Field offset: 0x48
	public OnReliableDataReceivedDelegate OnReliableDataReceived; //Field offset: 0x50
	public Action<NetworkRunner, PlayerRef, ReliableKey, float> OnReliableDataProgress; //Field offset: 0x58
	public Action<NetworkRunner, NetworkObject, PlayerRef> OnObjectExitAOI; //Field offset: 0x60
	public Action<NetworkRunner, NetworkObject, PlayerRef> OnObjectEnterAOI; //Field offset: 0x68
	public Action<NetworkRunner> OnConnectedToServer; //Field offset: 0x70
	public Action<NetworkRunner> OnSceneLoadDone; //Field offset: 0x78
	public Action<NetworkRunner> OnSceneLoadStart; //Field offset: 0x80
	public Action<NetworkRunner, List<SessionInfo>> OnSessionListUpdated; //Field offset: 0x88
	public Action<NetworkRunner, Dictionary<string, object>> OnCustomAuthenticationResponse; //Field offset: 0x90
	public Action<NetworkRunner, HostMigrationToken> OnHostMigration; //Field offset: 0x98

	public NetworkDelegates() { }

	private void Fusion.INetworkRunnerCallbacks.OnConnectedToServer(NetworkRunner runner) { }

	private void Fusion.INetworkRunnerCallbacks.OnConnectFailed(NetworkRunner runner, NetAddress remoteAddress, NetConnectFailedReason reason) { }

	private void Fusion.INetworkRunnerCallbacks.OnConnectRequest(NetworkRunner runner, ConnectRequest request, byte[] token) { }

	private void Fusion.INetworkRunnerCallbacks.OnCustomAuthenticationResponse(NetworkRunner runner, Dictionary<string, object> data) { }

	private void Fusion.INetworkRunnerCallbacks.OnDisconnectedFromServer(NetworkRunner runner, NetDisconnectReason reason) { }

	private void Fusion.INetworkRunnerCallbacks.OnHostMigration(NetworkRunner runner, HostMigrationToken hostMigrationToken) { }

	private void Fusion.INetworkRunnerCallbacks.OnInput(NetworkRunner runner, NetworkInput input) { }

	private void Fusion.INetworkRunnerCallbacks.OnInputMissing(NetworkRunner runner, PlayerRef player, NetworkInput input) { }

	private void Fusion.INetworkRunnerCallbacks.OnObjectEnterAOI(NetworkRunner runner, NetworkObject obj, PlayerRef player) { }

	private void Fusion.INetworkRunnerCallbacks.OnObjectExitAOI(NetworkRunner runner, NetworkObject obj, PlayerRef player) { }

	private void Fusion.INetworkRunnerCallbacks.OnPlayerJoined(NetworkRunner runner, PlayerRef player) { }

	private void Fusion.INetworkRunnerCallbacks.OnPlayerLeft(NetworkRunner runner, PlayerRef player) { }

	private void Fusion.INetworkRunnerCallbacks.OnReliableDataProgress(NetworkRunner runner, PlayerRef player, ReliableKey key, float progress) { }

	private void Fusion.INetworkRunnerCallbacks.OnReliableDataReceived(NetworkRunner runner, PlayerRef player, ReliableKey key, ReadOnlySpan<byte> data) { }

	private void Fusion.INetworkRunnerCallbacks.OnSceneLoadDone(NetworkRunner runner) { }

	private void Fusion.INetworkRunnerCallbacks.OnSceneLoadStart(NetworkRunner runner) { }

	private void Fusion.INetworkRunnerCallbacks.OnSessionListUpdated(NetworkRunner runner, List<SessionInfo> sessionList) { }

	private void Fusion.INetworkRunnerCallbacks.OnShutdown(NetworkRunner runner, ShutdownReason shutdownReason) { }

}

