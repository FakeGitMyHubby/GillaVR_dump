namespace PlayFab.CloudScriptModels;

public class ExecuteFunctionRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public EntityKey Entity; //Field offset: 0x20
	public string FunctionName; //Field offset: 0x28
	public object FunctionParameter; //Field offset: 0x30
	public Nullable<bool> GeneratePlayStreamEvent; //Field offset: 0x38

	public ExecuteFunctionRequest() { }

}

