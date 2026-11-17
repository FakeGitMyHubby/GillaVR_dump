namespace PlayFab.ClientModels;

public class ConfirmPurchaseRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public string OrderId; //Field offset: 0x20

	public ConfirmPurchaseRequest() { }

}

