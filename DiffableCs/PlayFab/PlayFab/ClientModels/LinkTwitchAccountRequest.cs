namespace PlayFab.ClientModels;

public class LinkTwitchAccountRequest : PlayFabRequestCommon
{
	public string AccessToken; //Field offset: 0x18
	public Dictionary<string, string> CustomTags; //Field offset: 0x20
	public Nullable<bool> ForceLink; //Field offset: 0x28

	public LinkTwitchAccountRequest() { }

}

