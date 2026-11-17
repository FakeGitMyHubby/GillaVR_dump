namespace Oculus.Platform.Models;

[Preserve]
public class SegmentEvent
{
	[CompilerGenerated]
	private string <SegId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private long <Timestamp>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private long <SeqNum>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private SegmentType <SegType>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private string <MatchId>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private SegmentEventType <EventType>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private Position <PositionOptional>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private SegmentSettings <SettingsOptional>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private float <DurationS>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private string <SegName>k__BackingField; //Field offset: 0x58

	[JsonProperty("duration_s")]
	[Preserve]
	public float DurationS
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("event_type")]
	[Preserve]
	public SegmentEventType EventType
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("match_id")]
	[Preserve]
	public string MatchId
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

	[JsonProperty("seg_name")]
	[Preserve]
	public string SegName
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("seg_type")]
	[Preserve]
	public SegmentType SegType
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

	[JsonProperty("settings")]
	[Preserve]
	public SegmentSettings SettingsOptional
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

	public SegmentEvent() { }

	[CompilerGenerated]
	public float get_DurationS() { }

	[CompilerGenerated]
	public SegmentEventType get_EventType() { }

	[CompilerGenerated]
	public string get_MatchId() { }

	[CompilerGenerated]
	public Position get_PositionOptional() { }

	[CompilerGenerated]
	public string get_SegId() { }

	[CompilerGenerated]
	public string get_SegName() { }

	[CompilerGenerated]
	public SegmentType get_SegType() { }

	[CompilerGenerated]
	public long get_SeqNum() { }

	[CompilerGenerated]
	public SegmentSettings get_SettingsOptional() { }

	[CompilerGenerated]
	public long get_Timestamp() { }

	[CompilerGenerated]
	public void set_DurationS(float value) { }

	[CompilerGenerated]
	public void set_EventType(SegmentEventType value) { }

	[CompilerGenerated]
	public void set_MatchId(string value) { }

	[CompilerGenerated]
	public void set_PositionOptional(Position value) { }

	[CompilerGenerated]
	public void set_SegId(string value) { }

	[CompilerGenerated]
	public void set_SegName(string value) { }

	[CompilerGenerated]
	public void set_SegType(SegmentType value) { }

	[CompilerGenerated]
	public void set_SeqNum(long value) { }

	[CompilerGenerated]
	public void set_SettingsOptional(SegmentSettings value) { }

	[CompilerGenerated]
	public void set_Timestamp(long value) { }

	public string ToJson() { }

}

