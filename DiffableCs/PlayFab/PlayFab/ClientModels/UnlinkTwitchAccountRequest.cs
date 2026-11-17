namespace PlayFab.ClientModels;

public class UnlinkTwitchAccountRequest : PlayFabRequestCommon
{
	public string AccessToken; //Field offset: 0x18
	public Dictionary<string, string> CustomTags; //Field offset: 0x20

	public UnlinkTwitchAccountRequest() { }

}

