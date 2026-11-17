namespace PlayFab.ClientModels;

public class ValidateIOSReceiptRequest : PlayFabRequestCommon
{
	public string CatalogVersion; //Field offset: 0x18
	public string CurrencyCode; //Field offset: 0x20
	public Dictionary<string, string> CustomTags; //Field offset: 0x28
	public string JwsReceiptData; //Field offset: 0x30
	public int PurchasePrice; //Field offset: 0x38
	public string ReceiptData; //Field offset: 0x40

	public ValidateIOSReceiptRequest() { }

}

