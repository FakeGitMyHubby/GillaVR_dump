namespace PlayFab.EventsModels;

public class SetTelemetryKeyActiveRequest : PlayFabRequestCommon
{
	public bool Active; //Field offset: 0x18
	public Dictionary<string, string> CustomTags; //Field offset: 0x20
	public EntityKey Entity; //Field offset: 0x28
	public string KeyName; //Field offset: 0x30

	public SetTelemetryKeyActiveRequest() { }

}

