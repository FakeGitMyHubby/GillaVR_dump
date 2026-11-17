namespace PlayFab.ClientModels;

public class GetCharacterLeaderboardRequest : PlayFabRequestCommon
{
	public Nullable<int> MaxResultsCount; //Field offset: 0x18
	public int StartPosition; //Field offset: 0x20
	public string StatisticName; //Field offset: 0x28

	public GetCharacterLeaderboardRequest() { }

}

