namespace PlayFab.MultiplayerModels;

public class PartyInvitationConfiguration : PlayFabBaseModel
{
	public List<EntityKey> EntityKeys; //Field offset: 0x10
	public string Identifier; //Field offset: 0x18
	public string Revocability; //Field offset: 0x20

	public PartyInvitationConfiguration() { }

}

