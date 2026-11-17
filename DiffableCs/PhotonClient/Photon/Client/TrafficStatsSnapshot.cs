namespace Photon.Client;

public class TrafficStatsSnapshot : TrafficStatsBase
{
	public long SnapshotTimestamp; //Field offset: 0x60

	[Obsolete("Use SnapshotTimestamp (without incorrect uppercase Stamp).")]
	public long SnapshotTimeStamp
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public TrafficStatsSnapshot(TrafficStats ts, long timestamp) { }

	public long get_SnapshotTimeStamp() { }

	public void set_SnapshotTimeStamp(long value) { }

}

