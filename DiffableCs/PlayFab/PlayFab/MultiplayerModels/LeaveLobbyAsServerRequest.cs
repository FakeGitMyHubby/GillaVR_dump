namespace PlayFab.MultiplayerModels;

public class LeaveLobbyAsServerRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public string LobbyId; //Field offset: 0x20
	public EntityKey ServerEntity; //Field offset: 0x28

	public LeaveLobbyAsServerRequest() { }

}

