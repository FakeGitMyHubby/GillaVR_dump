namespace PlayFab.ProgressionModels;

public class GetLeaderboardAroundEntityRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public EntityKey Entity; //Field offset: 0x20
	public string LeaderboardName; //Field offset: 0x28
	public uint MaxSurroundingEntries; //Field offset: 0x30
	public Nullable<uint> Version; //Field offset: 0x34

	public GetLeaderboardAroundEntityRequest() { }

}

