namespace PlayFab.EconomyModels;

public class SubtractInventoryItemsOperation : PlayFabBaseModel
{
	public Nullable<int> Amount; //Field offset: 0x10
	public bool DeleteEmptyStacks; //Field offset: 0x18
	public Nullable<double> DurationInSeconds; //Field offset: 0x20
	public InventoryItemReference Item; //Field offset: 0x30

	public SubtractInventoryItemsOperation() { }

}

