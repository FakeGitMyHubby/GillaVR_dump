namespace PlayFab.EconomyModels;

public class GetItemModerationStateRequest : PlayFabRequestCommon
{
	public CatalogAlternateId AlternateId; //Field offset: 0x18
	public Dictionary<string, string> CustomTags; //Field offset: 0x20
	public string Id; //Field offset: 0x28

	public GetItemModerationStateRequest() { }

}

