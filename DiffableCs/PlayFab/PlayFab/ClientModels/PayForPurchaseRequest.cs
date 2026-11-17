namespace PlayFab.ClientModels;

public class PayForPurchaseRequest : PlayFabRequestCommon
{
	public string Currency; //Field offset: 0x18
	public Dictionary<string, string> CustomTags; //Field offset: 0x20
	public string OrderId; //Field offset: 0x28
	public string ProviderName; //Field offset: 0x30
	public string ProviderTransactionId; //Field offset: 0x38

	public PayForPurchaseRequest() { }

}

