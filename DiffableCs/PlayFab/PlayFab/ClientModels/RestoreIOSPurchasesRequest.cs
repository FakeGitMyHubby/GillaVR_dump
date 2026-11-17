namespace PlayFab.ClientModels;

public class RestoreIOSPurchasesRequest : PlayFabRequestCommon
{
	public string CatalogVersion; //Field offset: 0x18
	public Dictionary<string, string> CustomTags; //Field offset: 0x20
	public string ReceiptData; //Field offset: 0x28

	public RestoreIOSPurchasesRequest() { }

}

