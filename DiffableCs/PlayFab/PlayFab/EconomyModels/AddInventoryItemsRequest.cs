namespace PlayFab.EconomyModels;

public class AddInventoryItemsRequest : PlayFabRequestCommon
{
	public Nullable<int> Amount; //Field offset: 0x18
	public string CollectionId; //Field offset: 0x20
	public Dictionary<string, string> CustomTags; //Field offset: 0x28
	public Nullable<double> DurationInSeconds; //Field offset: 0x30
	public EntityKey Entity; //Field offset: 0x40
	public string ETag; //Field offset: 0x48
	public string IdempotencyId; //Field offset: 0x50
	public InventoryItemReference Item; //Field offset: 0x58
	public InitialValues NewStackValues; //Field offset: 0x60

	public AddInventoryItemsRequest() { }

}

