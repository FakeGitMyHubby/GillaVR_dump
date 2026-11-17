namespace PlayFab.MultiplayerModels;

public class GetQueueStatisticsResult : PlayFabResultCommon
{
	public Nullable<uint> NumberOfPlayersMatching; //Field offset: 0x20
	public Statistics TimeToMatchStatisticsInSeconds; //Field offset: 0x28

	public GetQueueStatisticsResult() { }

}

