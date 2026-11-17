namespace PlayFab.EconomyModels;

public class RedeemNintendoEShopInventoryItemsRequest : PlayFabRequestCommon
{
	public string CollectionId; //Field offset: 0x18
	public Dictionary<string, string> CustomTags; //Field offset: 0x20
	public EntityKey Entity; //Field offset: 0x28
	public string NintendoServiceAccountIdToken; //Field offset: 0x30

	public RedeemNintendoEShopInventoryItemsRequest() { }

}

