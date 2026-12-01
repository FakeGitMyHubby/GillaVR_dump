namespace Photon.Client;

public class TrafficStatsDelta : TrafficStatsBase
{
	private long <RoundtripTime>k__BackingField; //Field offset: 0x60
	private long <RoundtripTimeVariance>k__BackingField; //Field offset: 0x68
	private long <LastRoundtripTime>k__BackingField; //Field offset: 0x70
	public long DeltaTime; //Field offset: 0x78
	private long <ReferenceRoundtripTime>k__BackingField; //Field offset: 0x80
	private long <ReferenceRoundtripTimeVariance>k__BackingField; //Field offset: 0x88
	private long <LaterRoundtripTime>k__BackingField; //Field offset: 0x90
	private long <LaterRoundtripTimeVariance>k__BackingField; //Field offset: 0x98

	public override long LastRoundtripTime
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public long LaterRoundtripTime
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public long LaterRoundtripTimeVariance
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public long ReferenceRoundtripTime
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public long ReferenceRoundtripTimeVariance
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public override long RoundtripTime
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public override long RoundtripTimeVariance
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public TrafficStatsDelta(TrafficStatsSnapshot reference, TrafficStats now) { }

	public TrafficStatsDelta(TrafficStatsSnapshot reference, TrafficStatsSnapshot now) { }

	internal TrafficStatsDelta(TrafficStatsBase reference, TrafficStatsBase now) { }

	public override long get_LastRoundtripTime() { }

	public long get_LaterRoundtripTime() { }

	public long get_LaterRoundtripTimeVariance() { }

	public long get_ReferenceRoundtripTime() { }

	public long get_ReferenceRoundtripTimeVariance() { }

	public override long get_RoundtripTime() { }

	public override long get_RoundtripTimeVariance() { }

	internal override void set_LastRoundtripTime(long value) { }

	public void set_LaterRoundtripTime(long value) { }

	public void set_LaterRoundtripTimeVariance(long value) { }

	public void set_ReferenceRoundtripTime(long value) { }

	public void set_ReferenceRoundtripTimeVariance(long value) { }

	internal override void set_RoundtripTime(long value) { }

	internal override void set_RoundtripTimeVariance(long value) { }

	public override string ToString() { }

	public string ToString(bool udpValues = null, bool rttValues = null, bool callValues = null) { }

}

