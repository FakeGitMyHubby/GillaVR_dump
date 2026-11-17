namespace PlayFab.ClientModels;

public class GetLeaderboardAroundCharacterRequest : PlayFabRequestCommon
{
	public string CharacterId; //Field offset: 0x18
	public Nullable<int> MaxResultsCount; //Field offset: 0x20
	public string StatisticName; //Field offset: 0x28

	public GetLeaderboardAroundCharacterRequest() { }

}

