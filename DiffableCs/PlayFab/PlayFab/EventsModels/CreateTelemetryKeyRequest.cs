namespace PlayFab.EventsModels;

public class CreateTelemetryKeyRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public EntityKey Entity; //Field offset: 0x20
	public string KeyName; //Field offset: 0x28

	public CreateTelemetryKeyRequest() { }

}

