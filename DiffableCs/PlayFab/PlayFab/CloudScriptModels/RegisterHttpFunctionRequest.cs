namespace PlayFab.CloudScriptModels;

public class RegisterHttpFunctionRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public string FunctionName; //Field offset: 0x20
	public string FunctionUrl; //Field offset: 0x28

	public RegisterHttpFunctionRequest() { }

}

