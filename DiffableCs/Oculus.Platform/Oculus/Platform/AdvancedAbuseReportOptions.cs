namespace Oculus.Platform;

[Preserve]
public class AdvancedAbuseReportOptions
{
	[JsonProperty("developer_defined_context")]
	[Preserve]
	public Dictionary<string, string> DeveloperDefinedContext; //Field offset: 0x10
	[JsonProperty("object_type")]
	[Preserve]
	public string ObjectType; //Field offset: 0x18
	[JsonConverter(typeof(EnumDescriptionConverter`1<Oculus.Platform.AbuseReportType>))]
	[JsonProperty("report_type")]
	[Preserve]
	public AbuseReportType ReportType; //Field offset: 0x20
	[JsonConverter(typeof(UInt64ArrayAsStringConverter))]
	[JsonProperty("suggested_users")]
	[Preserve]
	public ulong[] SuggestedUsers; //Field offset: 0x28
	[JsonConverter(typeof(EnumDescriptionConverter`1<Oculus.Platform.AbuseReportVideoMode>))]
	[JsonProperty("video_mode")]
	[Preserve]
	public AbuseReportVideoMode VideoMode; //Field offset: 0x30

	[Preserve]
	public AdvancedAbuseReportOptions() { }

	[Preserve]
	public void AddSuggestedUser(ulong userID) { }

	[Preserve]
	public void ClearDeveloperDefinedContext() { }

	[Preserve]
	public void ClearSuggestedUsers() { }

	protected override void Finalize() { }

	[Preserve]
	public void SetDeveloperDefinedContext(Dictionary<string, string> value) { }

	[Preserve]
	public void SetDeveloperDefinedContext(string key, string value) { }

	[Preserve]
	public void SetObjectType(string value) { }

	[Preserve]
	public void SetReportType(AbuseReportType value) { }

	[Preserve]
	public void SetSuggestedUsers(ulong[] value) { }

	[Preserve]
	public void SetVideoMode(AbuseReportVideoMode value) { }

	public string ToJson() { }

}

