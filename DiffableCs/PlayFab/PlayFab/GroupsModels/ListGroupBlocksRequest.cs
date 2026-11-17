namespace PlayFab.GroupsModels;

public class ListGroupBlocksRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public EntityKey Group; //Field offset: 0x20

	public ListGroupBlocksRequest() { }

}

