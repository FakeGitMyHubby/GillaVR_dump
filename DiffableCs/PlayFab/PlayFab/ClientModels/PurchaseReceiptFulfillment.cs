namespace PlayFab.ClientModels;

public class PurchaseReceiptFulfillment : PlayFabBaseModel
{
	public List<ItemInstance> FulfilledItems; //Field offset: 0x10
	public string RecordedPriceSource; //Field offset: 0x18
	public string RecordedTransactionCurrency; //Field offset: 0x20
	public Nullable<uint> RecordedTransactionTotal; //Field offset: 0x28

	public PurchaseReceiptFulfillment() { }

}

