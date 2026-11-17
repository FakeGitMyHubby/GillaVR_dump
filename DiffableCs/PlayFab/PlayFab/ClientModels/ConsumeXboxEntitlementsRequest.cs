namespace PlayFab.ClientModels;

public class ConsumeXboxEntitlementsRequest : PlayFabRequestCommon
{
	public string CatalogVersion; //Field offset: 0x18
	public Dictionary<string, string> CustomTags; //Field offset: 0x20
	public string XboxToken; //Field offset: 0x28

	public ConsumeXboxEntitlementsRequest() { }

}

