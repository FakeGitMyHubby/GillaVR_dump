namespace PlayFab.ProgressionModels;

public class LeaderboardEntityRankOnVersionEndConfig : PlayFabBaseModel
{
	public EventType EventType; //Field offset: 0x10
	public int RankLimit; //Field offset: 0x14

	public LeaderboardEntityRankOnVersionEndConfig() { }

}

