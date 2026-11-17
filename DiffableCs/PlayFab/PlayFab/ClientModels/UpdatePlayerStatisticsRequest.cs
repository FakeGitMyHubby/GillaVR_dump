namespace PlayFab.ClientModels;

public class UpdatePlayerStatisticsRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public List<StatisticUpdate> Statistics; //Field offset: 0x20

	public UpdatePlayerStatisticsRequest() { }

}

