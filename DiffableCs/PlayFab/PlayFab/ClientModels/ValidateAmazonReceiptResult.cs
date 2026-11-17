namespace PlayFab.ClientModels;

public class ValidateAmazonReceiptResult : PlayFabResultCommon
{
	public List<PurchaseReceiptFulfillment> Fulfillments; //Field offset: 0x20

	public ValidateAmazonReceiptResult() { }

}

