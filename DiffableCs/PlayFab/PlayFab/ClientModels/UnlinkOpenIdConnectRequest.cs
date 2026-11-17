namespace PlayFab.ClientModels;

public class UnlinkOpenIdConnectRequest : PlayFabRequestCommon
{
	public string ConnectionId; //Field offset: 0x18
	public Dictionary<string, string> CustomTags; //Field offset: 0x20

	public UnlinkOpenIdConnectRequest() { }

}

