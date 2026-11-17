namespace PlayFab.ClientModels;

public class GetCharacterInventoryRequest : PlayFabRequestCommon
{
	public string CatalogVersion; //Field offset: 0x18
	public string CharacterId; //Field offset: 0x20
	public Dictionary<string, string> CustomTags; //Field offset: 0x28

	public GetCharacterInventoryRequest() { }

}

