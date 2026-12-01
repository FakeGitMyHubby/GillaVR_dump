namespace Oculus.Platform.Models;

public class LeaderboardEntry
{
	private string <DisplayScore>k__BackingField; //Field offset: 0x10
	private byte[] <ExtraData>k__BackingField; //Field offset: 0x18
	private ulong <ID>k__BackingField; //Field offset: 0x20
	private int <Rank>k__BackingField; //Field offset: 0x28
	private long <Score>k__BackingField; //Field offset: 0x30
	private SupplementaryMetric <SupplementaryMetricOptional>k__BackingField; //Field offset: 0x38
	private DateTime <Timestamp>k__BackingField; //Field offset: 0x40
	private User <User>k__BackingField; //Field offset: 0x48

	public string DisplayScore
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public byte[] ExtraData
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public ulong ID
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int Rank
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public long Score
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public SupplementaryMetric SupplementaryMetricOptional
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public DateTime Timestamp
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public User User
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public LeaderboardEntry() { }

	public string get_DisplayScore() { }

	public byte[] get_ExtraData() { }

	public ulong get_ID() { }

	public int get_Rank() { }

	public long get_Score() { }

	public SupplementaryMetric get_SupplementaryMetricOptional() { }

	public DateTime get_Timestamp() { }

	public User get_User() { }

	public void set_DisplayScore(string value) { }

	public void set_ExtraData(byte[] value) { }

	public void set_ID(ulong value) { }

	public void set_Rank(int value) { }

	public void set_Score(long value) { }

	public void set_SupplementaryMetricOptional(SupplementaryMetric value) { }

	public void set_Timestamp(DateTime value) { }

	public void set_User(User value) { }

	public string ToJson() { }

}

