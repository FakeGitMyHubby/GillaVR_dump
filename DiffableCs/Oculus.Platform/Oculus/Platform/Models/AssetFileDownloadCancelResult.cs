namespace Oculus.Platform.Models;

[Preserve]
public class AssetFileDownloadCancelResult
{
	[CompilerGenerated]
	private ulong <AssetFileId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private ulong <AssetId>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <Filepath>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private bool <Success>k__BackingField; //Field offset: 0x28

	[JsonConverter(typeof(UInt64EmptyStringConverter))]
	[JsonProperty("asset_file_id")]
	[Preserve]
	public ulong AssetFileId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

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

	[JsonProperty("success")]
	[Preserve]
	public bool Success
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public AssetFileDownloadCancelResult() { }

	[CompilerGenerated]
	public ulong get_AssetFileId() { }

	[CompilerGenerated]
	public ulong get_AssetId() { }

	[CompilerGenerated]
	public string get_Filepath() { }

	[CompilerGenerated]
	public bool get_Success() { }

	[CompilerGenerated]
	public void set_AssetFileId(ulong value) { }

	[CompilerGenerated]
	public void set_AssetId(ulong value) { }

	[CompilerGenerated]
	public void set_Filepath(string value) { }

	[CompilerGenerated]
	public void set_Success(bool value) { }

	public string ToJson() { }

}

