namespace Oculus.Platform.Models;

public class MetricEvent
{
	private string <SegId>k__BackingField; //Field offset: 0x10
	private long <Timestamp>k__BackingField; //Field offset: 0x18
	private long <SeqNum>k__BackingField; //Field offset: 0x20
	private MetricType <MetricType>k__BackingField; //Field offset: 0x28
	private string <MetricName>k__BackingField; //Field offset: 0x30
	private float <Value>k__BackingField; //Field offset: 0x38
	private Position <PositionOptional>k__BackingField; //Field offset: 0x40

	public string MetricName
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public MetricType MetricType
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

	public long SeqNum
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public long Timestamp
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public float Value
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public MetricEvent() { }

	public string get_MetricName() { }

	public MetricType get_MetricType() { }

	public Position get_PositionOptional() { }

	public string get_SegId() { }

	public long get_SeqNum() { }

	public long get_Timestamp() { }

	public float get_Value() { }

	public void set_MetricName(string value) { }

	public void set_MetricType(MetricType value) { }

	public void set_PositionOptional(Position value) { }

	public void set_SegId(string value) { }

	public void set_SeqNum(long value) { }

	public void set_Timestamp(long value) { }

	public void set_Value(float value) { }

	public string ToJson() { }

}

