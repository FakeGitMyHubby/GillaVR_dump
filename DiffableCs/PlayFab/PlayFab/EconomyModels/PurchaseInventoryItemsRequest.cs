namespace PlayFab.EconomyModels;

public class PurchaseInventoryItemsRequest : PlayFabRequestCommon
{
	public Nullable<int> Amount; //Field offset: 0x18
	public string CollectionId; //Field offset: 0x20
	public Dictionary<string, string> CustomTags; //Field offset: 0x28
	public bool DeleteEmptyStacks; //Field offset: 0x30
	public Nullable<double> DurationInSeconds; //Field offset: 0x38
	public EntityKey Entity; //Field offset: 0x48
	public string ETag; //Field offset: 0x50
	public string IdempotencyId; //Field offset: 0x58
	public InventoryItemReference Item; //Field offset: 0x60
	public InitialValues NewStackValues; //Field offset: 0x68
	public List<PurchasePriceAmount> PriceAmounts; //Field offset: 0x70
	public string StoreId; //Field offset: 0x78

	public PurchaseInventoryItemsRequest() { }

}

