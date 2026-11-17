namespace PlayFab.MultiplayerModels;

public class LobbyServer : PlayFabBaseModel
{
	public string PubSubConnectionHandle; //Field offset: 0x10
	public Dictionary<string, string> ServerData; //Field offset: 0x18
	public EntityKey ServerEntity; //Field offset: 0x20

	public LobbyServer() { }

}

