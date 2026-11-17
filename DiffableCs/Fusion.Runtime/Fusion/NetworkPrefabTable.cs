namespace Fusion;

public class NetworkPrefabTable
{
	public sealed class EqualityComparer : Action<SetGlobalPolicyResponse>
	{

		public EqualityComparer() { }

		public bool Equals(NetworkPrefabId x, NetworkPrefabId y) { }

		public int GetHashCode(NetworkPrefabId obj) { }

	}

	private struct PrefabAcquireData
	{
		public uint RawValue; //Field offset: 0x0

		public int InstanceCount
		{
			[IsReadOnly]
			 get { } //Length: 12
			 set { } //Length: 16
		}

		public bool IsSynchronous
		{
			[IsReadOnly]
			 get { } //Length: 12
			 set { } //Length: 28
		}

		[IsReadOnly]
		public int get_InstanceCount() { }

		[IsReadOnly]
		public bool get_IsSynchronous() { }

		public void set_InstanceCount(int value) { }

		public void set_IsSynchronous(bool value) { }

	}

	private const int BitsPerMask = null; //Field offset: 0x0
	public NetworkPrefabTableOptions Options; //Field offset: 0x10
	private List<INetworkPrefabSource> _sources; //Field offset: 0x18
	private BitSet64[] _acquireMask; //Field offset: 0x20
	private PrefabAcquireData[] _acquireData; //Field offset: 0x28
	private Dictionary<NetworkObjectGuid, int> _guidToIndex; //Field offset: 0x30
	private Dictionary<string, int> _pathToIndex; //Field offset: 0x38
	private Dictionary<string, int> _nameToIndex; //Field offset: 0x40
	private int _version; //Field offset: 0x48

	public IReadOnlyList<INetworkPrefabSource> Prefabs
	{
		 get { } //Length: 8
	}

	public int Version
	{
		 get { } //Length: 8
	}

	public NetworkPrefabTable() { }

	public int AddInstance(NetworkPrefabId prefabId) { }

	public NetworkPrefabId AddSource(INetworkPrefabSource source) { }

	public void Clear() { }

	public bool Contains(NetworkPrefabId prefabId) { }

	private int DecodePrefabId(NetworkPrefabId prefabId) { }

	public IReadOnlyList<INetworkPrefabSource> get_Prefabs() { }

	public int get_Version() { }

	private int GetBitSetCapacity(int length) { }

	[IteratorStateMachine(typeof(<GetEntries>d__14))]
	public IEnumerable<ValueTuple<NetworkPrefabId, INetworkPrefabSource>> GetEntries() { }

	public NetworkObjectGuid GetGuid(NetworkPrefabId prefabId) { }

	public NetworkPrefabId GetId(NetworkObjectGuid guid) { }

	public NetworkPrefabId GetId(string nameOrPath) { }

	public int GetInstancesCount(NetworkPrefabId prefabId) { }

	public INetworkPrefabSource GetSource(NetworkObjectGuid guid) { }

	public INetworkPrefabSource GetSource(NetworkPrefabId prefabId) { }

	public bool IsAcquired(NetworkPrefabId prefabId) { }

	private bool IsAcquired(int index) { }

	public NetworkObject Load(NetworkPrefabId prefabId, bool isSynchronous) { }

	public int RemoveInstance(NetworkPrefabId prefabId) { }

	private void SetAcquired(int index, bool value) { }

	public bool TryAddSource(INetworkPrefabSource source, out NetworkPrefabId id) { }

	private bool TryDecodePrefabId(NetworkPrefabId prefabId, out int index) { }

	public bool Unload(NetworkPrefabId prefabId) { }

	public void UnloadAll() { }

	private void UnloadInternal(int index) { }

	public int UnloadUnreferenced(bool includeIncompleteLoads = null) { }

}

