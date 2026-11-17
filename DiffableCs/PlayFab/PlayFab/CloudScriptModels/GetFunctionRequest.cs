namespace PlayFab.CloudScriptModels;

public class GetFunctionRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public string FunctionName; //Field offset: 0x20

	public GetFunctionRequest() { }

}

