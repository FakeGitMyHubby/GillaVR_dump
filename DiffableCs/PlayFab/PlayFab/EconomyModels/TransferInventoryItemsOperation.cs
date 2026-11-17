namespace PlayFab.EconomyModels;

public class TransferInventoryItemsOperation : PlayFabBaseModel
{
	public Nullable<int> Amount; //Field offset: 0x10
	public bool DeleteEmptyStacks; //Field offset: 0x18
	public InventoryItemReference GivingItem; //Field offset: 0x20
	public InitialValues NewStackValues; //Field offset: 0x28
	public InventoryItemReference ReceivingItem; //Field offset: 0x30

	public TransferInventoryItemsOperation() { }

}

