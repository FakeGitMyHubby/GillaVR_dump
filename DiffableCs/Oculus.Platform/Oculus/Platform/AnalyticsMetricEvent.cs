namespace Oculus.Platform;

public class AnalyticsMetricEvent
{
	public DateTime Timestamp; //Field offset: 0x10
	public string SegmentId; //Field offset: 0x18
	public string MetricName; //Field offset: 0x20
	public AnalyticsMetricType MetricType; //Field offset: 0x28
	public float Value; //Field offset: 0x2C
	public int SequenceNumber; //Field offset: 0x30
	public string BuildVersion; //Field offset: 0x38
	public AnalyticsPosition Position; //Field offset: 0x40

	public AnalyticsMetricEvent() { }

	protected override void Finalize() { }

	public void SetBuildVersion(string value) { }

	public void SetMetricName(string value) { }

	public void SetMetricType(AnalyticsMetricType value) { }

	public void SetPosition(AnalyticsPosition value) { }

	public void SetSegmentId(string value) { }

	public void SetSequenceNumber(int value) { }

	public void SetTimestamp(DateTime value) { }

	public void SetValue(float value) { }

	public string ToJson() { }

}

