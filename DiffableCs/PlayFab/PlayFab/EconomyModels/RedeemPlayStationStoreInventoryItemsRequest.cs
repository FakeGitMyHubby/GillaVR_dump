namespace PlayFab.EconomyModels;

public class RedeemPlayStationStoreInventoryItemsRequest : PlayFabRequestCommon
{
	public string AuthorizationCode; //Field offset: 0x18
	public string CollectionId; //Field offset: 0x20
	public Dictionary<string, string> CustomTags; //Field offset: 0x28
	public EntityKey Entity; //Field offset: 0x30
	public string RedirectUri; //Field offset: 0x38
	public string ServiceLabel; //Field offset: 0x40

	public RedeemPlayStationStoreInventoryItemsRequest() { }

}

