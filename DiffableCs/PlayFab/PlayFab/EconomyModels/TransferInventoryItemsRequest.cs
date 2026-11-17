namespace PlayFab.EconomyModels;

public class TransferInventoryItemsRequest : PlayFabRequestCommon
{
	public Nullable<int> Amount; //Field offset: 0x18
	public Dictionary<string, string> CustomTags; //Field offset: 0x20
	public bool DeleteEmptyStacks; //Field offset: 0x28
	public string GivingCollectionId; //Field offset: 0x30
	public EntityKey GivingEntity; //Field offset: 0x38
	public string GivingETag; //Field offset: 0x40
	public InventoryItemReference GivingItem; //Field offset: 0x48
	public string IdempotencyId; //Field offset: 0x50
	public InitialValues NewStackValues; //Field offset: 0x58
	public string ReceivingCollectionId; //Field offset: 0x60
	public EntityKey ReceivingEntity; //Field offset: 0x68
	public InventoryItemReference ReceivingItem; //Field offset: 0x70

	public TransferInventoryItemsRequest() { }

}

