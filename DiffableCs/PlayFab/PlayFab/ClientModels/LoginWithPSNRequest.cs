namespace PlayFab.ClientModels;

public class LoginWithPSNRequest : PlayFabRequestCommon
{
	public string AuthCode; //Field offset: 0x18
	public string AuthVersion; //Field offset: 0x20
	public Nullable<bool> CreateAccount; //Field offset: 0x28
	public Dictionary<string, string> CustomTags; //Field offset: 0x30
	public string EncryptedRequest; //Field offset: 0x38
	public GetPlayerCombinedInfoRequestParams InfoRequestParameters; //Field offset: 0x40
	public Nullable<int> IssuerId; //Field offset: 0x48
	public string PlayerSecret; //Field offset: 0x50
	public string RedirectUri; //Field offset: 0x58
	public string TitleId; //Field offset: 0x60

	public LoginWithPSNRequest() { }

}

