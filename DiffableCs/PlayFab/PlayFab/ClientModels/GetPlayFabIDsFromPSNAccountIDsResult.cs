namespace PlayFab.ClientModels;

public class GetPlayFabIDsFromPSNAccountIDsResult : PlayFabResultCommon
{
	public List<PSNAccountPlayFabIdPair> Data; //Field offset: 0x20

	public GetPlayFabIDsFromPSNAccountIDsResult() { }

}

