namespace PlayFab.ClientModels;

public class GetPaymentTokenResult : PlayFabResultCommon
{
	public string OrderId; //Field offset: 0x20
	public string ProviderToken; //Field offset: 0x28

	public GetPaymentTokenResult() { }

}

