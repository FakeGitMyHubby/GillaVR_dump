namespace PlayFab.EconomyModels;

public class GetItemPublishStatusRequest : PlayFabRequestCommon
{
	public CatalogAlternateId AlternateId; //Field offset: 0x18
	public Dictionary<string, string> CustomTags; //Field offset: 0x20
	public EntityKey Entity; //Field offset: 0x28
	public string Id; //Field offset: 0x30

	public GetItemPublishStatusRequest() { }

}

