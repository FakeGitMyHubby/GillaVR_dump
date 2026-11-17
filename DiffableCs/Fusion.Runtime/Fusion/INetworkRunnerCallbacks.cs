namespace Fusion;

public interface INetworkRunnerCallbacks : Action<UnlinkKongregateAccountResult>
{

	public void OnConnectedToServer(NetworkRunner runner) { }

	public void OnConnectFailed(NetworkRunner runner, NetAddress remoteAddress, NetConnectFailedReason reason) { }

	public void OnConnectRequest(NetworkRunner runner, ConnectRequest request, byte[] token) { }

	public void OnCustomAuthenticationResponse(NetworkRunner runner, Dictionary<string, object> data) { }

	public void OnDisconnectedFromServer(NetworkRunner runner, NetDisconnectReason reason) { }

	public void OnHostMigration(NetworkRunner runner, HostMigrationToken hostMigrationToken) { }

	public void OnInput(NetworkRunner runner, NetworkInput input) { }

	public void OnInputMissing(NetworkRunner runner, PlayerRef player, NetworkInput input) { }

	public void OnObjectEnterAOI(NetworkRunner runner, NetworkObject obj, PlayerRef player) { }

	public void OnObjectExitAOI(NetworkRunner runner, NetworkObject obj, PlayerRef player) { }

	public void OnPlayerJoined(NetworkRunner runner, PlayerRef player) { }

	public void OnPlayerLeft(NetworkRunner runner, PlayerRef player) { }

	public void OnReliableDataProgress(NetworkRunner runner, PlayerRef player, ReliableKey key, float progress) { }

	public void OnReliableDataReceived(NetworkRunner runner, PlayerRef player, ReliableKey key, ReadOnlySpan<byte> data) { }

	public void OnSceneLoadDone(NetworkRunner runner) { }

	public void OnSceneLoadStart(NetworkRunner runner) { }

	public void OnSessionListUpdated(NetworkRunner runner, List<SessionInfo> sessionList) { }

	public void OnShutdown(NetworkRunner runner, ShutdownReason shutdownReason) { }

	[Obsolete("No longer used")]
	public void OnUserSimulationMessage(NetworkRunner runner, SimulationMessagePtr message) { }

}

