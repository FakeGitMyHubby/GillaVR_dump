namespace PlayFab.CloudScriptModels;

public class ExecuteFunctionResult : PlayFabResultCommon
{
	public FunctionExecutionError Error; //Field offset: 0x20
	public int ExecutionTimeMilliseconds; //Field offset: 0x28
	public string FunctionName; //Field offset: 0x30
	public object FunctionResult; //Field offset: 0x38
	public Nullable<int> FunctionResultSize; //Field offset: 0x40
	public Nullable<bool> FunctionResultTooLarge; //Field offset: 0x48

	public ExecuteFunctionResult() { }

}

