namespace PlayFab.ClientModels;

public class WriteClientPlayerEventRequest : PlayFabRequestCommon
{
	public Dictionary<string, object> Body; //Field offset: 0x18
	public Dictionary<string, string> CustomTags; //Field offset: 0x20
	public string EventName; //Field offset: 0x28
	public Nullable<DateTime> Timestamp; //Field offset: 0x30

	public WriteClientPlayerEventRequest() { }

}

