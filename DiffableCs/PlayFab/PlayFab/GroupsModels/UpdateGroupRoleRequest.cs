namespace PlayFab.GroupsModels;

public class UpdateGroupRoleRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public Nullable<int> ExpectedProfileVersion; //Field offset: 0x20
	public EntityKey Group; //Field offset: 0x28
	public string RoleId; //Field offset: 0x30
	public string RoleName; //Field offset: 0x38

	public UpdateGroupRoleRequest() { }

}

