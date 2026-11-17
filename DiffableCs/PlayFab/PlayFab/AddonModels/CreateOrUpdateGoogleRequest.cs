namespace PlayFab.AddonModels;

public class CreateOrUpdateGoogleRequest : PlayFabRequestCommon
{
	public string AppLicenseKey; //Field offset: 0x18
	public string AppPackageID; //Field offset: 0x20
	public Dictionary<string, string> CustomTags; //Field offset: 0x28
	public EntityKey Entity; //Field offset: 0x30
	public Nullable<bool> ErrorIfExists; //Field offset: 0x38
	public string OAuthClientID; //Field offset: 0x40
	public string OAuthClientSecret; //Field offset: 0x48
	public string OAuthCustomRedirectUri; //Field offset: 0x50
	public string ServiceAccountKey; //Field offset: 0x58

	public CreateOrUpdateGoogleRequest() { }

}

