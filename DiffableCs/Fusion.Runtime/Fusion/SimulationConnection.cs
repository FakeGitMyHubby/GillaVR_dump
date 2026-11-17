namespace Fusion;

internal class SimulationConnection
{
	public const int INTEGRATOR_HISTORY_MULT = null; //Field offset: 0x0
	public readonly Simulation Simulation; //Field offset: 0x10
	private Dictionary<NetworkId, NetworkObjectConnectionData> _objects; //Field offset: 0x18
	private Queue<NetworkId> _objectsDestroyed; //Field offset: 0x20
	public PlayerRef Player; //Field offset: 0x28
	public bool AreaOfInterestHasBeenUpdated; //Field offset: 0x2C
	public HashSet<int> AreaOfInterestCells; //Field offset: 0x30
	internal double LastSend; //Field offset: 0x38
	internal int SendCounter; //Field offset: 0x40
	internal TimeSeries _packetRecvDelta; //Field offset: 0x48
	internal Timer _packetRecvDeltaTimer; //Field offset: 0x50
	internal Buffer _inputs; //Field offset: 0x68
	internal TimeSeries _clientOffset; //Field offset: 0x70
	internal Tick _latestTickReceived; //Field offset: 0x78
	internal Tick _latestTickAcknowledged; //Field offset: 0x7C
	internal NetworkInterestedObjectList InterestedObjectList; //Field offset: 0x80
	internal NetConnection* Connection; //Field offset: 0x88
	internal NetConnectionId ConnectionId; //Field offset: 0x90
	public Queue<SimulationMessagePacketData> MessagesOutV2; //Field offset: 0x98
	public ulong MessagesOutSequenceV2; //Field offset: 0xA0
	public ulong MessagesInSequenceV2; //Field offset: 0xA8
	public DualChannelPriorityQueue<ValueTuple<SimulationMessage, int>> MessagesInV2; //Field offset: 0xB0

	public int ConnectionIndex
	{
		 get { } //Length: 24
	}

	public int DestroysPending
	{
		 get { } //Length: 72
	}

	internal SimulationConnection(Simulation simulation) { }

	public bool AddAlwaysInterested(NetworkObjectMeta meta) { }

	public bool DestroyedNextId(out NetworkId id) { }

	public void EnqueueMessage(in SimulationMessage msg) { }

	public void EnqueueMessage(SimulationMessage msg, int tick, ulong sequence) { }

	public void Free(Simulation simulation) { }

	public int get_ConnectionIndex() { }

	public int get_DestroysPending() { }

	public NetworkObjectConnectionData GetObjectData(NetworkId id, bool create, bool allowFail = null) { }

	public void InputReceiveDelta(Tick tick, double receive, double expected) { }

	public bool ObjectData_CreateConfirmed(NetworkObjectMeta meta, bool force = null) { }

	public void ObjectData_Destroyed(NetworkId id, bool force = null) { }

	public Nullable<bool> ObjectData_IsCreateUnconfirmed(NetworkId id) { }

	public Nullable<bool> ObjectData_IsDestroyUnconfirmedOrPending(NetworkId id) { }

	public void ObjectData_Remove(SimulationConnection sc, NetworkId id) { }

	public static PlayerRef op_Implicit(SimulationConnection c) { }

	public void PacketReceiveDelta() { }

	public bool RemoveAlwaysInterested(NetworkObjectMeta meta) { }

	public void RequeueMessage(SimulationMessage msg, int tick, ulong sequence) { }

	public void ResetTimeFeedback() { }

	public void SetActive(NetworkObjectConnectionData data, NetworkObjectMeta meta) { }

	public void SetIdle(NetworkObjectConnectionData data) { }

	public bool TryGetObjectData(NetworkId id, out NetworkObjectConnectionData data) { }

}

