namespace PlayFab.MultiplayerModels;

public class ListContainerImageTagsResponse : PlayFabResultCommon
{
	public int PageSize; //Field offset: 0x20
	public string SkipToken; //Field offset: 0x28
	public List<string> Tags; //Field offset: 0x30

	public ListContainerImageTagsResponse() { }

}

