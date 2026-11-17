namespace Fusion;

public interface INetworkObjectProvider
{

	public NetworkObjectAcquireResult AcquireInstance(NetworkRunner runner, in NetworkObjectAcquireContext context, out NetworkObject result) { }

	[Obsolete("Use AcquireInstance((NetworkRunner runner, in NetworkObjectAcquireContext context, out NetworkObject result) instead.")]
	public NetworkObjectAcquireResult AcquirePrefabInstance(NetworkRunner runner, in NetworkPrefabAcquireContext context, out NetworkObject result) { }

	public NetworkPrefabId GetPrefabId(NetworkRunner runner, NetworkObjectGuid prefabGuid) { }

	public NetworkPrefabId GetPrefabId(NetworkRunner runner, string prefabName) { }

	public void Initialize(NetworkRunner networkRunner) { }

	public void ReleaseInstance(NetworkRunner runner, in NetworkObjectReleaseContext context) { }

	public void Shutdown(NetworkRunner networkRunner) { }

}

