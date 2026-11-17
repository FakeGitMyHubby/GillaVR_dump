namespace Oculus.Platform;

public static class Users
{

	public static Request<User> Get(ulong userID) { }

	public static Request<string> GetAccessToken() { }

	public static Request<BlockedUserList> GetBlockedUsers() { }

	public static Request<LinkedAccountList> GetLinkedAccounts(UserOptions userOptions) { }

	public static Request<User> GetLoggedInUser() { }

	public static Request<UserList> GetLoggedInUserFriends() { }

	[Obsolete("Deprecated: This function is no longer supported")]
	public static string GetLoggedInUserLocale() { }

	public static Request<User> GetLoggedInUserManagedInfo() { }

	public static Request<BlockedUserList> GetNextBlockedUserListPage(BlockedUserList list) { }

	public static Request<LinkedAccountList> GetNextLinkedAccountListPage(LinkedAccountList list) { }

	public static Request<SdkAccountList> GetNextSdkAccountListPage(SdkAccountList list) { }

	public static Request<UserCapabilityList> GetNextUserCapabilityListPage(UserCapabilityList list) { }

	public static Request<UserList> GetNextUserListPage(UserList list) { }

	public static Request<OrgScopedID> GetOrgScopedID(ulong userID) { }

	public static Request<BlockedUserList> GetPreviousBlockedUserListPage(BlockedUserList list) { }

	public static Request<LinkedAccountList> GetPreviousLinkedAccountListPage(LinkedAccountList list) { }

	public static Request<SdkAccountList> GetPreviousSdkAccountListPage(SdkAccountList list) { }

	public static Request<UserCapabilityList> GetPreviousUserCapabilityListPage(UserCapabilityList list) { }

	public static Request<UserList> GetPreviousUserListPage(UserList list) { }

	public static Request<SdkAccountList> GetSdkAccounts() { }

	public static Request<UserCapabilityList> GetUserCapabilities() { }

	public static Request<UserProof> GetUserProof() { }

	public static Request<LaunchAvacamSettingsResult> LaunchAvacamSettings() { }

	public static Request<LaunchBlockFlowResult> LaunchBlockFlow(ulong userID) { }

	public static Request<LaunchFriendRequestFlowResult> LaunchFriendRequestFlow(ulong userID) { }

	public static Request<LaunchUnblockFlowResult> LaunchUnblockFlow(ulong userID) { }

	public static Request<string> NewTestUser() { }

	public static Request<string> NewTestUserFriends() { }

	public static Request<AndroidJavaObject> SendAuthUrl(string authUrl) { }

}

