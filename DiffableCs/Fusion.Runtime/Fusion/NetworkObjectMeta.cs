namespace Fusion;

[GenerateIntrusiveLinkedList("_nodeAreaOfInterest")]
[GenerateIntrusiveLinkedList("_nodeMigration")]
public class NetworkObjectMeta
{
	[DebuggerTypeProxy(typeof(DebuggerProxy))]
	internal struct AreaOfInterestList : Action<ReviewItemResponse>, T
	{
		[CompilerGenerated]
		[UnsafeValueType]
		public struct <_padding>e__FixedBuffer
		{
			public int FixedElementField; //Field offset: 0x0

		}

		private int _count; //Field offset: 0x0
		public NetworkObjectMeta Head; //Field offset: 0x8

		public int Count
		{
			 get { } //Length: 8
		}

		public bool IsEmpty
		{
			 get { } //Length: 16
		}

		public NetworkObjectMeta Tail
		{
			 get { } //Length: 24
		}

		public void AddFirst(NetworkObjectMeta item) { }

		public void AddLast(NetworkObjectMeta item) { }

		private void Fusion.IIntrusiveLinkedList.CopyTo(Array array, int index) { }

		public int get_Count() { }

		public bool get_IsEmpty() { }

		public NetworkObjectMeta get_Tail() { }

		public bool IsInListSlow(NetworkObjectMeta item) { }

		public NetworkObjectMeta Next(NetworkObjectMeta item) { }

		public NetworkObjectMeta Prev(NetworkObjectMeta item) { }

		public bool Remove(NetworkObjectMeta item) { }

		public NetworkObjectMeta RemoveFirst() { }

		public NetworkObjectMeta[] ToArray() { }

		public bool TryPeekFirst(out NetworkObjectMeta result) { }

		public bool TryRemoveFirst(out NetworkObjectMeta result) { }

		private void ValidateNodeClear(NetworkObjectMeta item) { }

		private void ValidateNodeSet(NetworkObjectMeta item) { }

	}

	private class DebuggerProxy
	{
		[DebuggerBrowsable(3)]
		public readonly NetworkObjectMeta[] Items; //Field offset: 0x10

		public DebuggerProxy(MigrationList list) { }

	}

	internal const int PRIORITY_LEVEL_COUNT = null; //Field offset: 0x0
	internal const int PRIORITY_LEVEL_LOW = null; //Field offset: 0x0
	internal const int PRIORITY_LEVEL_MED = null; //Field offset: 0x0
	internal const int PRIORITY_LEVEL_HIGH = null; //Field offset: 0x0
	internal const int PRIORITY_LEVEL_PLAYER = null; //Field offset: 0x0
	internal const int PRIORITY_IDLE = null; //Field offset: 0x0
	internal const int PRIORITY_LEVEL_LOWEST = null; //Field offset: 0x0
	private Simulation _simulation; //Field offset: 0x10
	private ChangeTick* _changes; //Field offset: 0x18
	private NetworkObjectHeaderSnapshot _shadow; //Field offset: 0x20
	private NetworkObjectHeaderSnapshot _renderOrReceived; //Field offset: 0x28
	private NetworkObjectHeaderSnapshot _previous; //Field offset: 0x30
	private NetworkObjectHeaderSnapshot _migration; //Field offset: 0x38
	private NetworkObjectHeaderSnapshotList _snapshots; //Field offset: 0x40
	private NetworkObjectHeaderSnapshot[] _snapshotsByIndex; //Field offset: 0x58
	private Nullable<Tick> _snapshotsByIndexLatest; //Field offset: 0x60
	private Timeline _timeline; //Field offset: 0x68
	internal InterpolationParams LocalInterpolationParams; //Field offset: 0x70
	internal InterpolationParams RemoteInterpolationParams; //Field offset: 0x88
	internal double LastGlobalRemoteTime; //Field offset: 0xA0
	private IntrusiveLinkedListNode<NetworkObjectMeta> _nodeAreaOfInterest; //Field offset: 0xA8
	private IntrusiveLinkedListNode<NetworkObjectMeta> _nodeMigration; //Field offset: 0xB8
	internal Nullable<Tick> InitialTick; //Field offset: 0xC8
	internal Tick ScannedTick; //Field offset: 0xD0
	internal ChangeTick ChangedTick; //Field offset: 0xD4
	internal int AreaOfInterestCell; //Field offset: 0xD8
	internal NetworkObjectMetaFlags LocalFlags; //Field offset: 0xDC
	internal NetworkObjectHeaderPlayerDataFlags PlayerFlags; //Field offset: 0xE0
	private int* _ptr; //Field offset: 0xE8
	internal NetworkObject Instance; //Field offset: 0xF0
	internal short WordCount; //Field offset: 0xF8
	internal short BehaviourCount; //Field offset: 0xFA
	internal NetworkObjectTypeDescriptor TypeDescriptor; //Field offset: 0x100

	internal Span<int> BehaviourChangedTickArray
	{
		 get { } //Length: 204
	}

	internal Span<ChangeTick> Changes
	{
		 get { } //Length: 120
	}

	internal ChangeTick* ChangesRaw
	{
		 get { } //Length: 52
	}

	internal Span<int> Data
	{
		 get { } //Length: 184
	}

	public NetworkObjectHeaderFlags Flags
	{
		 get { } //Length: 12
	}

	internal bool HasMainTRSP
	{
		 get { } //Length: 40
	}

	internal bool HasNetworkedState
	{
		 get { } //Length: 44
	}

