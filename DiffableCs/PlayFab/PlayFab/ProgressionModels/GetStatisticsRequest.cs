namespace PlayFab.ProgressionModels;

public class GetStatisticsRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public EntityKey Entity; //Field offset: 0x20
	public List<string> StatisticNames; //Field offset: 0x28

	public GetStatisticsRequest() { }

}

