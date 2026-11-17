namespace PlayFab.EconomyModels;

public class GetTransactionHistoryResponse : PlayFabResultCommon
{
	public string ContinuationToken; //Field offset: 0x20
	public List<Transaction> Transactions; //Field offset: 0x28

	public GetTransactionHistoryResponse() { }

}

