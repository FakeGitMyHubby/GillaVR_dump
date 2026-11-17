namespace PlayFab.ProgressionModels;

public class UpdateStatisticsRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public EntityKey Entity; //Field offset: 0x20
	public List<StatisticUpdate> Statistics; //Field offset: 0x28
	public string TransactionId; //Field offset: 0x30

	public UpdateStatisticsRequest() { }

}

