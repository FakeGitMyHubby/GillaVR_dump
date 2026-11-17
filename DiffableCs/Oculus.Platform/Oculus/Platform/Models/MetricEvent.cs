namespace Oculus.Platform.Models;

[Preserve]
public class MetricEvent
{
	[CompilerGenerated]
	private string <SegId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private long <Timestamp>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private long <SeqNum>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private MetricType <MetricType>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private string <MetricName>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private float <Value>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private Position <PositionOptional>k__BackingField; //Field offset: 0x40

	[JsonProperty("metric_name")]
	[Preserve]
	public string MetricName
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("metric_type")]
	[Preserve]
	public MetricType MetricType
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("position")]
	[Preserve]
	public Position PositionOptional
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("seg_id")]
	[Preserve]
	public string SegId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("seq_num")]
	[Preserve]
	public long SeqNum
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("timestamp")]
	[Preserve]
	public long Timestamp
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("value")]
	[Preserve]
	public float Value
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public MetricEvent() { }

	[CompilerGenerated]
	public string get_MetricName() { }

	[CompilerGenerated]
	public MetricType get_MetricType() { }

	[CompilerGenerated]
	public Position get_PositionOptional() { }

	[CompilerGenerated]
	public string get_SegId() { }

	[CompilerGenerated]
	public long get_SeqNum() { }

	[CompilerGenerated]
	public long get_Timestamp() { }

	[CompilerGenerated]
	public float get_Value() { }

	[CompilerGenerated]
	public void set_MetricName(string value) { }

	[CompilerGenerated]
	public void set_MetricType(MetricType value) { }

	[CompilerGenerated]
	public void set_PositionOptional(Position value) { }

	[CompilerGenerated]
	public void set_SegId(string value) { }

	[CompilerGenerated]
	public void set_SeqNum(long value) { }

	[CompilerGenerated]
	public void set_Timestamp(long value) { }

	[CompilerGenerated]
	public void set_Value(float value) { }

	public string ToJson() { }

}

