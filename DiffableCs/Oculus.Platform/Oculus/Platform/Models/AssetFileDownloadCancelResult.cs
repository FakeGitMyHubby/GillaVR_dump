namespace Oculus.Platform.Models;

public class AssetFileDownloadCancelResult
{
	private ulong <AssetFileId>k__BackingField; //Field offset: 0x10
	private ulong <AssetId>k__BackingField; //Field offset: 0x18
	private string <Filepath>k__BackingField; //Field offset: 0x20
	private bool <Success>k__BackingField; //Field offset: 0x28

	public ulong AssetFileId
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public ulong AssetId
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string Filepath
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool Success
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public AssetFileDownloadCancelResult() { }

	public ulong get_AssetFileId() { }

	public ulong get_AssetId() { }

	public string get_Filepath() { }

	public bool get_Success() { }

	public void set_AssetFileId(ulong value) { }

	public void set_AssetId(ulong value) { }

	public void set_Filepath(string value) { }

	public void set_Success(bool value) { }

	public string ToJson() { }

}

