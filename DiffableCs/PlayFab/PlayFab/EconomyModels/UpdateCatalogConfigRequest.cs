namespace PlayFab.EconomyModels;

public class UpdateCatalogConfigRequest : PlayFabRequestCommon
{
	public CatalogConfig Config; //Field offset: 0x18
	public Dictionary<string, string> CustomTags; //Field offset: 0x20

	public UpdateCatalogConfigRequest() { }

}

