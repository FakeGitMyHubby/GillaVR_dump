namespace PlayFab.MultiplayerModels;

public class JoinLobbyAsServerRequest : PlayFabRequestCommon
{
	public string ConnectionString; //Field offset: 0x18
	public Dictionary<string, string> CustomTags; //Field offset: 0x20
	public Dictionary<string, string> ServerData; //Field offset: 0x28
	public EntityKey ServerEntity; //Field offset: 0x30

	public JoinLobbyAsServerRequest() { }

}

