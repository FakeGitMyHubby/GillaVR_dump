namespace PlayFab.MultiplayerModels;

public class FindLobbiesRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public string Filter; //Field offset: 0x20
	public string OrderBy; //Field offset: 0x28
	public PaginationRequest Pagination; //Field offset: 0x30

	public FindLobbiesRequest() { }

}

