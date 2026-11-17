namespace Fusion;

[AddComponentMenu("Fusion/Network Events")]
public class NetworkEvents : Behaviour, Action<UnlinkGooglePlayGamesServicesAccountResult>, T
{
	public class ConnectFailedEvent
	{

		public ConnectFailedEvent() { }

	}

	public class ConnectRequestEvent
	{

		public ConnectRequestEvent() { }

	}

	public class CustomAuthenticationResponse
	{

		public CustomAuthenticationResponse() { }

	}

	public class DisconnectFromServerEvent
	{

		public DisconnectFromServerEvent() { }

	}

	public class HostMigrationEvent
	{

		public HostMigrationEvent() { }

	}

	public class InputEvent
	{

		public InputEvent() { }

	}

	public class InputPlayerEvent
	{

		public InputPlayerEvent() { }

	}

	public class ObjectEvent
	{

		public ObjectEvent() { }

	}

	public delegate OnReliableDataReceivedDelegate
	{

		public OnReliableDataReceivedDelegate(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(NetworkRunner runner, PlayerRef player, ReliableKey key, ReadOnlySpan<byte> data, AsyncCallback callback, object object) { }

		public virtual void EndInvoke(IAsyncResult result) { }

		public virtual void Invoke(NetworkRunner runner, PlayerRef player, ReliableKey key, ReadOnlySpan<byte> data) { }

	}

	public class PlayerEvent
	{

		public PlayerEvent() { }

	}

	public class ReliableDataEvent
	{

		public ReliableDataEvent() { }

	}

	public class ReliableProgressEvent
	{

		public ReliableProgressEvent() { }

	}

	public class RunnerEvent
	{

		public RunnerEvent() { }

	}

	public class SessionListUpdateEvent
	{

		public SessionListUpdateEvent() { }

	}

	public class ShutdownEvent
	{

		public ShutdownEvent() { }

	}

	public InputEvent OnInput; //Field offset: 0x20
	public InputPlayerEvent OnInputMissing; //Field offset: 0x28
	public RunnerEvent OnConnectedToServer; //Field offset: 0x30
	public DisconnectFromServerEvent OnDisconnectedFromServer; //Field offset: 0x38
	public ConnectRequestEvent OnConnectRequest; //Field offset: 0x40
	public ConnectFailedEvent OnConnectFailed; //Field offset: 0x48
	public PlayerEvent PlayerJoined; //Field offset: 0x50
	public PlayerEvent PlayerLeft; //Field offset: 0x58
	public ShutdownEvent OnShutdown; //Field offset: 0x60
	public SessionListUpdateEvent OnSessionListUpdate; //Field offset: 0x68
	public CustomAuthenticationResponse OnCustomAuthenticationResponse; //Field offset: 0x70
	public HostMigrationEvent OnHostMigration; //Field offset: 0x78
	public RunnerEvent OnSceneLoadDone; //Field offset: 0x80
	public RunnerEvent OnSceneLoadStart; //Field offset: 0x88
	public ReliableDataEvent OnReliableData; //Field offset: 0x90
	public ReliableProgressEvent OnReliableDataProgress; //Field offset: 0x98
	public ObjectPlayerEvent OnObjectEnterAOI; //Field offset: 0xA0
	public ObjectPlayerEvent OnObjectExitAOI; //Field offset: 0xA8

	public NetworkEvents() { }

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

