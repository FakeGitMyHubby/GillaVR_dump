namespace PlayFab.ClientModels;

public class OpenTradeRequest : PlayFabRequestCommon
{
	public List<string> AllowedPlayerIds; //Field offset: 0x18
	public List<string> OfferedInventoryInstanceIds; //Field offset: 0x20
	public List<string> RequestedCatalogItemIds; //Field offset: 0x28

	public OpenTradeRequest() { }

}

