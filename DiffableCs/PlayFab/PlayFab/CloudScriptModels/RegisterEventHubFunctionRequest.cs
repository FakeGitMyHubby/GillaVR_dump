namespace PlayFab.CloudScriptModels;

public class RegisterEventHubFunctionRequest : PlayFabRequestCommon
{
	public string ConnectionString; //Field offset: 0x18
	public Dictionary<string, string> CustomTags; //Field offset: 0x20
	public string EventHubName; //Field offset: 0x28
	public string FunctionName; //Field offset: 0x30

	public RegisterEventHubFunctionRequest() { }

}

