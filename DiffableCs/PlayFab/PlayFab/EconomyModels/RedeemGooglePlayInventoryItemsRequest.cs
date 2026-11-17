namespace PlayFab.EconomyModels;

public class RedeemGooglePlayInventoryItemsRequest : PlayFabRequestCommon
{
	public string CollectionId; //Field offset: 0x18
	public Dictionary<string, string> CustomTags; //Field offset: 0x20
	public EntityKey Entity; //Field offset: 0x28
	public List<GooglePlayProductPurchase> Purchases; //Field offset: 0x30

	public RedeemGooglePlayInventoryItemsRequest() { }

}

