namespace PlayFab.AuthenticationModels;

public class AuthenticateCustomIdResult : PlayFabResultCommon
{
	public EntityTokenResponse EntityToken; //Field offset: 0x20
	public bool NewlyCreated; //Field offset: 0x28

	public AuthenticateCustomIdResult() { }

}

