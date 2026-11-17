namespace PlayFab;

public class PlayFabLocalizationInstanceAPI : Action<GetEntityProfilesResponse>
{
	public readonly PlayFabApiSettings apiSettings; //Field offset: 0x10
	public readonly PlayFabAuthenticationContext authenticationContext; //Field offset: 0x18

	public PlayFabLocalizationInstanceAPI(PlayFabAuthenticationContext context) { }

	public PlayFabLocalizationInstanceAPI(PlayFabApiSettings settings, PlayFabAuthenticationContext context) { }

	public void ForgetAllCredentials() { }

	public void GetLanguageList(GetLanguageListRequest request, Action<GetLanguageListResponse> resultCallback, Action<PlayFabError> errorCallback, object customData = null, Dictionary<string, string> extraHeaders = null) { }

	public bool IsEntityLoggedIn() { }

}

