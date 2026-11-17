namespace Photon.Client;

public class TrafficStatsDelta : TrafficStatsBase
{
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private long <RoundtripTime>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private long <RoundtripTimeVariance>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private long <LastRoundtripTime>k__BackingField; //Field offset: 0x70
	public long DeltaTime; //Field offset: 0x78
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private long <ReferenceRoundtripTime>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private long <ReferenceRoundtripTimeVariance>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private long <LaterRoundtripTime>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private long <LaterRoundtripTimeVariance>k__BackingField; //Field offset: 0x98

	public override long LastRoundtripTime
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	public long LaterRoundtripTime
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public long LaterRoundtripTimeVariance
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public long ReferenceRoundtripTime
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public long ReferenceRoundtripTimeVariance
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override long RoundtripTime
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	public override long RoundtripTimeVariance
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	public TrafficStatsDelta(TrafficStatsSnapshot reference, TrafficStats now) { }

	public TrafficStatsDelta(TrafficStatsSnapshot reference, TrafficStatsSnapshot now) { }

	internal TrafficStatsDelta(TrafficStatsBase reference, TrafficStatsBase now) { }

	[CompilerGenerated]
	public override long get_LastRoundtripTime() { }

	[CompilerGenerated]
	public long get_LaterRoundtripTime() { }

	[CompilerGenerated]
	public long get_LaterRoundtripTimeVariance() { }

	[CompilerGenerated]
	public long get_ReferenceRoundtripTime() { }

	[CompilerGenerated]
	public long get_ReferenceRoundtripTimeVariance() { }

	[CompilerGenerated]
	public override long get_RoundtripTime() { }

	[CompilerGenerated]
	public override long get_RoundtripTimeVariance() { }

	[CompilerGenerated]
	internal override void set_LastRoundtripTime(long value) { }

	[CompilerGenerated]
	public void set_LaterRoundtripTime(long value) { }

	[CompilerGenerated]
	public void set_LaterRoundtripTimeVariance(long value) { }

	[CompilerGenerated]
	public void set_ReferenceRoundtripTime(long value) { }

	[CompilerGenerated]
	public void set_ReferenceRoundtripTimeVariance(long value) { }

	[CompilerGenerated]
	internal override void set_RoundtripTime(long value) { }

	[CompilerGenerated]
	internal override void set_RoundtripTimeVariance(long value) { }

	public override string ToString() { }

	public string ToString(bool udpValues = null, bool rttValues = null, bool callValues = null) { }

}

