namespace PlayFab.ProfilesModels;

public class SetProfileLanguageRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public EntityKey Entity; //Field offset: 0x20
	public Nullable<int> ExpectedVersion; //Field offset: 0x28
	public string Language; //Field offset: 0x30

	public SetProfileLanguageRequest() { }

}

