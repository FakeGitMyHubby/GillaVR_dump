namespace PlayFab.ClientModels;

public class GetPlayerCombinedInfoResult : PlayFabResultCommon
{
	public GetPlayerCombinedInfoResultPayload InfoResultPayload; //Field offset: 0x20
	public string PlayFabId; //Field offset: 0x28

	public GetPlayerCombinedInfoResult() { }

}

