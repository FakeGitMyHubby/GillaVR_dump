namespace PlayFab.MultiplayerModels;

public class UpdateLobbyAsServerRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public string LobbyId; //Field offset: 0x20
	public Dictionary<string, string> ServerData; //Field offset: 0x28
	public List<string> ServerDataToDelete; //Field offset: 0x30
	public EntityKey ServerEntity; //Field offset: 0x38

	public UpdateLobbyAsServerRequest() { }

}

