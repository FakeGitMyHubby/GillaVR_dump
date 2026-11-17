namespace PlayFab.ClientModels;

public class GrantCharacterToUserRequest : PlayFabRequestCommon
{
	public string CatalogVersion; //Field offset: 0x18
	public string CharacterName; //Field offset: 0x20
	public Dictionary<string, string> CustomTags; //Field offset: 0x28
	public string ItemId; //Field offset: 0x30

	public GrantCharacterToUserRequest() { }

}

