namespace System.Diagnostics.Tracing;

public sealed class EventAttribute : Attribute
{
	private int <EventId>k__BackingField; //Field offset: 0x10
	private EventLevel <Level>k__BackingField; //Field offset: 0x14
	private EventKeywords <Keywords>k__BackingField; //Field offset: 0x18
	private string <Message>k__BackingField; //Field offset: 0x20

	private int EventId
	{
		 set { } //Length: 8
	}

	public EventKeywords Keywords
	{
		 set { } //Length: 8
	}

	public EventLevel Level
	{
		 set { } //Length: 8
	}

	public string Message
	{
		 set { } //Length: 8
	}

	public EventAttribute(int eventId) { }

	private void set_EventId(int value) { }

	public void set_Keywords(EventKeywords value) { }

	public void set_Level(EventLevel value) { }

	public void set_Message(string value) { }

}

