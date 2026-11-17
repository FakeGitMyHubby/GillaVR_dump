namespace PlayFab.ClientModels;

public class GetPlayerCombinedInfoRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public GetPlayerCombinedInfoRequestParams InfoRequestParameters; //Field offset: 0x20
	public string PlayFabId; //Field offset: 0x28

	public GetPlayerCombinedInfoRequest() { }

}

