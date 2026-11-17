namespace PlayFab.ClientModels;

public class GetTitleDataRequest : PlayFabRequestCommon
{
	public List<string> Keys; //Field offset: 0x18
	public string OverrideLabel; //Field offset: 0x20

	public GetTitleDataRequest() { }

}

