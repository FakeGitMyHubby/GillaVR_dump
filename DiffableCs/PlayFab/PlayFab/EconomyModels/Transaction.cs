namespace PlayFab.EconomyModels;

public class Transaction : PlayFabBaseModel
{
	public string ApiName; //Field offset: 0x10
	public TransactionClawbackDetails ClawbackDetails; //Field offset: 0x18
	public Dictionary<string, string> CustomTags; //Field offset: 0x20
	public string ItemType; //Field offset: 0x28
	public List<TransactionOperation> Operations; //Field offset: 0x30
	public string OperationType; //Field offset: 0x38
	public TransactionPurchaseDetails PurchaseDetails; //Field offset: 0x40
	public TransactionRedeemDetails RedeemDetails; //Field offset: 0x48
	public DateTime Timestamp; //Field offset: 0x50
	public string TransactionId; //Field offset: 0x58
	public TransactionTransferDetails TransferDetails; //Field offset: 0x60

	public Transaction() { }

}

