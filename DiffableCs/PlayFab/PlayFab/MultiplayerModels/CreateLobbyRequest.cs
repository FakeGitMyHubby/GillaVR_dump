namespace PlayFab.MultiplayerModels;

public class CreateLobbyRequest : PlayFabRequestCommon
{
	public Nullable<AccessPolicy> AccessPolicy; //Field offset: 0x18
	public Dictionary<string, string> CustomTags; //Field offset: 0x20
	public Dictionary<string, string> LobbyData; //Field offset: 0x28
	public uint MaxPlayers; //Field offset: 0x30
	public List<Member> Members; //Field offset: 0x38
	public EntityKey Owner; //Field offset: 0x40
	public Nullable<OwnerMigrationPolicy> OwnerMigrationPolicy; //Field offset: 0x48
	public bool RestrictInvitesToLobbyOwner; //Field offset: 0x50
	public Dictionary<string, string> SearchData; //Field offset: 0x58
	public bool UseConnections; //Field offset: 0x60

	public CreateLobbyRequest() { }

}

