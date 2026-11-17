namespace PlayFab.AuthenticationModels;

public class AuthenticateCustomIdRequest : PlayFabRequestCommon
{
	public string CustomId; //Field offset: 0x18
	public Dictionary<string, string> CustomTags; //Field offset: 0x20

	public AuthenticateCustomIdRequest() { }

}

