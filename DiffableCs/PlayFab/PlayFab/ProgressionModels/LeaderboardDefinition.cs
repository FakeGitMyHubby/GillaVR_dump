namespace PlayFab.ProgressionModels;

public class LeaderboardDefinition : PlayFabBaseModel
{
	public List<LeaderboardColumn> Columns; //Field offset: 0x10
	public DateTime Created; //Field offset: 0x18
	public string EntityType; //Field offset: 0x20
	public LeaderboardEventEmissionConfig EventEmissionConfig; //Field offset: 0x28
	public Nullable<DateTime> LastResetTime; //Field offset: 0x30
	public string Name; //Field offset: 0x40
	public int SizeLimit; //Field offset: 0x48
	public uint Version; //Field offset: 0x4C
	public VersionConfiguration VersionConfiguration; //Field offset: 0x50

	public LeaderboardDefinition() { }

}

