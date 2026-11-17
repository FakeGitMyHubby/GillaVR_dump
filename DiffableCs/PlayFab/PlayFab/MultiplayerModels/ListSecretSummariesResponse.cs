namespace PlayFab.MultiplayerModels;

public class ListSecretSummariesResponse : PlayFabResultCommon
{
	public int PageSize; //Field offset: 0x20
	public List<SecretSummary> SecretSummaries; //Field offset: 0x28
	public string SkipToken; //Field offset: 0x30

	public ListSecretSummariesResponse() { }

}

