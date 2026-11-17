namespace PlayFab.ClientModels;

public class GetPlayFabIDsFromGameCenterIDsResult : PlayFabResultCommon
{
	public List<GameCenterPlayFabIdPair> Data; //Field offset: 0x20

	public GetPlayFabIDsFromGameCenterIDsResult() { }

}

