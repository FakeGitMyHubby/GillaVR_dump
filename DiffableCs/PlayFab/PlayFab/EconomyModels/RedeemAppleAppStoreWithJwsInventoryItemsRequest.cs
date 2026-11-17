namespace PlayFab.EconomyModels;

public class RedeemAppleAppStoreWithJwsInventoryItemsRequest : PlayFabRequestCommon
{
	public string CollectionId; //Field offset: 0x18
	public Dictionary<string, string> CustomTags; //Field offset: 0x20
	public EntityKey Entity; //Field offset: 0x28
	public List<string> JWSTransactions; //Field offset: 0x30

	public RedeemAppleAppStoreWithJwsInventoryItemsRequest() { }

}

