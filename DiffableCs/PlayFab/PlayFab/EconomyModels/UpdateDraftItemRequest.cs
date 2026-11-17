namespace PlayFab.EconomyModels;

public class UpdateDraftItemRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public CatalogItem Item; //Field offset: 0x20
	public bool Publish; //Field offset: 0x28

	public UpdateDraftItemRequest() { }

}

