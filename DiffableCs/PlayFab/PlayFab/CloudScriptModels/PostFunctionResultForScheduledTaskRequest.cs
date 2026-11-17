namespace PlayFab.CloudScriptModels;

public class PostFunctionResultForScheduledTaskRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public ExecuteFunctionResult FunctionResult; //Field offset: 0x20
	public NameIdentifier ScheduledTaskId; //Field offset: 0x28

	public PostFunctionResultForScheduledTaskRequest() { }

}

