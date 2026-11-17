namespace PlayFab.CloudScriptModels;

public class PostFunctionResultForEntityTriggeredActionRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public EntityKey Entity; //Field offset: 0x20
	public ExecuteFunctionResult FunctionResult; //Field offset: 0x28

	public PostFunctionResultForEntityTriggeredActionRequest() { }

}

