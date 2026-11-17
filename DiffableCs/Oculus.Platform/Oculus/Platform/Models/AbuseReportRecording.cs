namespace Oculus.Platform.Models;

[Preserve]
public class AbuseReportRecording
{
	[CompilerGenerated]
	private string <RecordingUuid>k__BackingField; //Field offset: 0x10

	[JsonProperty("recording_uuid")]
	[Preserve]
	public string RecordingUuid
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public AbuseReportRecording() { }

	[CompilerGenerated]
	public string get_RecordingUuid() { }

	[CompilerGenerated]
	public void set_RecordingUuid(string value) { }

	public string ToJson() { }

}

