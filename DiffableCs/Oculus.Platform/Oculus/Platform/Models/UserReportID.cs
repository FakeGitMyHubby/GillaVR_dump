namespace Oculus.Platform.Models;

[Preserve]
public class UserReportID
{
	[CompilerGenerated]
	private bool <DidCancel>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private ulong <ID>k__BackingField; //Field offset: 0x18

	[JsonProperty("did_cancel")]
	[Preserve]
	public bool DidCancel
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonConverter(typeof(UInt64EmptyStringConverter))]
	[JsonProperty("user_report_id")]
	[Preserve]
	public ulong ID
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public UserReportID() { }

	[CompilerGenerated]
	public bool get_DidCancel() { }

	[CompilerGenerated]
	public ulong get_ID() { }

	[CompilerGenerated]
	public void set_DidCancel(bool value) { }

	[CompilerGenerated]
	public void set_ID(ulong value) { }

	public string ToJson() { }

}

