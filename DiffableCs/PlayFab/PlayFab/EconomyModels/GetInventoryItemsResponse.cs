namespace PlayFab.EconomyModels;

public class GetInventoryItemsResponse : PlayFabResultCommon
{
	public string ContinuationToken; //Field offset: 0x20
	public string ETag; //Field offset: 0x28
	public List<InventoryItem> Items; //Field offset: 0x30

	public GetInventoryItemsResponse() { }

}

