namespace Oculus.Platform.Models;

[Preserve]
public class AppDownloadResult
{
	[CompilerGenerated]
	private AppInstallResult <AppInstallResult>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private long <Timestamp>k__BackingField; //Field offset: 0x18

	[JsonConverter(typeof(EnumDescriptionConverter`1<Oculus.Platform.AppInstallResult>))]
	[JsonProperty("installResult")]
	[Preserve]
	public AppInstallResult AppInstallResult
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("timestamp")]
	[Preserve]
	public long Timestamp
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public AppDownloadResult() { }

	[CompilerGenerated]
	public AppInstallResult get_AppInstallResult() { }

	[CompilerGenerated]
	public long get_Timestamp() { }

	[CompilerGenerated]
	public void set_AppInstallResult(AppInstallResult value) { }

	[CompilerGenerated]
	public void set_Timestamp(long value) { }

	public string ToJson() { }

}

