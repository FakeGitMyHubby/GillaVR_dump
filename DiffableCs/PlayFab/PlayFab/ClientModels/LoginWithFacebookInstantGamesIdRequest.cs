namespace PlayFab.ClientModels;

public class LoginWithFacebookInstantGamesIdRequest : PlayFabRequestCommon
{
	public Nullable<bool> CreateAccount; //Field offset: 0x18
	public Dictionary<string, string> CustomTags; //Field offset: 0x20
	public string EncryptedRequest; //Field offset: 0x28
	public string FacebookInstantGamesSignature; //Field offset: 0x30
	public GetPlayerCombinedInfoRequestParams InfoRequestParameters; //Field offset: 0x38
	public string PlayerSecret; //Field offset: 0x40
	public string TitleId; //Field offset: 0x48

	public LoginWithFacebookInstantGamesIdRequest() { }

}

