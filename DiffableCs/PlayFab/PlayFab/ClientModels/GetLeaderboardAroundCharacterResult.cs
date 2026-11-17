namespace PlayFab.ClientModels;

public class GetLeaderboardAroundCharacterResult : PlayFabResultCommon
{
	public List<CharacterLeaderboardEntry> Leaderboard; //Field offset: 0x20

	public GetLeaderboardAroundCharacterResult() { }

}

