namespace PlayFab.MultiplayerModels;

public class FindFriendLobbiesRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public Nullable<ExternalFriendSources> ExternalPlatformFriends; //Field offset: 0x20
	public string Filter; //Field offset: 0x28
	public string OrderBy; //Field offset: 0x30
	public PaginationRequest Pagination; //Field offset: 0x38
	public string XboxToken; //Field offset: 0x40

	public FindFriendLobbiesRequest() { }

}

