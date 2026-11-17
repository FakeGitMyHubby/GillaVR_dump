namespace PlayFab.ClientModels;

public class RefreshPSNAuthTokenRequest : PlayFabRequestCommon
{
	public string AuthCode; //Field offset: 0x18
	public Nullable<int> IssuerId; //Field offset: 0x20
	public string RedirectUri; //Field offset: 0x28

	public RefreshPSNAuthTokenRequest() { }

}

