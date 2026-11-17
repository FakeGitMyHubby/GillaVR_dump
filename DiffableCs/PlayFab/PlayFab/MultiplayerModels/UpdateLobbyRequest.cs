namespace PlayFab.MultiplayerModels;

public class UpdateLobbyRequest : PlayFabRequestCommon
{
	public Nullable<AccessPolicy> AccessPolicy; //Field offset: 0x18
	public Dictionary<string, string> CustomTags; //Field offset: 0x20
	public Dictionary<string, string> LobbyData; //Field offset: 0x28
	public List<string> LobbyDataToDelete; //Field offset: 0x30
	public string LobbyId; //Field offset: 0x38
	public Nullable<uint> MaxPlayers; //Field offset: 0x40
	public Dictionary<string, string> MemberData; //Field offset: 0x48
	public List<string> MemberDataToDelete; //Field offset: 0x50
	public EntityKey MemberEntity; //Field offset: 0x58
	public Nullable<MembershipLock> MembershipLock; //Field offset: 0x60
	public EntityKey Owner; //Field offset: 0x68
	public Nullable<bool> RestrictInvitesToLobbyOwner; //Field offset: 0x70
	public Dictionary<string, string> SearchData; //Field offset: 0x78
	public List<string> SearchDataToDelete; //Field offset: 0x80

	public UpdateLobbyRequest() { }

}

