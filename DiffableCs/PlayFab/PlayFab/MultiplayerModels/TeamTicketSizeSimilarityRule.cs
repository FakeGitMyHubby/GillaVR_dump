namespace PlayFab.MultiplayerModels;

public class TeamTicketSizeSimilarityRule : PlayFabBaseModel
{
	public string Name; //Field offset: 0x10
	public Nullable<uint> SecondsUntilOptional; //Field offset: 0x18

	public TeamTicketSizeSimilarityRule() { }

}

