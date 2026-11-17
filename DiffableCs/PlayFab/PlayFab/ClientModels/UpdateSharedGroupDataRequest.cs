namespace PlayFab.ClientModels;

public class UpdateSharedGroupDataRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public Dictionary<string, string> Data; //Field offset: 0x20
	public List<string> KeysToRemove; //Field offset: 0x28
	public Nullable<UserDataPermission> Permission; //Field offset: 0x30
	public string SharedGroupId; //Field offset: 0x38

	public UpdateSharedGroupDataRequest() { }

}

