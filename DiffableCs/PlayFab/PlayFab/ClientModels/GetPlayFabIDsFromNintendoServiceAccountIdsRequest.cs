namespace PlayFab.ClientModels;

public class GetPlayFabIDsFromNintendoServiceAccountIdsRequest : PlayFabRequestCommon
{
	public string Issuer; //Field offset: 0x18
	public List<string> NintendoAccountIds; //Field offset: 0x20

	public GetPlayFabIDsFromNintendoServiceAccountIdsRequest() { }

}

