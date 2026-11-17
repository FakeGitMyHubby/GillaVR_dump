namespace PlayFab.ClientModels;

public class GetFriendsListResult : PlayFabResultCommon
{
	public List<FriendInfo> Friends; //Field offset: 0x20

	public GetFriendsListResult() { }

}

