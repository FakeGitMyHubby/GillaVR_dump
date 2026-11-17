namespace PlayFab.ProgressionModels;

public class UpdateStatisticsResponse : PlayFabResultCommon
{
	public Dictionary<string, StatisticColumnCollection> ColumnDetails; //Field offset: 0x20
	public EntityKey Entity; //Field offset: 0x28
	public Dictionary<string, EntityStatisticValue> Statistics; //Field offset: 0x30

	public UpdateStatisticsResponse() { }

}

