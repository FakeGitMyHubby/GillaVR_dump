namespace PlayFab.MultiplayerModels;

public class CancelMatchmakingTicketRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public string QueueName; //Field offset: 0x20
	public string TicketId; //Field offset: 0x28

	public CancelMatchmakingTicketRequest() { }

}

