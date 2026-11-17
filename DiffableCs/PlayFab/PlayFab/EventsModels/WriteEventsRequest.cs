namespace PlayFab.EventsModels;

public class WriteEventsRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public List<EventContents> Events; //Field offset: 0x20

	public WriteEventsRequest() { }

}

