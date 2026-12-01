namespace Oculus.Platform;

public class MetricEventInput
{
	public string SegId; //Field offset: 0x10
	public long Timestamp; //Field offset: 0x18
	public long SeqNum; //Field offset: 0x20
	public MetricType MetricType; //Field offset: 0x28
	public string MetricName; //Field offset: 0x30
	public float Value; //Field offset: 0x38
	public PositionInput Position; //Field offset: 0x40

	public MetricEventInput() { }

	protected override void Finalize() { }

	public void SetMetricName(string value) { }

	public void SetMetricType(MetricType value) { }

	public void SetPosition(PositionInput value) { }

	public void SetSegId(string value) { }

	public void SetSeqNum(long value) { }

	public void SetTimestamp(long value) { }

	public void SetValue(float value) { }

	public string ToJson() { }

}

