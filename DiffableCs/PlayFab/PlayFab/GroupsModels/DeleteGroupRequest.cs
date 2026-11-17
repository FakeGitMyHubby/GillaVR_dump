namespace PlayFab.GroupsModels;

public class DeleteGroupRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public EntityKey Group; //Field offset: 0x20

	public DeleteGroupRequest() { }

}

