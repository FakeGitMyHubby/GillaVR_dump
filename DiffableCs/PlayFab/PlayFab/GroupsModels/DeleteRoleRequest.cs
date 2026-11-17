namespace PlayFab.GroupsModels;

public class DeleteRoleRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public EntityKey Group; //Field offset: 0x20
	public string RoleId; //Field offset: 0x28

	public DeleteRoleRequest() { }

}

