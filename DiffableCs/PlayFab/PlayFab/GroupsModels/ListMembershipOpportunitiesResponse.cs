namespace PlayFab.GroupsModels;

public class ListMembershipOpportunitiesResponse : PlayFabResultCommon
{
	public List<GroupApplication> Applications; //Field offset: 0x20
	public List<GroupInvitation> Invitations; //Field offset: 0x28

	public ListMembershipOpportunitiesResponse() { }

}

