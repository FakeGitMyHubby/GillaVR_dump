namespace PlayFab.CloudScriptModels;

public class FunctionModel : PlayFabBaseModel
{
	public string FunctionAddress; //Field offset: 0x10
	public string FunctionName; //Field offset: 0x18
	public string TriggerType; //Field offset: 0x20

	public FunctionModel() { }

}

