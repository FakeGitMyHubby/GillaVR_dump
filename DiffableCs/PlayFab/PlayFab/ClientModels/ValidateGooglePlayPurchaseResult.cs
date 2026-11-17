namespace PlayFab.ClientModels;

public class ValidateGooglePlayPurchaseResult : PlayFabResultCommon
{
	public List<PurchaseReceiptFulfillment> Fulfillments; //Field offset: 0x20

	public ValidateGooglePlayPurchaseResult() { }

}

