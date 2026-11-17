namespace PlayFab.ProgressionModels;

public class GetLeaderboardForEntitiesRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public List<string> EntityIds; //Field offset: 0x20
	public string LeaderboardName; //Field offset: 0x28
	public Nullable<uint> Version; //Field offset: 0x30

	public GetLeaderboardForEntitiesRequest() { }

}

