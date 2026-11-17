namespace PlayFab.EventsModels;

public class EventContents : PlayFabBaseModel
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x10
	public EntityKey Entity; //Field offset: 0x18
	public string EventNamespace; //Field offset: 0x20
	public string Name; //Field offset: 0x28
	public string OriginalId; //Field offset: 0x30
	public Nullable<DateTime> OriginalTimestamp; //Field offset: 0x38
	public object Payload; //Field offset: 0x48
	public string PayloadJSON; //Field offset: 0x50

	public EventContents() { }

}

