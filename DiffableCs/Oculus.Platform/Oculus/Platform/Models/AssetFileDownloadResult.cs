namespace Oculus.Platform.Models;

public class AssetFileDownloadResult
{
	private ulong <AssetId>k__BackingField; //Field offset: 0x10
	private string <Filepath>k__BackingField; //Field offset: 0x18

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

	public AssetFileDownloadResult() { }

	public ulong get_AssetId() { }

	public string get_Filepath() { }

	public void set_AssetId(ulong value) { }

	public void set_Filepath(string value) { }

	public string ToJson() { }

}

