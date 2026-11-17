namespace PlayFab.ClientModels;

public class GetPlayFabIDsFromGameCenterIDsRequest : PlayFabRequestCommon
{
	public List<string> GameCenterIDs; //Field offset: 0x18

	public GetPlayFabIDsFromGameCenterIDsRequest() { }

}

