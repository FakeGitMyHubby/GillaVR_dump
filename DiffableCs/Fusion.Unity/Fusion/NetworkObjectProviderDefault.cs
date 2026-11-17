namespace Fusion;

public class NetworkObjectProviderDefault : Behaviour, Func<MaterialPropertyValue, UnmanagedMaterialPropertyValue>
{
	[InlineHelp]
	public bool DelayIfSceneManagerIsBusy; //Field offset: 0x20
	private Nullable<bool> _isAcquirePrefabInstanceOverriden; //Field offset: 0x21

	public NetworkObjectProviderDefault() { }

	public virtual NetworkObjectAcquireResult AcquireInstance(NetworkRunner runner, in NetworkObjectAcquireContext context, out NetworkObject instance) { }

	[Obsolete("Override AcquireInstance instead. It deals with scene objects as well, due to context.AttachableInstance field.")]
	public virtual NetworkObjectAcquireResult AcquirePrefabInstance(NetworkRunner runner, in NetworkPrefabAcquireContext context, out NetworkObject instance) { }

	protected NetworkObject CreatePrefabInstance(NetworkRunner runner, NetworkPrefabId prefabId, bool synchronous, bool dontDestroyOnLoad) { }

	protected virtual void DestroyPrefabInstance(NetworkRunner runner, NetworkPrefabId prefabId, NetworkObject instance) { }

	protected virtual void DestroyPrefabNestedObject(NetworkRunner runner, NetworkPrefabId prefabId, int index, NetworkObject instance) { }

	[Obsolete("Use the overload with prefabId and index instead")]
	protected virtual void DestroyPrefabNestedObject(NetworkRunner runner, NetworkObject instance) { }

	protected virtual void DestroySceneObject(NetworkRunner runner, NetworkSceneObjectId sceneObjectId, NetworkObject instance) { }

	private void Fusion.INetworkObjectProvider.Shutdown(NetworkRunner runner) { }

	public NetworkPrefabId GetPrefabId(NetworkRunner runner, NetworkObjectGuid prefabGuid) { }

	public NetworkPrefabId GetPrefabId(NetworkRunner runner, string prefabName) { }

	protected virtual NetworkObject InstantiatePrefab(NetworkRunner runner, NetworkObject prefab) { }

	private bool IsAcquirePrefabInstanceOverriden() { }

	public virtual void ReleaseInstance(NetworkRunner runner, in NetworkObjectReleaseContext context) { }

}

