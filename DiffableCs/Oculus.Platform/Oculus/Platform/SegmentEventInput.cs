namespace Oculus.Platform;

[Preserve]
public class SegmentEventInput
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
	[JsonConverter(typeof(EnumDescriptionConverter`1<Oculus.Platform.SegmentType>))]
	[JsonProperty("seg_type")]
	[Preserve]
	public SegmentType SegType; //Field offset: 0x28
	[JsonProperty("match_id")]
	[Preserve]
	public string MatchId; //Field offset: 0x30
	[JsonConverter(typeof(EnumDescriptionConverter`1<Oculus.Platform.SegmentEventType>))]
	[JsonProperty("event_type")]
	[Preserve]
	public SegmentEventType EventType; //Field offset: 0x38
	[JsonProperty("position")]
	[Preserve]
	public PositionInput Position; //Field offset: 0x40
	[JsonProperty("settings")]
	[Preserve]
	public SegmentSettingsInput Settings; //Field offset: 0x48
	[JsonProperty("duration_s")]
	[Preserve]
	public float DurationS; //Field offset: 0x50
	[JsonProperty("seg_name")]
	[Preserve]
	public string SegName; //Field offset: 0x58

	[Preserve]
	public SegmentEventInput() { }

	protected override void Finalize() { }

	[Preserve]
	public void SetDurationS(float value) { }

	[Preserve]
	public void SetEventType(SegmentEventType value) { }

	[Preserve]
	public void SetMatchId(string value) { }

	[Preserve]
	public void SetPosition(PositionInput value) { }

	[Preserve]
	public void SetSegId(string value) { }

	[Preserve]
	public void SetSegName(string value) { }

	[Preserve]
	public void SetSegType(SegmentType value) { }

	[Preserve]
	public void SetSeqNum(long value) { }

	[Preserve]
	public void SetSettings(SegmentSettingsInput value) { }

	[Preserve]
	public void SetTimestamp(long value) { }

	public string ToJson() { }

}

