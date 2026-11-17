namespace PlayFab.ClientModels;

public class GetPlayerTagsResult : PlayFabResultCommon
{
	public string PlayFabId; //Field offset: 0x20
	public List<string> Tags; //Field offset: 0x28

	public GetPlayerTagsResult() { }

}

