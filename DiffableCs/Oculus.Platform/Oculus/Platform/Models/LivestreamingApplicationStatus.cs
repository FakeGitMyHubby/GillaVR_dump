namespace Oculus.Platform.Models;

[Preserve]
public class LivestreamingApplicationStatus
{
	[CompilerGenerated]
	private bool <StreamingEnabled>k__BackingField; //Field offset: 0x10

	[JsonProperty("streaming_enabled")]
	[Preserve]
	public bool StreamingEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public LivestreamingApplicationStatus() { }

	[CompilerGenerated]
	public bool get_StreamingEnabled() { }

	[CompilerGenerated]
	public void set_StreamingEnabled(bool value) { }

	public string ToJson() { }

}

