namespace Oculus.Platform;

[Preserve]
public class AnalyticsMetricEvent
{
	[JsonConverter(typeof(UnixDateTimeConverter))]
	[JsonProperty("timestamp")]
	[Preserve]
	public DateTime Timestamp; //Field offset: 0x10
	[JsonProperty("segment_id")]
	[Preserve]
	public string SegmentId; //Field offset: 0x18
	[JsonProperty("metric_name")]
	[Preserve]
	public string MetricName; //Field offset: 0x20
	[JsonConverter(typeof(EnumDescriptionConverter`1<Oculus.Platform.AnalyticsMetricType>))]
	[JsonProperty("metric_type")]
	[Preserve]
	public AnalyticsMetricType MetricType; //Field offset: 0x28
	[JsonProperty("value")]
	[Preserve]
	public float Value; //Field offset: 0x2C
	[JsonProperty("sequence_number")]
	[Preserve]
	public int SequenceNumber; //Field offset: 0x30
	[JsonProperty("build_version")]
	[Preserve]
	public string BuildVersion; //Field offset: 0x38
	[JsonProperty("position")]
	[Preserve]
	public AnalyticsPosition Position; //Field offset: 0x40

	[Preserve]
	public AnalyticsMetricEvent() { }

	protected override void Finalize() { }

	[Preserve]
	public void SetBuildVersion(string value) { }

	[Preserve]
	public void SetMetricName(string value) { }

	[Preserve]
	public void SetMetricType(AnalyticsMetricType value) { }

	[Preserve]
	public void SetPosition(AnalyticsPosition value) { }

	[Preserve]
	public void SetSegmentId(string value) { }

	[Preserve]
	public void SetSequenceNumber(int value) { }

	[Preserve]
	public void SetTimestamp(DateTime value) { }

	[Preserve]
	public void SetValue(float value) { }

	public string ToJson() { }

}

