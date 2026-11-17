namespace PlayFab.ProgressionModels;

public class GetEntityLeaderboardResponse : PlayFabResultCommon
{
	public List<LeaderboardColumn> Columns; //Field offset: 0x20
	public uint EntryCount; //Field offset: 0x28
	public Nullable<DateTime> NextReset; //Field offset: 0x30
	public List<EntityLeaderboardEntry> Rankings; //Field offset: 0x40
	public uint Version; //Field offset: 0x48

	public GetEntityLeaderboardResponse() { }

}

