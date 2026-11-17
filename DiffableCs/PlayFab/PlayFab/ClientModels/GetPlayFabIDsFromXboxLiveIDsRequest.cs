namespace PlayFab.ClientModels;

public class GetPlayFabIDsFromXboxLiveIDsRequest : PlayFabRequestCommon
{
	public string Sandbox; //Field offset: 0x18
	public List<string> XboxLiveAccountIDs; //Field offset: 0x20

	public GetPlayFabIDsFromXboxLiveIDsRequest() { }

}

