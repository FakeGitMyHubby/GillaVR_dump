namespace PlayFab.AuthenticationModels;

public class GetEntityTokenRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18

	public GetEntityTokenRequest() { }

}

