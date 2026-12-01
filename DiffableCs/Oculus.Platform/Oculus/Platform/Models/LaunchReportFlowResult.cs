namespace Oculus.Platform.Models;

public class LaunchReportFlowResult
{
	private bool <DidCancel>k__BackingField; //Field offset: 0x10
	private ulong <UserReportId>k__BackingField; //Field offset: 0x18

	public bool DidCancel
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public ulong UserReportId
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public LaunchReportFlowResult() { }

	public bool get_DidCancel() { }

	public ulong get_UserReportId() { }

	public void set_DidCancel(bool value) { }

	public void set_UserReportId(ulong value) { }

	public string ToJson() { }

}

