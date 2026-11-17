namespace PlayFab.EconomyModels;

public class GetDraftItemsRequest : PlayFabRequestCommon
{
	public List<CatalogAlternateId> AlternateIds; //Field offset: 0x18
	public string ContinuationToken; //Field offset: 0x20
	public Nullable<int> Count; //Field offset: 0x28
	public Dictionary<string, string> CustomTags; //Field offset: 0x30
	public EntityKey Entity; //Field offset: 0x38
	public List<string> Ids; //Field offset: 0x40

	public GetDraftItemsRequest() { }

}

