namespace PlayFab.ClientModels;

public class GetFriendsListRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public Nullable<ExternalFriendSources> ExternalPlatformFriends; //Field offset: 0x20
	public Nullable<bool> NamespaceWide; //Field offset: 0x28
	public PlayerProfileViewConstraints ProfileConstraints; //Field offset: 0x30
	public string XboxToken; //Field offset: 0x38

	public GetFriendsListRequest() { }

}

