namespace Oculus.Platform;

public class AdvancedAbuseReportOptions
{
	public Dictionary<string, string> DeveloperDefinedContext; //Field offset: 0x10
	public string ObjectType; //Field offset: 0x18
	public AbuseReportType ReportType; //Field offset: 0x20
	public ulong[] SuggestedUsers; //Field offset: 0x28
	public AbuseReportVideoMode VideoMode; //Field offset: 0x30

	public AdvancedAbuseReportOptions() { }

	public void AddSuggestedUser(ulong userID) { }

	public void ClearDeveloperDefinedContext() { }

	public void ClearSuggestedUsers() { }

	protected override void Finalize() { }

	public void SetDeveloperDefinedContext(Dictionary<string, string> value) { }

	public void SetDeveloperDefinedContext(string key, string value) { }

	public void SetObjectType(string value) { }

	public void SetReportType(AbuseReportType value) { }

	public void SetSuggestedUsers(ulong[] value) { }

	public void SetVideoMode(AbuseReportVideoMode value) { }

	public string ToJson() { }

}

