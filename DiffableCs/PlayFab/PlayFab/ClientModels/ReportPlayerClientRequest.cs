namespace PlayFab.ClientModels;

public class ReportPlayerClientRequest : PlayFabRequestCommon
{
	public string Comment; //Field offset: 0x18
	public Dictionary<string, string> CustomTags; //Field offset: 0x20
	public string ReporteeId; //Field offset: 0x28

	public ReportPlayerClientRequest() { }

}

