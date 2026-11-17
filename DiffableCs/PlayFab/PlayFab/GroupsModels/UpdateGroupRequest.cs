namespace PlayFab.GroupsModels;

public class UpdateGroupRequest : PlayFabRequestCommon
{
	public string AdminRoleId; //Field offset: 0x18
	public Dictionary<string, string> CustomTags; //Field offset: 0x20
	public Nullable<int> ExpectedProfileVersion; //Field offset: 0x28
	public EntityKey Group; //Field offset: 0x30
	public string GroupName; //Field offset: 0x38
	public string MemberRoleId; //Field offset: 0x40

	public UpdateGroupRequest() { }

}

