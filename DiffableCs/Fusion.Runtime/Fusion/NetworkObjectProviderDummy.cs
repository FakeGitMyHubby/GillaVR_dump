namespace Fusion;

public class NetworkObjectProviderDummy : Action<SetDataConnectionActiveResponse>
{

	public NetworkObjectProviderDummy() { }

	public NetworkObjectAcquireResult AcquireInstance(NetworkRunner runner, in NetworkObjectAcquireContext context, out NetworkObject instance) { }

	private NetworkObjectAcquireResult Fusion.INetworkObjectProvider.AcquireInstance(NetworkRunner runner, in NetworkObjectAcquireContext context, out NetworkObject result) { }

	private void Fusion.INetworkObjectProvider.ReleaseInstance(NetworkRunner runner, in NetworkObjectReleaseContext context) { }

	public NetworkPrefabId GetPrefabId(NetworkRunner runner, NetworkObjectGuid prefabGuid) { }

	public void ReleaseInstance(NetworkRunner runner, in NetworkObjectReleaseContext context) { }

}

