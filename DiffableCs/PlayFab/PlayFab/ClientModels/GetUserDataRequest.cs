namespace PlayFab.ClientModels;

public class GetUserDataRequest : PlayFabRequestCommon
{
	public Nullable<uint> IfChangedFromDataVersion; //Field offset: 0x18
	public List<string> Keys; //Field offset: 0x20
	public string PlayFabId; //Field offset: 0x28

	public GetUserDataRequest() { }

}

