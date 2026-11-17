namespace PlayFab.EconomyModels;

public class GetTransactionHistoryRequest : PlayFabRequestCommon
{
	public string CollectionId; //Field offset: 0x18
	public string ContinuationToken; //Field offset: 0x20
	public int Count; //Field offset: 0x28
	public Dictionary<string, string> CustomTags; //Field offset: 0x30
	public EntityKey Entity; //Field offset: 0x38
	public string Filter; //Field offset: 0x40
	public string OrderBy; //Field offset: 0x48

	public GetTransactionHistoryRequest() { }

}

