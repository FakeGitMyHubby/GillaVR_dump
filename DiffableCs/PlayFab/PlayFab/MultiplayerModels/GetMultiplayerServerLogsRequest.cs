namespace PlayFab.MultiplayerModels;

public class GetMultiplayerServerLogsRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public string ServerId; //Field offset: 0x20

	public GetMultiplayerServerLogsRequest() { }

}

