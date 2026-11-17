namespace Oculus.Platform.Models;

[Preserve]
public class AppDownloadProgressResult
{
	[CompilerGenerated]
	private long <DownloadBytes>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private long <DownloadedBytes>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private AppStatus <StatusCode>k__BackingField; //Field offset: 0x20

	[JsonProperty("downloadSizeBytes")]
	[Preserve]
	public long DownloadBytes
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("downloadedSizeBytes")]
	[Preserve]
	public long DownloadedBytes
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonConverter(typeof(EnumDescriptionConverter`1<Oculus.Platform.AppStatus>))]
	[JsonProperty("statusCode")]
	[Preserve]
	public AppStatus StatusCode
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public AppDownloadProgressResult() { }

	[CompilerGenerated]
	public long get_DownloadBytes() { }

	[CompilerGenerated]
	public long get_DownloadedBytes() { }

	[CompilerGenerated]
	public AppStatus get_StatusCode() { }

	[CompilerGenerated]
	public void set_DownloadBytes(long value) { }

	[CompilerGenerated]
	public void set_DownloadedBytes(long value) { }

	[CompilerGenerated]
	public void set_StatusCode(AppStatus value) { }

	public string ToJson() { }

}

