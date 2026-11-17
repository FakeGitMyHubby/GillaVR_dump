namespace PlayFab.EconomyModels;

public class TransactionPurchaseDetails : PlayFabBaseModel
{
	public string ItemFriendlyId; //Field offset: 0x10
	public string ItemId; //Field offset: 0x18
	public string StoreFriendlyId; //Field offset: 0x20
	public string StoreId; //Field offset: 0x28

	public TransactionPurchaseDetails() { }

}

