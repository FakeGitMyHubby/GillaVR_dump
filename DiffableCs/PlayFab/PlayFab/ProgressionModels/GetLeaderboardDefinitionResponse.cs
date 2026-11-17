namespace PlayFab.ProgressionModels;

public class GetLeaderboardDefinitionResponse : PlayFabResultCommon
{
	public List<LeaderboardColumn> Columns; //Field offset: 0x20
	public DateTime Created; //Field offset: 0x28
	public string EntityType; //Field offset: 0x30
	public LeaderboardEventEmissionConfig EventEmissionConfig; //Field offset: 0x38
	public Nullable<DateTime> LastResetTime; //Field offset: 0x40
	public string Name; //Field offset: 0x50
	public int SizeLimit; //Field offset: 0x58
	public uint Version; //Field offset: 0x5C
	public VersionConfiguration VersionConfiguration; //Field offset: 0x60

	public GetLeaderboardDefinitionResponse() { }

}

