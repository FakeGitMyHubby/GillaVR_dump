namespace Oculus.Platform.Models;

[Preserve]
public class OrgScopedID
{
	[CompilerGenerated]
	private ulong <ID>k__BackingField; //Field offset: 0x10

	[JsonConverter(typeof(UInt64EmptyStringConverter))]
	[JsonProperty("org_scoped_id")]
	[Preserve]
	public ulong ID
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public OrgScopedID() { }

	[CompilerGenerated]
	public ulong get_ID() { }

	[CompilerGenerated]
	public void set_ID(ulong value) { }

	public string ToJson() { }

}

