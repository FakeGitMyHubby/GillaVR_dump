namespace PlayFab.ProgressionModels;

public class GetStatisticsForEntitiesResponse : PlayFabResultCommon
{
	public Dictionary<string, StatisticColumnCollection> ColumnDetails; //Field offset: 0x20
	public List<EntityStatistics> EntitiesStatistics; //Field offset: 0x28

	public GetStatisticsForEntitiesResponse() { }

}

