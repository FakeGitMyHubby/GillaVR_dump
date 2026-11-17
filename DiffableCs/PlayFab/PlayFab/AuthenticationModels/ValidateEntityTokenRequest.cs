namespace PlayFab.AuthenticationModels;

public class ValidateEntityTokenRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public string EntityToken; //Field offset: 0x20

	public ValidateEntityTokenRequest() { }

}

