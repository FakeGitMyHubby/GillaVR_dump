namespace PlayFab.MultiplayerModels;

public class RemoveMemberFromLobbyRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public string LobbyId; //Field offset: 0x20
	public EntityKey MemberEntity; //Field offset: 0x28
	public bool PreventRejoin; //Field offset: 0x30

	public RemoveMemberFromLobbyRequest() { }

}

