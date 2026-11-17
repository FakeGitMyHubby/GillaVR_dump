namespace PlayFab.EconomyModels;

public class CreateDraftItemRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public CatalogItem Item; //Field offset: 0x20
	public bool Publish; //Field offset: 0x28

	public CreateDraftItemRequest() { }

}

