namespace PlayFab.GroupsModels;

public class CreateGroupRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public EntityKey Entity; //Field offset: 0x20
	public string GroupName; //Field offset: 0x28

	public CreateGroupRequest() { }

}

