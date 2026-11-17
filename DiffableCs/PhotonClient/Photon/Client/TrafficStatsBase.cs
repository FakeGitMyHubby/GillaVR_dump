namespace Photon.Client;

public class TrafficStatsBase
{
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private long <BytesIn>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private long <BytesOut>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private int <PackagesIn>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private int <PackagesOut>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private int <UdpFragmentsIn>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private int <UdpFragmentsOut>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private int <UdpUnreliableCommandsSent>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private int <UdpReliableCommandsSent>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private int <UdpReliableCommandsResent>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private int <UdpReliableCommandsInFlight>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private int <DispatchIncomingCommandsCalls>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private int <SendOutgoingCommandsCalls>k__BackingField; //Field offset: 0x44
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private long <RoundtripTime>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private long <RoundtripTimeVariance>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private long <LastRoundtripTime>k__BackingField; //Field offset: 0x58

	public long BytesIn
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	public long BytesOut
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	public int DispatchIncomingCommandsCalls
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	public virtual long LastRoundtripTime
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	public int PackagesIn
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	public int PackagesOut
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	public virtual long RoundtripTime
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	public virtual long RoundtripTimeVariance
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	public int SendOutgoingCommandsCalls
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	public int UdpFragmentsIn
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	public int UdpFragmentsOut
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	public int UdpReliableCommandsInFlight
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	public int UdpReliableCommandsResent
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	public int UdpReliableCommandsSent
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	public int UdpUnreliableCommandsSent
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	public TrafficStatsBase(TrafficStatsBase origin = null) { }

	public TrafficStatsBase() { }

	[CompilerGenerated]
	public long get_BytesIn() { }

	[CompilerGenerated]
	public long get_BytesOut() { }

	[CompilerGenerated]
	public int get_DispatchIncomingCommandsCalls() { }

	[CompilerGenerated]
	public virtual long get_LastRoundtripTime() { }

	[CompilerGenerated]
	public int get_PackagesIn() { }

	[CompilerGenerated]
	public int get_PackagesOut() { }

	[CompilerGenerated]
	public virtual long get_RoundtripTime() { }

	[CompilerGenerated]
	public virtual long get_RoundtripTimeVariance() { }

	[CompilerGenerated]
	public int get_SendOutgoingCommandsCalls() { }

	[CompilerGenerated]
	public int get_UdpFragmentsIn() { }

	[CompilerGenerated]
	public int get_UdpFragmentsOut() { }

	[CompilerGenerated]
	public int get_UdpReliableCommandsInFlight() { }

	[CompilerGenerated]
	public int get_UdpReliableCommandsResent() { }

	[CompilerGenerated]
	public int get_UdpReliableCommandsSent() { }

	[CompilerGenerated]
	public int get_UdpUnreliableCommandsSent() { }

	[CompilerGenerated]
	internal void set_BytesIn(long value) { }

	[CompilerGenerated]
	internal void set_BytesOut(long value) { }

	[CompilerGenerated]
	internal void set_DispatchIncomingCommandsCalls(int value) { }

	[CompilerGenerated]
	internal virtual void set_LastRoundtripTime(long value) { }

	[CompilerGenerated]
	internal void set_PackagesIn(int value) { }

	[CompilerGenerated]
	internal void set_PackagesOut(int value) { }

	[CompilerGenerated]
	internal virtual void set_RoundtripTime(long value) { }

	[CompilerGenerated]
	internal virtual void set_RoundtripTimeVariance(long value) { }

	[CompilerGenerated]
	internal void set_SendOutgoingCommandsCalls(int value) { }

	[CompilerGenerated]
	internal void set_UdpFragmentsIn(int value) { }

	[CompilerGenerated]
	internal void set_UdpFragmentsOut(int value) { }

	[CompilerGenerated]
	internal void set_UdpReliableCommandsInFlight(int value) { }

	[CompilerGenerated]
	internal void set_UdpReliableCommandsResent(int value) { }

	[CompilerGenerated]
	internal void set_UdpReliableCommandsSent(int value) { }

	[CompilerGenerated]
	internal void set_UdpUnreliableCommandsSent(int value) { }

}

