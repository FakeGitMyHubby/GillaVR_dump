namespace PlayFab.ClientModels;

public class WriteClientCharacterEventRequest : PlayFabRequestCommon
{
	public Dictionary<string, object> Body; //Field offset: 0x18
	public string CharacterId; //Field offset: 0x20
	public Dictionary<string, string> CustomTags; //Field offset: 0x28
	public string EventName; //Field offset: 0x30
	public Nullable<DateTime> Timestamp; //Field offset: 0x38

	public WriteClientCharacterEventRequest() { }

}

