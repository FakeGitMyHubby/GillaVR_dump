namespace Oculus.Platform.Models;

[Preserve]
public class BlockedUser
{
	[CompilerGenerated]
	private ulong <Id>k__BackingField; //Field offset: 0x10

	[JsonConverter(typeof(UInt64EmptyStringConverter))]
	[JsonProperty("id")]
	[Preserve]
	public ulong Id
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public BlockedUser() { }

	[CompilerGenerated]
	public ulong get_Id() { }

	[CompilerGenerated]
	public void set_Id(ulong value) { }

	public string ToJson() { }

}

