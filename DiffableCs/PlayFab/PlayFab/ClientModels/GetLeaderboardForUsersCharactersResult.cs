namespace PlayFab.ClientModels;

public class GetLeaderboardForUsersCharactersResult : PlayFabResultCommon
{
	public List<CharacterLeaderboardEntry> Leaderboard; //Field offset: 0x20

	public GetLeaderboardForUsersCharactersResult() { }

}

