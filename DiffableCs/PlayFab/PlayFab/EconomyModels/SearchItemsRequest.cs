namespace PlayFab.EconomyModels;

public class SearchItemsRequest : PlayFabRequestCommon
{
	public string ContinuationToken; //Field offset: 0x18
	public int Count; //Field offset: 0x20
	public Dictionary<string, string> CustomTags; //Field offset: 0x28
	public EntityKey Entity; //Field offset: 0x30
	public string Filter; //Field offset: 0x38
	public string Language; //Field offset: 0x40
	public string OrderBy; //Field offset: 0x48
	public string Search; //Field offset: 0x50
	public string Select; //Field offset: 0x58
	public StoreReference Store; //Field offset: 0x60

	public SearchItemsRequest() { }

}

