namespace PlayFab.MultiplayerModels;

public class GetMultiplayerServerDetailsRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public string SessionId; //Field offset: 0x20

	public GetMultiplayerServerDetailsRequest() { }

}

