namespace PlayFab.EconomyModels;

public class ExecuteTransferOperationsRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public string GivingCollectionId; //Field offset: 0x20
	public EntityKey GivingEntity; //Field offset: 0x28
	public string GivingETag; //Field offset: 0x30
	public string IdempotencyId; //Field offset: 0x38
	public List<TransferInventoryItemsOperation> Operations; //Field offset: 0x40
	public string ReceivingCollectionId; //Field offset: 0x48
	public EntityKey ReceivingEntity; //Field offset: 0x50

	public ExecuteTransferOperationsRequest() { }

}

