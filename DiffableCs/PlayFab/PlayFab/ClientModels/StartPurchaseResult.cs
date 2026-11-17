namespace PlayFab.ClientModels;

public class StartPurchaseResult : PlayFabResultCommon
{
	public List<CartItem> Contents; //Field offset: 0x20
	public string OrderId; //Field offset: 0x28
	public List<PaymentOption> PaymentOptions; //Field offset: 0x30
	public Dictionary<string, int> VirtualCurrencyBalances; //Field offset: 0x38

	public StartPurchaseResult() { }

}

