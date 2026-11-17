namespace PlayFab.ClientModels;

public class GetPlayerStatisticsRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public List<string> StatisticNames; //Field offset: 0x20
	public List<StatisticNameVersion> StatisticNameVersions; //Field offset: 0x28

	public GetPlayerStatisticsRequest() { }

}

