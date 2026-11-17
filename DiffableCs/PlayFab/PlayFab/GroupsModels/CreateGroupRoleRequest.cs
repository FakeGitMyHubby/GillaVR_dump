namespace PlayFab.GroupsModels;

public class CreateGroupRoleRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public EntityKey Group; //Field offset: 0x20
	public string RoleId; //Field offset: 0x28
	public string RoleName; //Field offset: 0x30

	public CreateGroupRoleRequest() { }

}

