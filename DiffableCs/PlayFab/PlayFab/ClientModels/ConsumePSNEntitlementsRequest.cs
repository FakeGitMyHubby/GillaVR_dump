namespace PlayFab.ClientModels;

public class ConsumePSNEntitlementsRequest : PlayFabRequestCommon
{
	public string CatalogVersion; //Field offset: 0x18
	public Dictionary<string, string> CustomTags; //Field offset: 0x20
	public int ServiceLabel; //Field offset: 0x28

	public ConsumePSNEntitlementsRequest() { }

}

