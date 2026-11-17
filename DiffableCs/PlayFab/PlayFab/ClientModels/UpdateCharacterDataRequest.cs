namespace PlayFab.ClientModels;

public class UpdateCharacterDataRequest : PlayFabRequestCommon
{
	public string CharacterId; //Field offset: 0x18
	public Dictionary<string, string> CustomTags; //Field offset: 0x20
	public Dictionary<string, string> Data; //Field offset: 0x28
	public List<string> KeysToRemove; //Field offset: 0x30
	public Nullable<UserDataPermission> Permission; //Field offset: 0x38

	public UpdateCharacterDataRequest() { }

}

