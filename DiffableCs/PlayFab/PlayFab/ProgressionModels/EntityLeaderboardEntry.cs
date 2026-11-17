namespace PlayFab.ProgressionModels;

public class EntityLeaderboardEntry : PlayFabBaseModel
{
	public string DisplayName; //Field offset: 0x10
	public EntityKey Entity; //Field offset: 0x18
	public DateTime LastUpdated; //Field offset: 0x20
	public string Metadata; //Field offset: 0x28
	public int Rank; //Field offset: 0x30
	public List<string> Scores; //Field offset: 0x38

	public EntityLeaderboardEntry() { }

}

