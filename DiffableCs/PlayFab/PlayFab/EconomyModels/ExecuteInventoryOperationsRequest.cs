namespace PlayFab.EconomyModels;

public class ExecuteInventoryOperationsRequest : PlayFabRequestCommon
{
	public string CollectionId; //Field offset: 0x18
	public Dictionary<string, string> CustomTags; //Field offset: 0x20
	public EntityKey Entity; //Field offset: 0x28
	public string ETag; //Field offset: 0x30
	public string IdempotencyId; //Field offset: 0x38
	public List<InventoryOperation> Operations; //Field offset: 0x40

	public ExecuteInventoryOperationsRequest() { }

}

