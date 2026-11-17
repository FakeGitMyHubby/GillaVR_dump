namespace PlayFab.ClientModels;

public class GetCharacterLeaderboardResult : PlayFabResultCommon
{
	public List<CharacterLeaderboardEntry> Leaderboard; //Field offset: 0x20

	public GetCharacterLeaderboardResult() { }

}

