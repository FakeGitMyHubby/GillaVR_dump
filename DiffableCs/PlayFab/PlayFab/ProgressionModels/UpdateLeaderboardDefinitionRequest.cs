namespace PlayFab.ProgressionModels;

public class UpdateLeaderboardDefinitionRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public LeaderboardEventEmissionConfig EventEmissionConfig; //Field offset: 0x20
	public string Name; //Field offset: 0x28
	public Nullable<int> SizeLimit; //Field offset: 0x30
	public VersionConfiguration VersionConfiguration; //Field offset: 0x38

	public UpdateLeaderboardDefinitionRequest() { }

}

