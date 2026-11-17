namespace PlayFab.ProgressionModels;

public class CreateStatisticDefinitionRequest : PlayFabRequestCommon
{
	public List<string> AggregationSources; //Field offset: 0x18
	public List<StatisticColumn> Columns; //Field offset: 0x20
	public Dictionary<string, string> CustomTags; //Field offset: 0x28
	public string EntityType; //Field offset: 0x30
	public StatisticsEventEmissionConfig EventEmissionConfig; //Field offset: 0x38
	public string Name; //Field offset: 0x40
	public VersionConfiguration VersionConfiguration; //Field offset: 0x48

	public CreateStatisticDefinitionRequest() { }

}

