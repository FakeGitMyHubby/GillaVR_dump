namespace PlayFab.ClientModels;

public class ValidateGooglePlayPurchaseRequest : PlayFabRequestCommon
{
	public string CatalogVersion; //Field offset: 0x18
	public string CurrencyCode; //Field offset: 0x20
	public Dictionary<string, string> CustomTags; //Field offset: 0x28
	public Nullable<uint> PurchasePrice; //Field offset: 0x30
	public string ReceiptJson; //Field offset: 0x38
	public string Signature; //Field offset: 0x40

	public ValidateGooglePlayPurchaseRequest() { }

}

