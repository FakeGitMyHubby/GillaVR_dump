namespace PlayFab.ClientModels;

public class GetFriendLeaderboardAroundPlayerRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public Nullable<ExternalFriendSources> ExternalPlatformFriends; //Field offset: 0x20
	public Nullable<int> MaxResultsCount; //Field offset: 0x28
	public string PlayFabId; //Field offset: 0x30
	public PlayerProfileViewConstraints ProfileConstraints; //Field offset: 0x38
	public string StatisticName; //Field offset: 0x40
	public Nullable<int> Version; //Field offset: 0x48
	public string XboxToken; //Field offset: 0x50

	public GetFriendLeaderboardAroundPlayerRequest() { }

}

