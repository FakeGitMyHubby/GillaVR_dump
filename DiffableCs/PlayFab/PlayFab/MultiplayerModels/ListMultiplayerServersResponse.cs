namespace PlayFab.MultiplayerModels;

public class ListMultiplayerServersResponse : PlayFabResultCommon
{
	public List<MultiplayerServerSummary> MultiplayerServerSummaries; //Field offset: 0x20
	public int PageSize; //Field offset: 0x28
	public string SkipToken; //Field offset: 0x30

	public ListMultiplayerServersResponse() { }

}

