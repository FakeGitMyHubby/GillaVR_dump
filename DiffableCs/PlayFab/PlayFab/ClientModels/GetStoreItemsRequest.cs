namespace PlayFab.ClientModels;

public class GetStoreItemsRequest : PlayFabRequestCommon
{
	public string CatalogVersion; //Field offset: 0x18
	public string StoreId; //Field offset: 0x20

	public GetStoreItemsRequest() { }

}

