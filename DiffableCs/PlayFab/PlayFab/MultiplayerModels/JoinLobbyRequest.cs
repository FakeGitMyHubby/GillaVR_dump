namespace PlayFab.MultiplayerModels;

public class JoinLobbyRequest : PlayFabRequestCommon
{
	public string ConnectionString; //Field offset: 0x18
	public Dictionary<string, string> CustomTags; //Field offset: 0x20
	public Dictionary<string, string> MemberData; //Field offset: 0x28
	public EntityKey MemberEntity; //Field offset: 0x30

	public JoinLobbyRequest() { }

}

