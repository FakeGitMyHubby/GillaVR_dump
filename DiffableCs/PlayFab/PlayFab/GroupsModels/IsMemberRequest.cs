namespace PlayFab.GroupsModels;

public class IsMemberRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public EntityKey Entity; //Field offset: 0x20
	public EntityKey Group; //Field offset: 0x28
	public string RoleId; //Field offset: 0x30

	public IsMemberRequest() { }

}

