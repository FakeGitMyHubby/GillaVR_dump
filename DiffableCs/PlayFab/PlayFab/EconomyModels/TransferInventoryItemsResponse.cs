namespace PlayFab.EconomyModels;

public class TransferInventoryItemsResponse : PlayFabResultCommon
{
	public string GivingETag; //Field offset: 0x20
	public List<string> GivingTransactionIds; //Field offset: 0x28
	public string IdempotencyId; //Field offset: 0x30
	public string OperationStatus; //Field offset: 0x38
	public string OperationToken; //Field offset: 0x40
	public List<string> ReceivingTransactionIds; //Field offset: 0x48

	public TransferInventoryItemsResponse() { }

}

