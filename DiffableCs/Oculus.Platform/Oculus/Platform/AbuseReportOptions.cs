namespace Oculus.Platform;

public class AbuseReportOptions
{
	public bool PreventPeopleChooser; //Field offset: 0x10
	public AbuseReportType ReportType; //Field offset: 0x14

	public AbuseReportOptions() { }

	protected override void Finalize() { }

	public void SetPreventPeopleChooser(bool value) { }

	public void SetReportType(AbuseReportType value) { }

	public string ToJson() { }

}

