namespace Oculus.Platform.Models;

[Preserve]
public class ShareMediaResult
{
	[CompilerGenerated]
	private ShareMediaStatus <Status>k__BackingField; //Field offset: 0x10

	[JsonConverter(typeof(EnumDescriptionConverter`1<Oculus.Platform.ShareMediaStatus>))]
	[JsonProperty("status")]
	[Preserve]
	public ShareMediaStatus Status
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public ShareMediaResult() { }

	[CompilerGenerated]
	public ShareMediaStatus get_Status() { }

	[CompilerGenerated]
	public void set_Status(ShareMediaStatus value) { }

	public string ToJson() { }

}

