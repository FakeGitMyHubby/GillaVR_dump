namespace PlayFab.ClientModels;

public class UnlinkFacebookInstantGamesIdRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public string FacebookInstantGamesId; //Field offset: 0x20

	public UnlinkFacebookInstantGamesIdRequest() { }

}

