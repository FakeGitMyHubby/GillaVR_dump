namespace PlayFab.ClientModels;

public class RemoveSharedGroupMembersRequest : PlayFabRequestCommon
{
	public List<string> PlayFabIds; //Field offset: 0x18
	public string SharedGroupId; //Field offset: 0x20

	public RemoveSharedGroupMembersRequest() { }

}

