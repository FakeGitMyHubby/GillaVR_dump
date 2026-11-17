namespace PlayFab.ClientModels;

public class GetSharedGroupDataRequest : PlayFabRequestCommon
{
	public Nullable<bool> GetMembers; //Field offset: 0x18
	public List<string> Keys; //Field offset: 0x20
	public string SharedGroupId; //Field offset: 0x28

	public GetSharedGroupDataRequest() { }

}

