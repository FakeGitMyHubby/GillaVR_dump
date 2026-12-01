namespace Oculus.Platform;

public class SegmentEventInput
{
	public string SegId; //Field offset: 0x10
	public long Timestamp; //Field offset: 0x18
	public long SeqNum; //Field offset: 0x20
	public SegmentType SegType; //Field offset: 0x28
	public string MatchId; //Field offset: 0x30
	public SegmentEventType EventType; //Field offset: 0x38
	public PositionInput Position; //Field offset: 0x40
	public SegmentSettingsInput Settings; //Field offset: 0x48
	public float DurationS; //Field offset: 0x50
	public string SegName; //Field offset: 0x58

	public SegmentEventInput() { }

	protected override void Finalize() { }

	public void SetDurationS(float value) { }

	public void SetEventType(SegmentEventType value) { }

	public void SetMatchId(string value) { }

	public void SetPosition(PositionInput value) { }

	public void SetSegId(string value) { }

	public void SetSegName(string value) { }

	public void SetSegType(SegmentType value) { }

	public void SetSeqNum(long value) { }

	public void SetSettings(SegmentSettingsInput value) { }

	public void SetTimestamp(long value) { }

	public string ToJson() { }

}

