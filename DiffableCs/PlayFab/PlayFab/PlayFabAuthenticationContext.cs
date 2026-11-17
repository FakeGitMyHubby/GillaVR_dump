namespace PlayFab;

public sealed class PlayFabAuthenticationContext
{
	public string ClientSessionTicket; //Field offset: 0x10
	public string PlayFabId; //Field offset: 0x18
	public string EntityToken; //Field offset: 0x20
	public string EntityId; //Field offset: 0x28
	public string EntityType; //Field offset: 0x30
	public string TelemetryKey; //Field offset: 0x38

	public PlayFabAuthenticationContext() { }

	public PlayFabAuthenticationContext(string clientSessionTicket, string entityToken, string playFabId, string entityId, string entityType, string telemetryKey = null) { }

	public void CopyFrom(PlayFabAuthenticationContext other) { }

	public void ForgetAllCredentials() { }

	public bool IsClientLoggedIn() { }

	public bool IsEntityLoggedIn() { }

	public bool IsTelemetryKeyProvided() { }

}

