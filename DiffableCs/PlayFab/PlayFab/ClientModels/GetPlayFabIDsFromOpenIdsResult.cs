namespace PlayFab.ClientModels;

public class GetPlayFabIDsFromOpenIdsResult : PlayFabResultCommon
{
	public List<OpenIdSubjectIdentifierPlayFabIdPair> Data; //Field offset: 0x20

	public GetPlayFabIDsFromOpenIdsResult() { }

}

