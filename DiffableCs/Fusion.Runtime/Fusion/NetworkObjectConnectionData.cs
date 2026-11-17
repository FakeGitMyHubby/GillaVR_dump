namespace Fusion;

[GenerateIntrusiveLinkedList("_node")]
internal class NetworkObjectConnectionData
{
	private class DebuggerProxy
	{
		[DebuggerBrowsable(3)]
		public readonly NetworkObjectConnectionData[] Items; //Field offset: 0x10

		public DebuggerProxy(List list) { }

	}

	private IntrusiveLinkedListNode<NetworkObjectConnectionData> _node; //Field offset: 0x10
	public NetworkId Id; //Field offset: 0x20
	public int PriorityLevel; //Field offset: 0x24
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private NetworkObjectConnectionDataStatus <Status>k__BackingField; //Field offset: 0x28
	private Tick _tickAcknowledged; //Field offset: 0x2C
	private Tick _tickSent; //Field offset: 0x30
	public NetworkObjectConnectionDataFlags Flags; //Field offset: 0x34
	public Tick TickMin; //Field offset: 0x38
	public ulong Filter; //Field offset: 0x40
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private NetworkObjectHeaderPlayerDataFlags <PlayerFlags>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private ChangeTick <PlayerFlagsChangeTick>k__BackingField; //Field offset: 0x4C

	public NetworkObjectHeaderPlayerDataFlags PlayerFlags
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public ChangeTick PlayerFlagsChangeTick
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public NetworkObjectConnectionDataStatus Status
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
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

	[CompilerGenerated]
	public NetworkObjectHeaderPlayerDataFlags get_PlayerFlags() { }

	[CompilerGenerated]
	public ChangeTick get_PlayerFlagsChangeTick() { }

	[CompilerGenerated]
	public NetworkObjectConnectionDataStatus get_Status() { }

	public Tick get_TickAcknowledged() { }

	public Tick get_TickSent() { }

	[CompilerGenerated]
	private void set_PlayerFlags(NetworkObjectHeaderPlayerDataFlags value) { }

	[CompilerGenerated]
	private void set_PlayerFlagsChangeTick(ChangeTick value) { }

	[CompilerGenerated]
	private void set_Status(NetworkObjectConnectionDataStatus value) { }

	public void SetPlayerFlag(NetworkObjectHeaderPlayerDataFlags flags, Simulation simulation) { }

	public void SetStatus(SimulationConnection sc, NetworkObjectConnectionDataStatus status, string caller = null) { }

	public void SetTickAck(SimulationConnection sc, Tick tick, string caller = null) { }

	public void SetTickSent(SimulationConnection sc, Tick tick, string extraLogMessagePleaseDoNotAlloc = null, string caller = null) { }

}

