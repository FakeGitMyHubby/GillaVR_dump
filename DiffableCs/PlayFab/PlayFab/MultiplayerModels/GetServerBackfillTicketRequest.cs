namespace PlayFab.MultiplayerModels;

public class GetServerBackfillTicketRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public bool EscapeObject; //Field offset: 0x20
	public string QueueName; //Field offset: 0x28
	public string TicketId; //Field offset: 0x30

	public GetServerBackfillTicketRequest() { }

}

