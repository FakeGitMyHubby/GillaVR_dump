namespace PlayFab.ClientModels;

public class GetPlayFabIDsFromSteamIDsResult : PlayFabResultCommon
{
	public List<SteamPlayFabIdPair> Data; //Field offset: 0x20

	public GetPlayFabIDsFromSteamIDsResult() { }

}

