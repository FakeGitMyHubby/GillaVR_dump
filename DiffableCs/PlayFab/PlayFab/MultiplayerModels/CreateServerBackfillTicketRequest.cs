namespace PlayFab.MultiplayerModels;

public class CreateServerBackfillTicketRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public int GiveUpAfterSeconds; //Field offset: 0x20
	public List<MatchmakingPlayerWithTeamAssignment> Members; //Field offset: 0x28
	public string QueueName; //Field offset: 0x30
	public ServerDetails ServerDetails; //Field offset: 0x38

	public CreateServerBackfillTicketRequest() { }

}

