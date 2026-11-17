namespace PlayFab.ProgressionModels;

public class UpdateLeaderboardEntriesRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public List<LeaderboardEntryUpdate> Entries; //Field offset: 0x20
	public string LeaderboardName; //Field offset: 0x28

	public UpdateLeaderboardEntriesRequest() { }

}

