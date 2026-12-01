namespace Oculus.Platform;

public class AnalyticsSegmentEvent
{
	public DateTime Timestamp; //Field offset: 0x10
	public string SegmentId; //Field offset: 0x18
	public string SegmentName; //Field offset: 0x20
	public AnalyticsSegmentType SegmentType; //Field offset: 0x28
	public AnalyticsSegmentEventType EventType; //Field offset: 0x2C
	public float Duration; //Field offset: 0x30
	public int SequenceNumber; //Field offset: 0x34
	public string BuildVersion; //Field offset: 0x38
	public AnalyticsSettings Settings; //Field offset: 0x40
	public AnalyticsPosition Position; //Field offset: 0x48

	public AnalyticsSegmentEvent() { }

	protected override void Finalize() { }

	public void SetBuildVersion(string value) { }

	public void SetDuration(float value) { }

	public void SetEventType(AnalyticsSegmentEventType value) { }

	public void SetPosition(AnalyticsPosition value) { }

	public void SetSegmentId(string value) { }

	public void SetSegmentName(string value) { }

	public void SetSegmentType(AnalyticsSegmentType value) { }

	public void SetSequenceNumber(int value) { }

	public void SetSettings(AnalyticsSettings value) { }

	public void SetTimestamp(DateTime value) { }

	public string ToJson() { }

}

