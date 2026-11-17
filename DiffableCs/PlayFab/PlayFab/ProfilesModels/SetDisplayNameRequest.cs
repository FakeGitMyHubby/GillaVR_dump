namespace PlayFab.ProfilesModels;

public class SetDisplayNameRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public string DisplayName; //Field offset: 0x20
	public EntityKey Entity; //Field offset: 0x28
	public Nullable<int> ExpectedVersion; //Field offset: 0x30

	public SetDisplayNameRequest() { }

}

