namespace PlayFab.ClientModels;

public class StartPurchaseRequest : PlayFabRequestCommon
{
	public string CatalogVersion; //Field offset: 0x18
	public Dictionary<string, string> CustomTags; //Field offset: 0x20
	public List<ItemPurchaseRequest> Items; //Field offset: 0x28
	public string StoreId; //Field offset: 0x30

	public StartPurchaseRequest() { }

}

