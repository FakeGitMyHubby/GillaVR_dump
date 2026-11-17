namespace PlayFab.ClientModels;

public class GetPlayFabIDsFromSteamIDsRequest : PlayFabRequestCommon
{
	public List<string> SteamStringIDs; //Field offset: 0x18

	public GetPlayFabIDsFromSteamIDsRequest() { }

}

