namespace PlayFab;

public class PlayFabAuthenticationInstanceAPI : INativeList<byte>
{
	public readonly PlayFabApiSettings apiSettings; //Field offset: 0x10
	public readonly PlayFabAuthenticationContext authenticationContext; //Field offset: 0x18

	public PlayFabAuthenticationInstanceAPI() { }

	public PlayFabAuthenticationInstanceAPI(PlayFabApiSettings settings) { }

	public PlayFabAuthenticationInstanceAPI(PlayFabAuthenticationContext context) { }

	public PlayFabAuthenticationInstanceAPI(PlayFabApiSettings settings, PlayFabAuthenticationContext context) { }

	public void AuthenticateGameServerWithCustomId(AuthenticateCustomIdRequest request, Action<AuthenticateCustomIdResult> resultCallback, Action<PlayFabError> errorCallback, object customData = null, Dictionary<string, string> extraHeaders = null) { }

	public void Delete(DeleteRequest request, Action<EmptyResponse> resultCallback, Action<PlayFabError> errorCallback, object customData = null, Dictionary<string, string> extraHeaders = null) { }

	public void ForgetAllCredentials() { }

	public void GetEntityToken(GetEntityTokenRequest request, Action<GetEntityTokenResponse> resultCallback, Action<PlayFabError> errorCallback, object customData = null, Dictionary<string, string> extraHeaders = null) { }

	public bool IsEntityLoggedIn() { }

	public void ValidateEntityToken(ValidateEntityTokenRequest request, Action<ValidateEntityTokenResponse> resultCallback, Action<PlayFabError> errorCallback, object customData = null, Dictionary<string, string> extraHeaders = null) { }

}

