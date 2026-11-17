namespace PlayFab.EconomyModels;

public class DeleteInventoryItemsRequest : PlayFabRequestCommon
{
	public string CollectionId; //Field offset: 0x18
	public Dictionary<string, string> CustomTags; //Field offset: 0x20
	public EntityKey Entity; //Field offset: 0x28
	public string ETag; //Field offset: 0x30
	public string IdempotencyId; //Field offset: 0x38
	public InventoryItemReference Item; //Field offset: 0x40

	public DeleteInventoryItemsRequest() { }

}

