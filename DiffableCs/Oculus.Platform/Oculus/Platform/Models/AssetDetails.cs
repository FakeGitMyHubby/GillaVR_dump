namespace Oculus.Platform.Models;

[Preserve]
public class AssetDetails
{
	[CompilerGenerated]
	private ulong <AssetId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <AssetType>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <DownloadStatus>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private string <Filepath>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private string <IapStatus>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private LanguagePackInfo <LanguageOptional>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private string <Metadata>k__BackingField; //Field offset: 0x40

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

	[JsonProperty("asset_type")]
	[Preserve]
	public string AssetType
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("download_status")]
	[Preserve]
	public string DownloadStatus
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

	[JsonProperty("iap_status")]
	[Preserve]
	public string IapStatus
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("language")]
	[Preserve]
	public LanguagePackInfo LanguageOptional
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("metadata")]
	[Preserve]
	public string Metadata
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public AssetDetails() { }

	[CompilerGenerated]
	public ulong get_AssetId() { }

	[CompilerGenerated]
	public string get_AssetType() { }

	[CompilerGenerated]
	public string get_DownloadStatus() { }

	[CompilerGenerated]
	public string get_Filepath() { }

	[CompilerGenerated]
	public string get_IapStatus() { }

	[CompilerGenerated]
	public LanguagePackInfo get_LanguageOptional() { }

	[CompilerGenerated]
	public string get_Metadata() { }

	[CompilerGenerated]
	public void set_AssetId(ulong value) { }

	[CompilerGenerated]
	public void set_AssetType(string value) { }

	[CompilerGenerated]
	public void set_DownloadStatus(string value) { }

	[CompilerGenerated]
	public void set_Filepath(string value) { }

	[CompilerGenerated]
	public void set_IapStatus(string value) { }

	[CompilerGenerated]
	public void set_LanguageOptional(LanguagePackInfo value) { }

	[CompilerGenerated]
	public void set_Metadata(string value) { }

	public string ToJson() { }

}

