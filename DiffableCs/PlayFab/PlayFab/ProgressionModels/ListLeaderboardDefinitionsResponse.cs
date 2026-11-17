namespace PlayFab.ProgressionModels;

public class ListLeaderboardDefinitionsResponse : PlayFabResultCommon
{
	public List<LeaderboardDefinition> LeaderboardDefinitions; //Field offset: 0x20
	public int PageSize; //Field offset: 0x28
	public string SkipToken; //Field offset: 0x30

	public ListLeaderboardDefinitionsResponse() { }

}

