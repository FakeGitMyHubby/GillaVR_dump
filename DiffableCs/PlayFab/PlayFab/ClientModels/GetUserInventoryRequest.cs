namespace PlayFab.ClientModels;

public class GetUserInventoryRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18

	public GetUserInventoryRequest() { }

}

