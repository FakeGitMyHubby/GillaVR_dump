namespace PlayFab.ProgressionModels;

public class GetFriendLeaderboardForEntityRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public EntityKey Entity; //Field offset: 0x20
	public Nullable<ExternalFriendSources> ExternalFriendSources; //Field offset: 0x28
	public string LeaderboardName; //Field offset: 0x30
	public Nullable<uint> Version; //Field offset: 0x38
	public string XboxToken; //Field offset: 0x40

	public GetFriendLeaderboardForEntityRequest() { }

}

