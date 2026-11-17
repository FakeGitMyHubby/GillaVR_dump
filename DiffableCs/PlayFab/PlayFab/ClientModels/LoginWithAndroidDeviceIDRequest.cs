namespace PlayFab.ClientModels;

public class LoginWithAndroidDeviceIDRequest : PlayFabRequestCommon
{
	public string AndroidDevice; //Field offset: 0x18
	public string AndroidDeviceId; //Field offset: 0x20
	public Nullable<bool> CreateAccount; //Field offset: 0x28
	public Dictionary<string, string> CustomTags; //Field offset: 0x30
	public string EncryptedRequest; //Field offset: 0x38
	public GetPlayerCombinedInfoRequestParams InfoRequestParameters; //Field offset: 0x40
	public string OS; //Field offset: 0x48
	public string PlayerSecret; //Field offset: 0x50
	public string TitleId; //Field offset: 0x58

	public LoginWithAndroidDeviceIDRequest() { }

}

