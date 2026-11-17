namespace PlayFab.EconomyModels;

public class ExecuteInventoryOperationsResponse : PlayFabResultCommon
{
	public string ETag; //Field offset: 0x20
	public string IdempotencyId; //Field offset: 0x28
	public List<string> TransactionIds; //Field offset: 0x30

	public ExecuteInventoryOperationsResponse() { }

}

