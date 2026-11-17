namespace Fusion.Sockets;

public struct NetConnectionMap
{
	public enum EntryState : int
	{
		None = null,
		Free = null,
		Used = null,
	}

	public class EqualityComparer : T
	{

		public EqualityComparer() { }

		public bool Equals(NetConnectionId x, NetConnectionId y) { }

		public int GetHashCode(NetConnectionId obj) { }

	}

	private struct UniqueIdMapping
	{
		public long UniqueId; //Field offset: 0x0
		public short Index; //Field offset: 0x8

	}

	private NetConnection** Buckets; //Field offset: 0x0
	private NetConnection* FreeHead; //Field offset: 0x8
	internal NetConnection* Connections; //Field offset: 0x10
	private UniqueIdMapping* UniqueIdHashes; //Field offset: 0x18
	private short Group; //Field offset: 0x20
	private ulong UsedCount; //Field offset: 0x28
	private ulong FreeCount; //Field offset: 0x30
	private ulong IdsCount; //Field offset: 0x38
	private ulong CapacityAllocated; //Field offset: 0x40
	internal ulong CapacityUsable; //Field offset: 0x48

	public NetConnection* ConnectionsBuffer
	{
		[IsReadOnly]
		 get { } //Length: 8
	}

	public int Count
	{
		[IsReadOnly]
		 get { } //Length: 16
	}

	public int CountUsed
	{
		[IsReadOnly]
		 get { } //Length: 8
	}

	public bool Full
	{
		[IsReadOnly]
		 get { } //Length: 28
	}

	public static NetConnectionMap* Allocate(int capacity, short groupIndex, in NetConfig* config) { }

	private bool ContainsUniqueId(long value, out short groupIndex) { }

	public static void Dispose(ref NetConnectionMap* map, INetPeerGroupCallbacks callbacks) { }

	public NetConnection* Find(NetAddress address) { }

	public NetConnection* Find(NetConnectionId id) { }

	public NetConnection* FindByIndex(int index) { }

	private ulong FindInsertionIndex(long value) { }

	[IsReadOnly]
	public NetConnection* get_ConnectionsBuffer() { }

	[IsReadOnly]
	public int get_Count() { }

	[IsReadOnly]
	public int get_CountUsed() { }

	[IsReadOnly]
	public bool get_Full() { }

	public NetConnection* Insert(NetAddress address, byte[] uniqueId, out NetAddress remappedFrom) { }

	public NetConnection* Remap(NetAddress oldAddress, NetAddress newAddress) { }

	public bool Remove(NetAddress address) { }

	private bool RemoveUniqueId(long value) { }

	private void StoreUniqueId(long value, short groupIndex) { }

	public bool TryFindByIndex(int index, out NetConnection* connection) { }

}

