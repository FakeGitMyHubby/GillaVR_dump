namespace Oculus.Platform.Models;

public class AssetFileDownloadUpdate
{
	private ulong <AssetFileId>k__BackingField; //Field offset: 0x10
	private ulong <AssetId>k__BackingField; //Field offset: 0x18
	private ulong <BytesTotal>k__BackingField; //Field offset: 0x20
	private long <BytesTransferred>k__BackingField; //Field offset: 0x28
	private bool <Completed>k__BackingField; //Field offset: 0x30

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

	public ulong BytesTotal
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public long BytesTransferred
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool Completed
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public AssetFileDownloadUpdate() { }

	public ulong get_AssetFileId() { }

	public ulong get_AssetId() { }

	public ulong get_BytesTotal() { }

	public long get_BytesTransferred() { }

	public bool get_Completed() { }

	public void set_AssetFileId(ulong value) { }

	public void set_AssetId(ulong value) { }

	public void set_BytesTotal(ulong value) { }

	public void set_BytesTransferred(long value) { }

	public void set_Completed(bool value) { }

	public string ToJson() { }

}

