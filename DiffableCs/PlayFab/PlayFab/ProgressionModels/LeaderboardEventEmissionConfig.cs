namespace PlayFab.ProgressionModels;

public class LeaderboardEventEmissionConfig : PlayFabBaseModel
{
	public LeaderboardEntityRankOnVersionEndConfig EntityRankOnVersionEndConfig; //Field offset: 0x10
	public LeaderboardVersionEndConfig VersionEndConfig; //Field offset: 0x18

	public LeaderboardEventEmissionConfig() { }

}

