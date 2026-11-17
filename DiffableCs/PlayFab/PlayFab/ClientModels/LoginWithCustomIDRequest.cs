namespace PlayFab.ClientModels;

public class LoginWithCustomIDRequest : PlayFabRequestCommon
{
	public Nullable<bool> CreateAccount; //Field offset: 0x18
	public string CustomId; //Field offset: 0x20
	public Dictionary<string, string> CustomTags; //Field offset: 0x28
	public string EncryptedRequest; //Field offset: 0x30
	public GetPlayerCombinedInfoRequestParams InfoRequestParameters; //Field offset: 0x38
	public string PlayerSecret; //Field offset: 0x40
	public string TitleId; //Field offset: 0x48

	public LoginWithCustomIDRequest() { }

}

