namespace PlayFab.ClientModels;

public class GetAdPlacementsRequest : PlayFabRequestCommon
{
	public string AppId; //Field offset: 0x18
	public NameIdentifier Identifier; //Field offset: 0x20

	public GetAdPlacementsRequest() { }

}

