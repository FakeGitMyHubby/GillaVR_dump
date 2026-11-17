namespace PlayFab.ClientModels;

public class RegisterPlayFabUserRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public string DisplayName; //Field offset: 0x20
	public string Email; //Field offset: 0x28
	public string EncryptedRequest; //Field offset: 0x30
	public GetPlayerCombinedInfoRequestParams InfoRequestParameters; //Field offset: 0x38
	public string Password; //Field offset: 0x40
	public string PlayerSecret; //Field offset: 0x48
	public Nullable<bool> RequireBothUsernameAndEmail; //Field offset: 0x50
	public string TitleId; //Field offset: 0x58
	public string Username; //Field offset: 0x60

	public RegisterPlayFabUserRequest() { }

}