	internal bool HasSnapshots
	{
		 get { } //Length: 16
	}

	internal NetworkObjectHeader Header
	{
		 get { } //Length: 8
	}

	public NetworkId Id
	{
		 get { } //Length: 12
	}

	public PlayerRef InputAuthority
	{
		 get { } //Length: 12
	}

	internal bool IsInAreaOfInterestList
	{
		 get { } //Length: 80
	}

	internal bool IsInMigrationList
	{
		 get { } //Length: 80
	}

	internal bool IsObject
	{
		 get { } //Length: 20
	}

	internal bool IsStruct
	{
		 get { } //Length: 16
	}

	internal bool IsValid
	{
		 get { } //Length: 16
	}

	internal NetworkTRSPData MainTRSPData
	{
		 get { } //Length: 120
	}

	internal NetworkObjectHeaderSnapshotRef Migration
	{
		 get { } //Length: 68
	}

	public NetworkObjectNestingKey NestingKey
	{
		 get { } //Length: 12
	}

	public NetworkId NestingRoot
	{
		 get { } //Length: 12
	}

	internal NetworkObjectHeaderSnapshotRef Previous
	{
		 get { } //Length: 68
	}

	internal Span<int> Raw
	{
		 get { } //Length: 84
	}

	internal int* RawPtr
	{
		 get { } //Length: 8
	}

	internal NetworkObjectHeaderSnapshotRef Render
	{
		 get { } //Length: 68
	}

	internal NetworkObjectHeaderSnapshotRef Shadow
	{
		 get { } //Length: 64
	}

	internal NetworkObjectHeaderSnapshotRef SnapshotLatest
	{
		 get { } //Length: 8
	}

	internal PlayerRef StateAuthority
	{
		 get { } //Length: 12
		[Obsolete("Don't call the setter on this, call Simulation.SetStateAuthority() instead")]
		 set { } //Length: 12
	}

	internal Timeline Timeline
	{
		 get { } //Length: 304
	}

	public NetworkObjectTypeId Type
	{
		 get { } //Length: 12
	}

	public NetworkObjectMeta() { }

	internal void AddLatestSnapshotToTimeline() { }

	internal void AddLatestSnapshotToTimelineFast(double tickDelta) { }

	internal static int DecodePriorityLevel(int level) { }

	internal static int EncodePriorityLevel(int level) { }

	internal NetworkObjectHeaderSnapshot FindSnapshot(Tick tick) { }

	internal Span<int> get_BehaviourChangedTickArray() { }

	internal Span<ChangeTick> get_Changes() { }

	internal ChangeTick* get_ChangesRaw() { }

	internal Span<int> get_Data() { }

	public NetworkObjectHeaderFlags get_Flags() { }

	internal bool get_HasMainTRSP() { }

	internal bool get_HasNetworkedState() { }

	internal bool get_HasSnapshots() { }

	internal NetworkObjectHeader get_Header() { }

	public NetworkId get_Id() { }

	public PlayerRef get_InputAuthority() { }

	internal bool get_IsInAreaOfInterestList() { }

	internal bool get_IsInMigrationList() { }

	internal bool get_IsObject() { }

	internal bool get_IsStruct() { }

	internal bool get_IsValid() { }

	internal NetworkTRSPData get_MainTRSPData() { }

	internal NetworkObjectHeaderSnapshotRef get_Migration() { }

	public NetworkObjectNestingKey get_NestingKey() { }

	public NetworkId get_NestingRoot() { }

	internal NetworkObjectHeaderSnapshotRef get_Previous() { }

	internal Span<int> get_Raw() { }

	internal int* get_RawPtr() { }

	internal NetworkObjectHeaderSnapshotRef get_Render() { }

	internal NetworkObjectHeaderSnapshotRef get_Shadow() { }

	internal NetworkObjectHeaderSnapshotRef get_SnapshotLatest() { }

	internal PlayerRef get_StateAuthority() { }

	internal Timeline get_Timeline() { }

	public NetworkObjectTypeId get_Type() { }

	internal Span<int> GetBehaviourChangedTickArray(NetworkObjectHeaderSnapshotRef snapshot) { }

	internal int* GetBehaviourPtr(NetworkBehaviour behaviour) { }

	private NetworkObjectHeaderSnapshot GetFirstShadowSnapshot() { }

	internal Tick GetMaxBehaviourChangedTick(NetworkObjectHeaderSnapshotRef snapshot) { }

	internal Tick GetMaxBehaviourChangedTick() { }

	private NetworkObjectHeaderSnapshot GetSnapshot(bool copyState) { }

	internal T GetStructData() { }

	internal static bool IsActive(int level) { }

	internal static bool IsIdle(int level) { }

	internal void LinkInstance(NetworkObject instance) { }

	internal NetworkObjectHeaderSnapshotRef NextSnapshot(Tick tick, bool copyInitialState = null) { }

	internal void PoolInit(Simulation simulation, in NetworkObjectHeader header) { }

	internal void PoolReset(Simulation simulation) { }

	internal void ResetMigrationSnapshot() { }

	[Obsolete("Don't call the setter on this, call Simulation.SetStateAuthority() instead")]
	internal void set_StateAuthority(PlayerRef value) { }

	internal void SetChangedTick(ChangeTick tick, string member = null) { }

	public override string ToString() { }

	internal bool TryFindSnapshot(Tick tick, out NetworkObjectHeaderSnapshot snapshot) { }

	internal void UnlinkInstance(NetworkObject instance) { }

}

