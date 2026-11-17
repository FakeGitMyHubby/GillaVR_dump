namespace PlayFab.EventsModels;

public class WriteEventsResponse : PlayFabResultCommon
{
	public List<string> AssignedEventIds; //Field offset: 0x20

	public WriteEventsResponse() { }

}

