namespace Oculus.Platform.Models;

[Preserve]
public class AssetFileDownloadResult
{
	[CompilerGenerated]
	private ulong <AssetId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <Filepath>k__BackingField; //Field offset: 0x18

	[JsonConverter(typeof(UInt64EmptyStringConverter))]
	[JsonProperty("asset_id")]
	[Preserve]
	public ulong AssetId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("filepath")]
	[Preserve]
	public string Filepath
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public AssetFileDownloadResult() { }

	[CompilerGenerated]
	public ulong get_AssetId() { }

	[CompilerGenerated]
	public string get_Filepath() { }

	[CompilerGenerated]
	public void set_AssetId(ulong value) { }

	[CompilerGenerated]
	public void set_Filepath(string value) { }

	public string ToJson() { }

}

