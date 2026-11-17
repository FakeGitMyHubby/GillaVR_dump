namespace PlayFab.AddonModels;

public class CreateOrUpdateFacebookRequest : PlayFabRequestCommon
{
	public string AppID; //Field offset: 0x18
	public string AppSecret; //Field offset: 0x20
	public Dictionary<string, string> CustomTags; //Field offset: 0x28
	public EntityKey Entity; //Field offset: 0x30
	public Nullable<bool> ErrorIfExists; //Field offset: 0x38
	public string NotificationEmail; //Field offset: 0x40

	public CreateOrUpdateFacebookRequest() { }

}

