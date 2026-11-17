namespace Oculus.Platform.Models;

[Preserve]
public class LeaderboardEntry
{
	[CompilerGenerated]
	private string <DisplayScore>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private byte[] <ExtraData>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private ulong <ID>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private int <Rank>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private long <Score>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private SupplementaryMetric <SupplementaryMetricOptional>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private DateTime <Timestamp>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private User <User>k__BackingField; //Field offset: 0x48

	[JsonProperty("display_score")]
	[Preserve]
	public string DisplayScore
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("extra_data_base64")]
	[Preserve]
	public byte[] ExtraData
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonConverter(typeof(UInt64EmptyStringConverter))]
	[JsonProperty("id")]
	[Preserve]
	public ulong ID
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("rank")]
	[Preserve]
	public int Rank
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("score")]
	[Preserve]
	public long Score
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("supplementary_metric")]
	[Preserve]
	public SupplementaryMetric SupplementaryMetricOptional
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonConverter(typeof(UnixDateTimeConverter))]
	[JsonProperty("timestamp")]
	[Preserve]
	public DateTime Timestamp
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("user")]
	[Preserve]
	public User User
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public LeaderboardEntry() { }

	[CompilerGenerated]
	public string get_DisplayScore() { }

	[CompilerGenerated]
	public byte[] get_ExtraData() { }

	[CompilerGenerated]
	public ulong get_ID() { }

	[CompilerGenerated]
	public int get_Rank() { }

	[CompilerGenerated]
	public long get_Score() { }

	[CompilerGenerated]
	public SupplementaryMetric get_SupplementaryMetricOptional() { }

	[CompilerGenerated]
	public DateTime get_Timestamp() { }

	[CompilerGenerated]
	public User get_User() { }

	[CompilerGenerated]
	public void set_DisplayScore(string value) { }

	[CompilerGenerated]
	public void set_ExtraData(byte[] value) { }

	[CompilerGenerated]
	public void set_ID(ulong value) { }

	[CompilerGenerated]
	public void set_Rank(int value) { }

	[CompilerGenerated]
	public void set_Score(long value) { }

	[CompilerGenerated]
	public void set_SupplementaryMetricOptional(SupplementaryMetric value) { }

	[CompilerGenerated]
	public void set_Timestamp(DateTime value) { }

	[CompilerGenerated]
	public void set_User(User value) { }

	public string ToJson() { }

}

