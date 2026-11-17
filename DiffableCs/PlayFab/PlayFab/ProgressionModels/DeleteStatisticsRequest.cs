namespace PlayFab.ProgressionModels;

public class DeleteStatisticsRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public EntityKey Entity; //Field offset: 0x20
	public List<StatisticDelete> Statistics; //Field offset: 0x28

	public DeleteStatisticsRequest() { }

}

