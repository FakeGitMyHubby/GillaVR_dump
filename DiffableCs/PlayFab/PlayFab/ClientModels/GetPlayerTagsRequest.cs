namespace PlayFab.ClientModels;

public class GetPlayerTagsRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public string Namespace; //Field offset: 0x20
	public string PlayFabId; //Field offset: 0x28

	public GetPlayerTagsRequest() { }

}

