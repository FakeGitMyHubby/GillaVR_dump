namespace PlayFab.ProgressionModels;

public class GetStatisticDefinitionResponse : PlayFabResultCommon
{
	public List<string> AggregationDestinations; //Field offset: 0x20
	public List<string> AggregationSources; //Field offset: 0x28
	public List<StatisticColumn> Columns; //Field offset: 0x30
	public DateTime Created; //Field offset: 0x38
	public string EntityType; //Field offset: 0x40
	public StatisticsEventEmissionConfig EventEmissionConfig; //Field offset: 0x48
	public Nullable<DateTime> LastResetTime; //Field offset: 0x50
	public List<string> LinkedLeaderboardNames; //Field offset: 0x60
	public string Name; //Field offset: 0x68
	public uint Version; //Field offset: 0x70
	public VersionConfiguration VersionConfiguration; //Field offset: 0x78

	public GetStatisticDefinitionResponse() { }

}

