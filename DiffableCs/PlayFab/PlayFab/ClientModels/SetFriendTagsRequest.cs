namespace PlayFab.ClientModels;

public class SetFriendTagsRequest : PlayFabRequestCommon
{
	public string FriendPlayFabId; //Field offset: 0x18
	public List<string> Tags; //Field offset: 0x20

	public SetFriendTagsRequest() { }

}

