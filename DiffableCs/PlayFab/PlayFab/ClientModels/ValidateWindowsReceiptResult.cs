namespace PlayFab.ClientModels;

public class ValidateWindowsReceiptResult : PlayFabResultCommon
{
	public List<PurchaseReceiptFulfillment> Fulfillments; //Field offset: 0x20

	public ValidateWindowsReceiptResult() { }

}

