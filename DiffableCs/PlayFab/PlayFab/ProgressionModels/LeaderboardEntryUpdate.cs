namespace PlayFab.ProgressionModels;

public class LeaderboardEntryUpdate : PlayFabBaseModel
{
	public string EntityId; //Field offset: 0x10
	public string Metadata; //Field offset: 0x18
	public List<string> Scores; //Field offset: 0x20

	public LeaderboardEntryUpdate() { }

}

