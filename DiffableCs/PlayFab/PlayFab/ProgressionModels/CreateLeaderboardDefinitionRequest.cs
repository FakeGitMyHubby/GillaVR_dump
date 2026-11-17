namespace PlayFab.ProgressionModels;

public class CreateLeaderboardDefinitionRequest : PlayFabRequestCommon
{
	public List<LeaderboardColumn> Columns; //Field offset: 0x18
	public Dictionary<string, string> CustomTags; //Field offset: 0x20
	public string EntityType; //Field offset: 0x28
	public LeaderboardEventEmissionConfig EventEmissionConfig; //Field offset: 0x30
	public string Name; //Field offset: 0x38
	public int SizeLimit; //Field offset: 0x40
	public VersionConfiguration VersionConfiguration; //Field offset: 0x48

	public CreateLeaderboardDefinitionRequest() { }

}

