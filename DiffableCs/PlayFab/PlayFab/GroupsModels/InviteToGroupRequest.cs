namespace PlayFab.GroupsModels;

public class InviteToGroupRequest : PlayFabRequestCommon
{
	public Nullable<bool> AutoAcceptOutstandingApplication; //Field offset: 0x18
	public Dictionary<string, string> CustomTags; //Field offset: 0x20
	public EntityKey Entity; //Field offset: 0x28
	public EntityKey Group; //Field offset: 0x30
	public string RoleId; //Field offset: 0x38

	public InviteToGroupRequest() { }

}

