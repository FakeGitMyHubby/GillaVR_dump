namespace PlayFab.ProgressionModels;

public class StatisticColumn : PlayFabBaseModel
{
	public StatisticAggregationMethod AggregationMethod; //Field offset: 0x10
	public string Name; //Field offset: 0x18

	public StatisticColumn() { }

}

