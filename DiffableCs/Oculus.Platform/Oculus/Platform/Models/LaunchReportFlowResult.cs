namespace Oculus.Platform.Models;

[Preserve]
public class LaunchReportFlowResult
{
	[CompilerGenerated]
	private bool <DidCancel>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private ulong <UserReportId>k__BackingField; //Field offset: 0x18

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
	public ulong UserReportId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public LaunchReportFlowResult() { }

	[CompilerGenerated]
	public bool get_DidCancel() { }

	[CompilerGenerated]
	public ulong get_UserReportId() { }

	[CompilerGenerated]
	public void set_DidCancel(bool value) { }

	[CompilerGenerated]
	public void set_UserReportId(ulong value) { }

	public string ToJson() { }

}

