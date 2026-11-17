namespace PlayFab.ClientModels;

public class GetTitleNewsResult : PlayFabResultCommon
{
	public List<TitleNewsItem> News; //Field offset: 0x20

	public GetTitleNewsResult() { }

}

