namespace PlayFab.GroupsModels;

public class ApplyToGroupRequest : PlayFabRequestCommon
{
	public Nullable<bool> AutoAcceptOutstandingInvite; //Field offset: 0x18
	public Dictionary<string, string> CustomTags; //Field offset: 0x20
	public EntityKey Entity; //Field offset: 0x28
	public EntityKey Group; //Field offset: 0x30

	public ApplyToGroupRequest() { }

}

