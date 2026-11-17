namespace PlayFab.ClientModels;

public class ValidateIOSReceiptResult : PlayFabResultCommon
{
	public List<PurchaseReceiptFulfillment> Fulfillments; //Field offset: 0x20

	public ValidateIOSReceiptResult() { }

}

