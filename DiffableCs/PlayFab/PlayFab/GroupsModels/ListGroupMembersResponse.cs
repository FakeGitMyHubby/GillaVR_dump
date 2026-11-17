namespace PlayFab.GroupsModels;

public class ListGroupMembersResponse : PlayFabResultCommon
{
	public List<EntityMemberRole> Members; //Field offset: 0x20

	public ListGroupMembersResponse() { }

}

