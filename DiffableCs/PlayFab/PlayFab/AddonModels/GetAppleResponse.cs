namespace PlayFab.AddonModels;

public class GetAppleResponse : PlayFabResultCommon
{
	public string AppBundleId; //Field offset: 0x20
	public bool Created; //Field offset: 0x28
	public Nullable<bool> IgnoreExpirationDate; //Field offset: 0x29
	public Nullable<bool> RequireSecureAuthentication; //Field offset: 0x2B

	public GetAppleResponse() { }

}

