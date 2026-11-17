namespace PlayFab.MultiplayerModels;

public class Member : PlayFabBaseModel
{
	public Dictionary<string, string> MemberData; //Field offset: 0x10
	public EntityKey MemberEntity; //Field offset: 0x18
	public string PubSubConnectionHandle; //Field offset: 0x20

	public Member() { }

}

