namespace PlayFab.ProgressionModels;

public class GetEntityLeaderboardRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public string LeaderboardName; //Field offset: 0x20
	public uint PageSize; //Field offset: 0x28
	public Nullable<uint> StartingPosition; //Field offset: 0x2C
	public Nullable<uint> Version; //Field offset: 0x34

	public GetEntityLeaderboardRequest() { }

}

