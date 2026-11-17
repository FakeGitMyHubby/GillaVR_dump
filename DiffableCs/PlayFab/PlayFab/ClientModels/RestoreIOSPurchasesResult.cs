namespace PlayFab.ClientModels;

public class RestoreIOSPurchasesResult : PlayFabResultCommon
{
	public List<PurchaseReceiptFulfillment> Fulfillments; //Field offset: 0x20

	public RestoreIOSPurchasesResult() { }

}

