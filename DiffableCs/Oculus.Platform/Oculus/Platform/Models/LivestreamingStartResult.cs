namespace Oculus.Platform.Models;

[Preserve]
public class LivestreamingStartResult
{
	[CompilerGenerated]
	private LivestreamingStartStatus <StreamingResult>k__BackingField; //Field offset: 0x10

	[JsonConverter(typeof(EnumDescriptionConverter`1<Oculus.Platform.LivestreamingStartStatus>))]
	[JsonProperty("streaming_result_string")]
	[Preserve]
	public LivestreamingStartStatus StreamingResult
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public LivestreamingStartResult() { }

	[CompilerGenerated]
	public LivestreamingStartStatus get_StreamingResult() { }

	[CompilerGenerated]
	public void set_StreamingResult(LivestreamingStartStatus value) { }

	public string ToJson() { }

}

