namespace PlayFab.ClientModels;

public class GetPlayFabIDsFromSteamNamesResult : PlayFabResultCommon
{
	public List<SteamNamePlayFabIdPair> Data; //Field offset: 0x20

	public GetPlayFabIDsFromSteamNamesResult() { }

}

