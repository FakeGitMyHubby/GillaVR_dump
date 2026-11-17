namespace PlayFab.CloudScriptModels;

public class EventHubFunctionModel : PlayFabBaseModel
{
	public string ConnectionString; //Field offset: 0x10
	public string EventHubName; //Field offset: 0x18
	public string FunctionName; //Field offset: 0x20

	public EventHubFunctionModel() { }

}

