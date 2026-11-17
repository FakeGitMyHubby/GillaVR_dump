namespace Oculus.Platform;

[Preserve]
public class AbuseReportOptions
{
	[JsonProperty("prevent_people_chooser")]
	[Preserve]
	public bool PreventPeopleChooser; //Field offset: 0x10
	[JsonConverter(typeof(EnumDescriptionConverter`1<Oculus.Platform.AbuseReportType>))]
	[JsonProperty("report_type")]
	[Preserve]
	public AbuseReportType ReportType; //Field offset: 0x14

	[Preserve]
	public AbuseReportOptions() { }

	protected override void Finalize() { }

	[Preserve]
	public void SetPreventPeopleChooser(bool value) { }

	[Preserve]
	public void SetReportType(AbuseReportType value) { }

	public string ToJson() { }

}

