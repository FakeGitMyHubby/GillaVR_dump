namespace Oculus.Platform.Models;

public class AssetDetails
{
	private ulong <AssetId>k__BackingField; //Field offset: 0x10
	private string <AssetType>k__BackingField; //Field offset: 0x18
	private string <DownloadStatus>k__BackingField; //Field offset: 0x20
	private string <Filepath>k__BackingField; //Field offset: 0x28
	private string <IapStatus>k__BackingField; //Field offset: 0x30
	private LanguagePackInfo <LanguageOptional>k__BackingField; //Field offset: 0x38
	private string <Metadata>k__BackingField; //Field offset: 0x40

	public ulong AssetId
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string AssetType
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string DownloadStatus
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string Filepath
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string IapStatus
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public LanguagePackInfo LanguageOptional
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string Metadata
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public AssetDetails() { }

	public ulong get_AssetId() { }

	public string get_AssetType() { }

	public string get_DownloadStatus() { }

	public string get_Filepath() { }

	public string get_IapStatus() { }

	public LanguagePackInfo get_LanguageOptional() { }

	public string get_Metadata() { }

	public void set_AssetId(ulong value) { }

	public void set_AssetType(string value) { }

	public void set_DownloadStatus(string value) { }

	public void set_Filepath(string value) { }

	public void set_IapStatus(string value) { }

	public void set_LanguageOptional(LanguagePackInfo value) { }

	public void set_Metadata(string value) { }

	public string ToJson() { }

}

