namespace PlayFab.ProgressionModels;

public class DeleteLeaderboardEntriesRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public List<string> EntityIds; //Field offset: 0x20
	public string Name; //Field offset: 0x28

	public DeleteLeaderboardEntriesRequest() { }

}

