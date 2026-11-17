namespace PlayFab.ProgressionModels;

public class StatisticDefinition : PlayFabBaseModel
{
	public List<string> AggregationDestinations; //Field offset: 0x10
	public List<string> AggregationSources; //Field offset: 0x18
	public List<StatisticColumn> Columns; //Field offset: 0x20
	public DateTime Created; //Field offset: 0x28
	public string EntityType; //Field offset: 0x30
	public StatisticsEventEmissionConfig EventEmissionConfig; //Field offset: 0x38
	public Nullable<DateTime> LastResetTime; //Field offset: 0x40
	public List<string> LinkedLeaderboardNames; //Field offset: 0x50
	public string Name; //Field offset: 0x58
	public uint Version; //Field offset: 0x60
	public VersionConfiguration VersionConfiguration; //Field offset: 0x68

	public StatisticDefinition() { }

}

