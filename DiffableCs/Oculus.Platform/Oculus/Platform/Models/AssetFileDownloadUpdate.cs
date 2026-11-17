namespace Oculus.Platform.Models;

[Preserve]
public class AssetFileDownloadUpdate
{
	[CompilerGenerated]
	private ulong <AssetFileId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private ulong <AssetId>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private ulong <BytesTotal>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private long <BytesTransferred>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private bool <Completed>k__BackingField; //Field offset: 0x30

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

	[JsonProperty("bytes_total")]
	[Preserve]
	public ulong BytesTotal
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("bytes_transferred")]
	[Preserve]
	public long BytesTransferred
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("completed")]
	[Preserve]
	public bool Completed
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public AssetFileDownloadUpdate() { }

	[CompilerGenerated]
	public ulong get_AssetFileId() { }

	[CompilerGenerated]
	public ulong get_AssetId() { }

	[CompilerGenerated]
	public ulong get_BytesTotal() { }

	[CompilerGenerated]
	public long get_BytesTransferred() { }

	[CompilerGenerated]
	public bool get_Completed() { }

	[CompilerGenerated]
	public void set_AssetFileId(ulong value) { }

	[CompilerGenerated]
	public void set_AssetId(ulong value) { }

	[CompilerGenerated]
	public void set_BytesTotal(ulong value) { }

	[CompilerGenerated]
	public void set_BytesTransferred(long value) { }

	[CompilerGenerated]
	public void set_Completed(bool value) { }

	public string ToJson() { }

}

