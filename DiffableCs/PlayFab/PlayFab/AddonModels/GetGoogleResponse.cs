namespace PlayFab.AddonModels;

public class GetGoogleResponse : PlayFabResultCommon
{
	public string AppPackageID; //Field offset: 0x20
	public bool Created; //Field offset: 0x28
	public string OAuthClientID; //Field offset: 0x30
	public string OauthCustomRedirectUri; //Field offset: 0x38

	public GetGoogleResponse() { }

}

