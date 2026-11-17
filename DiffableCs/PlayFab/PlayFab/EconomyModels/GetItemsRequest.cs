namespace PlayFab.EconomyModels;

public class GetItemsRequest : PlayFabRequestCommon
{
	public List<CatalogAlternateId> AlternateIds; //Field offset: 0x18
	public Dictionary<string, string> CustomTags; //Field offset: 0x20
	public EntityKey Entity; //Field offset: 0x28
	public List<string> Ids; //Field offset: 0x30

	public GetItemsRequest() { }

}

