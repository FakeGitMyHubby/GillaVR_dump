namespace PlayFab.ProfilesModels;

public class GetTitlePlayersFromMasterPlayerAccountIdsResponse : PlayFabResultCommon
{
	public string TitleId; //Field offset: 0x20
	public Dictionary<string, EntityKey> TitlePlayerAccounts; //Field offset: 0x28

	public GetTitlePlayersFromMasterPlayerAccountIdsResponse() { }

}

