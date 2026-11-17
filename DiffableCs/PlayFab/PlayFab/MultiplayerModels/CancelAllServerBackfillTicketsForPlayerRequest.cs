namespace PlayFab.MultiplayerModels;

public class CancelAllServerBackfillTicketsForPlayerRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public EntityKey Entity; //Field offset: 0x20
	public string QueueName; //Field offset: 0x28

	public CancelAllServerBackfillTicketsForPlayerRequest() { }

}

