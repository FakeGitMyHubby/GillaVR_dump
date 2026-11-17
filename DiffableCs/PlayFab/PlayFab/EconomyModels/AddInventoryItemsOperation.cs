namespace PlayFab.EconomyModels;

public class AddInventoryItemsOperation : PlayFabBaseModel
{
	public Nullable<int> Amount; //Field offset: 0x10
	public Nullable<double> DurationInSeconds; //Field offset: 0x18
	public InventoryItemReference Item; //Field offset: 0x28
	public InitialValues NewStackValues; //Field offset: 0x30

	public AddInventoryItemsOperation() { }

}

