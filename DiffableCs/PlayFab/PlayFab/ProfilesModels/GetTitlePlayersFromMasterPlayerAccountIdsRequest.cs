namespace PlayFab.ProfilesModels;

public class GetTitlePlayersFromMasterPlayerAccountIdsRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public List<string> MasterPlayerAccountIds; //Field offset: 0x20
	public string TitleId; //Field offset: 0x28

	public GetTitlePlayersFromMasterPlayerAccountIdsRequest() { }

}

