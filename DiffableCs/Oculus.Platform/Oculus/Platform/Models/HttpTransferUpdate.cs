namespace Oculus.Platform.Models;

[Preserve]
public class HttpTransferUpdate
{
	[CompilerGenerated]
	private byte[] <Payload>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private ulong <ID>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private bool <IsCompleted>k__BackingField; //Field offset: 0x20

	[JsonProperty("id")]
	[Preserve]
	public ulong ID
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("is_completed")]
	[Preserve]
	public bool IsCompleted
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("bytes")]
	[Preserve]
	public byte[] Payload
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public HttpTransferUpdate() { }

	[CompilerGenerated]
	public ulong get_ID() { }

	[CompilerGenerated]
	public bool get_IsCompleted() { }

	[CompilerGenerated]
	public byte[] get_Payload() { }

	[CompilerGenerated]
	public void set_ID(ulong value) { }

	[CompilerGenerated]
	public void set_IsCompleted(bool value) { }

	[CompilerGenerated]
	public void set_Payload(byte[] value) { }

	public string ToJson() { }

}

