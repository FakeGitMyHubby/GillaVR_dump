namespace PlayFab.AddonModels;

public class GetTwitchResponse : PlayFabResultCommon
{
	public string ClientID; //Field offset: 0x20
	public bool Created; //Field offset: 0x28

	public GetTwitchResponse() { }

}

