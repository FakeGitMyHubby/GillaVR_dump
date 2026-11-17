namespace PlayFab.MultiplayerModels;

public class JoinArrangedLobbyRequest : PlayFabRequestCommon
{
	public Nullable<AccessPolicy> AccessPolicy; //Field offset: 0x18
	public string ArrangementString; //Field offset: 0x20
	public Dictionary<string, string> CustomTags; //Field offset: 0x28
	public uint MaxPlayers; //Field offset: 0x30
	public Dictionary<string, string> MemberData; //Field offset: 0x38
	public EntityKey MemberEntity; //Field offset: 0x40
	public Nullable<OwnerMigrationPolicy> OwnerMigrationPolicy; //Field offset: 0x48
	public bool RestrictInvitesToLobbyOwner; //Field offset: 0x50
	public bool UseConnections; //Field offset: 0x51

	public JoinArrangedLobbyRequest() { }

}

