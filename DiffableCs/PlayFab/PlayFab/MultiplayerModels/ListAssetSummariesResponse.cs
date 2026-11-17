namespace PlayFab.MultiplayerModels;

public class ListAssetSummariesResponse : PlayFabResultCommon
{
	public List<AssetSummary> AssetSummaries; //Field offset: 0x20
	public int PageSize; //Field offset: 0x28
	public string SkipToken; //Field offset: 0x30

	public ListAssetSummariesResponse() { }

}

