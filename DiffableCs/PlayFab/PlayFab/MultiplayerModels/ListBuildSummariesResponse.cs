namespace PlayFab.MultiplayerModels;

public class ListBuildSummariesResponse : PlayFabResultCommon
{
	public List<BuildSummary> BuildSummaries; //Field offset: 0x20
	public int PageSize; //Field offset: 0x28
	public string SkipToken; //Field offset: 0x30

	public ListBuildSummariesResponse() { }

}

