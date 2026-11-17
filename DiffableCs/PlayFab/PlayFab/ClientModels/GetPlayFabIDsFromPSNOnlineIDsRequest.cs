namespace PlayFab.ClientModels;

public class GetPlayFabIDsFromPSNOnlineIDsRequest : PlayFabRequestCommon
{
	public Nullable<int> IssuerId; //Field offset: 0x18
	public List<string> PSNOnlineIDs; //Field offset: 0x20
	public string SandboxId; //Field offset: 0x28

	public GetPlayFabIDsFromPSNOnlineIDsRequest() { }

}

