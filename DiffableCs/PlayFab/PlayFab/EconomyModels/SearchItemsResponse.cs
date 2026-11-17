namespace PlayFab.EconomyModels;

public class SearchItemsResponse : PlayFabResultCommon
{
	public string ContinuationToken; //Field offset: 0x20
	public List<CatalogItem> Items; //Field offset: 0x28

	public SearchItemsResponse() { }

}

