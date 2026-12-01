namespace Fusion;

internal class NetworkObjectConnectionData
{
	private class DebuggerProxy
	{
		public readonly NetworkObjectConnectionData[] Items; //Field offset: 0x10

		public DebuggerProxy(List list) { }

	}

	private IntrusiveLinkedListNode<NetworkObjectConnectionData> _node; //Field offset: 0x10
	public NetworkId Id; //Field offset: 0x20
	public int PriorityLevel; //Field offset: 0x24
	private NetworkObjectConnectionDataStatus <Status>k__BackingField; //Field offset: 0x28
	private Tick _tickAcknowledged; //Field offset: 0x2C
	private Tick _tickSent; //Field offset: 0x30
	public NetworkObjectConnectionDataFlags Flags; //Field offset: 0x34
	public Tick TickMin; //Field offset: 0x38
	public ulong Filter; //Field offset: 0x40
	private NetworkObjectHeaderPlayerDataFlags <PlayerFlags>k__BackingField; //Field offset: 0x48
	private ChangeTick <PlayerFlagsChangeTick>k__BackingField; //Field offset: 0x4C

	public NetworkObjectHeaderPlayerDataFlags PlayerFlags
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public ChangeTick PlayerFlagsChangeTick
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public NetworkObjectConnectionDataStatus Status
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public Tick TickAcknowledged
	{
		 get { } //Length: 8
	}

	public Tick TickSent
	{
		 get { } //Length: 8
	}

	public NetworkObjectConnectionData() { }

	public void ClearPlayerFlag(NetworkObjectHeaderPlayerDataFlags flags, Simulation simulation) { }

	public NetworkObjectHeaderPlayerDataFlags get_PlayerFlags() { }

	public ChangeTick get_PlayerFlagsChangeTick() { }

	public NetworkObjectConnectionDataStatus get_Status() { }

	public Tick get_TickAcknowledged() { }

	public Tick get_TickSent() { }

	private void set_PlayerFlags(NetworkObjectHeaderPlayerDataFlags value) { }

	private void set_PlayerFlagsChangeTick(ChangeTick value) { }

	private void set_Status(NetworkObjectConnectionDataStatus value) { }

	public void SetPlayerFlag(NetworkObjectHeaderPlayerDataFlags flags, Simulation simulation) { }

	public void SetStatus(SimulationConnection sc, NetworkObjectConnectionDataStatus status, string caller = null) { }

	public void SetTickAck(SimulationConnection sc, Tick tick, string caller = null) { }

	public void SetTickSent(SimulationConnection sc, Tick tick, string extraLogMessagePleaseDoNotAlloc = null, string caller = null) { }

}

