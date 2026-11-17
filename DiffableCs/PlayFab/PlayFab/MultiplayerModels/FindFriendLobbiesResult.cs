namespace PlayFab.MultiplayerModels;

public class FindFriendLobbiesResult : PlayFabResultCommon
{
	public List<FriendLobbySummary> Lobbies; //Field offset: 0x20
	public PaginationResponse Pagination; //Field offset: 0x28

	public FindFriendLobbiesResult() { }

}

