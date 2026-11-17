namespace PlayFab.ProfilesModels;

public class GetTitlePlayersFromXboxLiveIDsRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public string Sandbox; //Field offset: 0x20
	public string TitleId; //Field offset: 0x28
	public List<string> XboxLiveIds; //Field offset: 0x30

	public GetTitlePlayersFromXboxLiveIDsRequest() { }

}

