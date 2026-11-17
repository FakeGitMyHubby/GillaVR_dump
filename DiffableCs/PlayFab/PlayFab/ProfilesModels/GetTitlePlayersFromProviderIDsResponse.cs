namespace PlayFab.ProfilesModels;

public class GetTitlePlayersFromProviderIDsResponse : PlayFabResultCommon
{
	public Dictionary<string, EntityLineage> TitlePlayerAccounts; //Field offset: 0x20

	public GetTitlePlayersFromProviderIDsResponse() { }

}

