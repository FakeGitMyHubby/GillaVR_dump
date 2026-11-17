namespace PlayFab.ClientModels;

public class GetPlayerStatisticsResult : PlayFabResultCommon
{
	public List<StatisticValue> Statistics; //Field offset: 0x20

	public GetPlayerStatisticsResult() { }

}

