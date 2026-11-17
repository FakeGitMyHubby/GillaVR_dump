namespace PlayFab.GroupsModels;

public class ListMembershipRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public EntityKey Entity; //Field offset: 0x20

	public ListMembershipRequest() { }

}

