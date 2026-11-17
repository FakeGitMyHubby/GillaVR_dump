namespace Oculus.Platform;

[Preserve]
public class MetricEventInput
{
	[JsonProperty("seg_id")]
	[Preserve]
	public string SegId; //Field offset: 0x10
	[JsonProperty("timestamp")]
	[Preserve]
	public long Timestamp; //Field offset: 0x18
	[JsonProperty("seq_num")]
	[Preserve]
	public long SeqNum; //Field offset: 0x20
	[JsonConverter(typeof(EnumDescriptionConverter`1<Oculus.Platform.MetricType>))]
	[JsonProperty("metric_type")]
	[Preserve]
	public MetricType MetricType; //Field offset: 0x28
	[JsonProperty("metric_name")]
	[Preserve]
	public string MetricName; //Field offset: 0x30
	[JsonProperty("value")]
	[Preserve]
	public float Value; //Field offset: 0x38
	[JsonProperty("position")]
	[Preserve]
	public PositionInput Position; //Field offset: 0x40

	[Preserve]
	public MetricEventInput() { }

	protected override void Finalize() { }

	[Preserve]
	public void SetMetricName(string value) { }

	[Preserve]
	public void SetMetricType(MetricType value) { }

	[Preserve]
	public void SetPosition(PositionInput value) { }

	[Preserve]
	public void SetSegId(string value) { }

	[Preserve]
	public void SetSeqNum(long value) { }

	[Preserve]
	public void SetTimestamp(long value) { }

	[Preserve]
	public void SetValue(float value) { }

	public string ToJson() { }

}

