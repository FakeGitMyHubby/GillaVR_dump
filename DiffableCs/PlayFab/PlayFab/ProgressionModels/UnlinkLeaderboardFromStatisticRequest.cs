namespace PlayFab.ProgressionModels;

public class UnlinkLeaderboardFromStatisticRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public string Name; //Field offset: 0x20
	public string StatisticName; //Field offset: 0x28

	public UnlinkLeaderboardFromStatisticRequest() { }

}

