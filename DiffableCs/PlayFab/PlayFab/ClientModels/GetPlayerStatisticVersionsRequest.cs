namespace PlayFab.ClientModels;

public class GetPlayerStatisticVersionsRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public string StatisticName; //Field offset: 0x20

	public GetPlayerStatisticVersionsRequest() { }

}

