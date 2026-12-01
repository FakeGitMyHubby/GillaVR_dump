namespace Oculus.Platform.Models;

public class SegmentEvent
{
	private string <SegId>k__BackingField; //Field offset: 0x10
	private long <Timestamp>k__BackingField; //Field offset: 0x18
	private long <SeqNum>k__BackingField; //Field offset: 0x20
	private SegmentType <SegType>k__BackingField; //Field offset: 0x28
	private string <MatchId>k__BackingField; //Field offset: 0x30
	private SegmentEventType <EventType>k__BackingField; //Field offset: 0x38
	private Position <PositionOptional>k__BackingField; //Field offset: 0x40
	private SegmentSettings <SettingsOptional>k__BackingField; //Field offset: 0x48
	private float <DurationS>k__BackingField; //Field offset: 0x50
	private string <SegName>k__BackingField; //Field offset: 0x58

	public float DurationS
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public SegmentEventType EventType
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string MatchId
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Position PositionOptional
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string SegId
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string SegName
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public SegmentType SegType
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public long SeqNum
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public SegmentSettings SettingsOptional
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public long Timestamp
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public SegmentEvent() { }

	public float get_DurationS() { }

	public SegmentEventType get_EventType() { }

	public string get_MatchId() { }

	public Position get_PositionOptional() { }

	public string get_SegId() { }

	public string get_SegName() { }

	public SegmentType get_SegType() { }

	public long get_SeqNum() { }

	public SegmentSettings get_SettingsOptional() { }

	public long get_Timestamp() { }

	public void set_DurationS(float value) { }

	public void set_EventType(SegmentEventType value) { }

	public void set_MatchId(string value) { }

	public void set_PositionOptional(Position value) { }

	public void set_SegId(string value) { }

	public void set_SegName(string value) { }

	public void set_SegType(SegmentType value) { }

	public void set_SeqNum(long value) { }

	public void set_SettingsOptional(SegmentSettings value) { }

	public void set_Timestamp(long value) { }

	public string ToJson() { }

}

