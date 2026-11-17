namespace PlayFab.ClientModels;

public class GetLeaderboardAroundPlayerRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public Nullable<int> MaxResultsCount; //Field offset: 0x20
	public string PlayFabId; //Field offset: 0x28
	public PlayerProfileViewConstraints ProfileConstraints; //Field offset: 0x30
	public string StatisticName; //Field offset: 0x38
	public Nullable<int> Version; //Field offset: 0x40

	public GetLeaderboardAroundPlayerRequest() { }

}

