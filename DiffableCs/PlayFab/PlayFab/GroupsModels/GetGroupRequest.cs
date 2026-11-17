namespace PlayFab.GroupsModels;

public class GetGroupRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public EntityKey Group; //Field offset: 0x20
	public string GroupName; //Field offset: 0x28

	public GetGroupRequest() { }

}

