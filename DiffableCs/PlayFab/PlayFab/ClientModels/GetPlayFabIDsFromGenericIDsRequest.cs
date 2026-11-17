namespace PlayFab.ClientModels;

public class GetPlayFabIDsFromGenericIDsRequest : PlayFabRequestCommon
{
	public List<GenericServiceId> GenericIDs; //Field offset: 0x18

	public GetPlayFabIDsFromGenericIDsRequest() { }

}

