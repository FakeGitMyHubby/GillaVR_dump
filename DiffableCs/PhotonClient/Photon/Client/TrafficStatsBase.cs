namespace Photon.Client;

public class TrafficStatsBase
{
	private long <BytesIn>k__BackingField; //Field offset: 0x10
	private long <BytesOut>k__BackingField; //Field offset: 0x18
	private int <PackagesIn>k__BackingField; //Field offset: 0x20
	private int <PackagesOut>k__BackingField; //Field offset: 0x24
	private int <UdpFragmentsIn>k__BackingField; //Field offset: 0x28
	private int <UdpFragmentsOut>k__BackingField; //Field offset: 0x2C
	private int <UdpUnreliableCommandsSent>k__BackingField; //Field offset: 0x30
	private int <UdpReliableCommandsSent>k__BackingField; //Field offset: 0x34
	private int <UdpReliableCommandsResent>k__BackingField; //Field offset: 0x38
	private int <UdpReliableCommandsInFlight>k__BackingField; //Field offset: 0x3C
	private int <DispatchIncomingCommandsCalls>k__BackingField; //Field offset: 0x40
	private int <SendOutgoingCommandsCalls>k__BackingField; //Field offset: 0x44
	private long <RoundtripTime>k__BackingField; //Field offset: 0x48
	private long <RoundtripTimeVariance>k__BackingField; //Field offset: 0x50
	private long <LastRoundtripTime>k__BackingField; //Field offset: 0x58

	public long BytesIn
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public long BytesOut
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public int DispatchIncomingCommandsCalls
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public virtual long LastRoundtripTime
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public int PackagesIn
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public int PackagesOut
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public virtual long RoundtripTime
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public virtual long RoundtripTimeVariance
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public int SendOutgoingCommandsCalls
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public int UdpFragmentsIn
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public int UdpFragmentsOut
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public int UdpReliableCommandsInFlight
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public int UdpReliableCommandsResent
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public int UdpReliableCommandsSent
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public int UdpUnreliableCommandsSent
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public TrafficStatsBase(TrafficStatsBase origin = null) { }

	public TrafficStatsBase() { }

	public long get_BytesIn() { }

	public long get_BytesOut() { }

	public int get_DispatchIncomingCommandsCalls() { }

	public virtual long get_LastRoundtripTime() { }

	public int get_PackagesIn() { }

	public int get_PackagesOut() { }

	public virtual long get_RoundtripTime() { }

	public virtual long get_RoundtripTimeVariance() { }

	public int get_SendOutgoingCommandsCalls() { }

	public int get_UdpFragmentsIn() { }

	public int get_UdpFragmentsOut() { }

	public int get_UdpReliableCommandsInFlight() { }

	public int get_UdpReliableCommandsResent() { }

	public int get_UdpReliableCommandsSent() { }

	public int get_UdpUnreliableCommandsSent() { }

	internal void set_BytesIn(long value) { }

	internal void set_BytesOut(long value) { }

	internal void set_DispatchIncomingCommandsCalls(int value) { }

	internal virtual void set_LastRoundtripTime(long value) { }

	internal void set_PackagesIn(int value) { }

	internal void set_PackagesOut(int value) { }

	internal virtual void set_RoundtripTime(long value) { }

	internal virtual void set_RoundtripTimeVariance(long value) { }

	internal void set_SendOutgoingCommandsCalls(int value) { }

	internal void set_UdpFragmentsIn(int value) { }

	internal void set_UdpFragmentsOut(int value) { }

	internal void set_UdpReliableCommandsInFlight(int value) { }

	internal void set_UdpReliableCommandsResent(int value) { }

	internal void set_UdpReliableCommandsSent(int value) { }

	internal void set_UdpUnreliableCommandsSent(int value) { }

}

