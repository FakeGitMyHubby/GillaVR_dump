namespace PlayFab.ClientModels;

public class UpdateUserDataRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public Dictionary<string, string> Data; //Field offset: 0x20
	public List<string> KeysToRemove; //Field offset: 0x28
	public Nullable<UserDataPermission> Permission; //Field offset: 0x30

	public UpdateUserDataRequest() { }

}

