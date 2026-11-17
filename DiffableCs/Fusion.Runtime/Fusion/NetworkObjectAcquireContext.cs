namespace Fusion;

[IsReadOnly]
public struct NetworkObjectAcquireContext
{
	public readonly NetworkObjectTypeId TypeId; //Field offset: 0x0
	public readonly NetworkObjectMeta Meta; //Field offset: 0x8
	public readonly bool IsSynchronous; //Field offset: 0x10
	public readonly bool DontDestroyOnLoad; //Field offset: 0x11
	public readonly NetworkObject AttachableInstance; //Field offset: 0x18

	public ReadOnlySpan<int> Data
	{
		 get { } //Length: 248
	}

	public bool HasHeader
	{
		 get { } //Length: 16
	}

	public NetworkObjectHeader Header
	{
		 get { } //Length: 24
	}

	public Nullable<NetworkPrefabId> PrefabId
	{
		 get { } //Length: 176
	}

	public NetworkObjectAcquireContext(NetworkObjectTypeId typeId, NetworkObjectMeta meta = null, bool isSynchronous = null, bool dontDestroyOnLoad = null, NetworkObject attachableInstance = null) { }

	public ReadOnlySpan<int> get_Data() { }

	public bool get_HasHeader() { }

	public NetworkObjectHeader get_Header() { }

	public Nullable<NetworkPrefabId> get_PrefabId() { }

}

