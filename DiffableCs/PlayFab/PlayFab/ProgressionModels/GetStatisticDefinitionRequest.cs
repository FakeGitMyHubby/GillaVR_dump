namespace PlayFab.ProgressionModels;

public class GetStatisticDefinitionRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public string Name; //Field offset: 0x20

	public GetStatisticDefinitionRequest() { }

}

