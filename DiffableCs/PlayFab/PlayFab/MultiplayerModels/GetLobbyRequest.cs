namespace PlayFab.MultiplayerModels;

public class GetLobbyRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public string LobbyId; //Field offset: 0x20

	public GetLobbyRequest() { }

}

