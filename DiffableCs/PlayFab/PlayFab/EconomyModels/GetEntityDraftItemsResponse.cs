namespace PlayFab.EconomyModels;

public class GetEntityDraftItemsResponse : PlayFabResultCommon
{
	public string ContinuationToken; //Field offset: 0x20
	public List<CatalogItem> Items; //Field offset: 0x28

	public GetEntityDraftItemsResponse() { }

}

