namespace PlayFab.MultiplayerModels;

public class ListContainerImageTagsRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public string ImageName; //Field offset: 0x20
	public Nullable<int> PageSize; //Field offset: 0x28
	public string SkipToken; //Field offset: 0x30

	public ListContainerImageTagsRequest() { }

}

