namespace PlayFab.ClientModels;

public class ConsumeMicrosoftStoreEntitlementsRequest : PlayFabRequestCommon
{
	public string CatalogVersion; //Field offset: 0x18
	public Dictionary<string, string> CustomTags; //Field offset: 0x20
	public MicrosoftStorePayload MarketplaceSpecificData; //Field offset: 0x28

	public ConsumeMicrosoftStoreEntitlementsRequest() { }

}

