namespace PlayFab.AddonModels;

public class CreateOrUpdateFacebookInstantGamesRequest : PlayFabRequestCommon
{
	public string AppID; //Field offset: 0x18
	public string AppSecret; //Field offset: 0x20
	public Dictionary<string, string> CustomTags; //Field offset: 0x28
	public EntityKey Entity; //Field offset: 0x30
	public Nullable<bool> ErrorIfExists; //Field offset: 0x38

	public CreateOrUpdateFacebookInstantGamesRequest() { }

}

