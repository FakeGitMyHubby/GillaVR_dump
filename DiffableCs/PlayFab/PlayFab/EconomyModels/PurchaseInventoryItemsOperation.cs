namespace PlayFab.EconomyModels;

public class PurchaseInventoryItemsOperation : PlayFabBaseModel
{
	public Nullable<int> Amount; //Field offset: 0x10
	public bool DeleteEmptyStacks; //Field offset: 0x18
	public Nullable<double> DurationInSeconds; //Field offset: 0x20
	public InventoryItemReference Item; //Field offset: 0x30
	public InitialValues NewStackValues; //Field offset: 0x38
	public List<PurchasePriceAmount> PriceAmounts; //Field offset: 0x40
	public string StoreId; //Field offset: 0x48

	public PurchaseInventoryItemsOperation() { }

}

