namespace Oculus.Platform;

[Preserve]
public class AnalyticsSegmentEvent
{
	[JsonConverter(typeof(UnixDateTimeConverter))]
	[JsonProperty("timestamp")]
	[Preserve]
	public DateTime Timestamp; //Field offset: 0x10
	[JsonProperty("segment_id")]
	[Preserve]
	public string SegmentId; //Field offset: 0x18
	[JsonProperty("segment_name")]
	[Preserve]
	public string SegmentName; //Field offset: 0x20
	[JsonConverter(typeof(EnumDescriptionConverter`1<Oculus.Platform.AnalyticsSegmentType>))]
	[JsonProperty("segment_type")]
	[Preserve]
	public AnalyticsSegmentType SegmentType; //Field offset: 0x28
	[JsonConverter(typeof(EnumDescriptionConverter`1<Oculus.Platform.AnalyticsSegmentEventType>))]
	[JsonProperty("event_type")]
	[Preserve]
	public AnalyticsSegmentEventType EventType; //Field offset: 0x2C
	[JsonProperty("duration")]
	[Preserve]
	public float Duration; //Field offset: 0x30
	[JsonProperty("sequence_number")]
	[Preserve]
	public int SequenceNumber; //Field offset: 0x34
	[JsonProperty("build_version")]
	[Preserve]
	public string BuildVersion; //Field offset: 0x38
	[JsonProperty("settings")]
	[Preserve]
	public AnalyticsSettings Settings; //Field offset: 0x40
	[JsonProperty("position")]
	[Preserve]
	public AnalyticsPosition Position; //Field offset: 0x48

	[Preserve]
	public AnalyticsSegmentEvent() { }

	protected override void Finalize() { }

	[Preserve]
	public void SetBuildVersion(string value) { }

	[Preserve]
	public void SetDuration(float value) { }

	[Preserve]
	public void SetEventType(AnalyticsSegmentEventType value) { }

	[Preserve]
	public void SetPosition(AnalyticsPosition value) { }

	[Preserve]
	public void SetSegmentId(string value) { }

	[Preserve]
	public void SetSegmentName(string value) { }

	[Preserve]
	public void SetSegmentType(AnalyticsSegmentType value) { }

	[Preserve]
	public void SetSequenceNumber(int value) { }

	[Preserve]
	public void SetSettings(AnalyticsSettings value) { }

	[Preserve]
	public void SetTimestamp(DateTime value) { }

	public string ToJson() { }

}

