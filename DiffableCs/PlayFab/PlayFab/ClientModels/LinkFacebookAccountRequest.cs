namespace PlayFab.ClientModels;

public class LinkFacebookAccountRequest : PlayFabRequestCommon
{
	public string AccessToken; //Field offset: 0x18
	public string AuthenticationToken; //Field offset: 0x20
	public Dictionary<string, string> CustomTags; //Field offset: 0x28
	public Nullable<bool> ForceLink; //Field offset: 0x30

	public LinkFacebookAccountRequest() { }

}

