namespace PlayFab.ClientModels;

public class LinkOpenIdConnectRequest : PlayFabRequestCommon
{
	public string ConnectionId; //Field offset: 0x18
	public Dictionary<string, string> CustomTags; //Field offset: 0x20
	public Nullable<bool> ForceLink; //Field offset: 0x28
	public string IdToken; //Field offset: 0x30

	public LinkOpenIdConnectRequest() { }

}

