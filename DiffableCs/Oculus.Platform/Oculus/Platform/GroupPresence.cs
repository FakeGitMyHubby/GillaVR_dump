namespace Oculus.Platform;

public static class GroupPresence
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Converter<ulong, string> <>9__6_0; //Field offset: 0x8
		public static Converter<ulong, string> <>9__8_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal string <GetEntriesByIds>b__6_0(ulong id) { }

		internal string <InviteUsers>b__8_0(ulong id) { }

	}


	public static Request Clear() { }

	public static Request<DestinationList> GetDestinations() { }

	public static Request<UserList> GetInvitableUsers(InviteOptions options) { }

	public static Request<ApplicationInviteList> GetNextApplicationInviteListPage(ApplicationInviteList list) { }

	public static Request<DestinationList> GetNextDestinationListPage(DestinationList list) { }

	public static Request<ApplicationInviteList> GetPreviousApplicationInviteListPage(ApplicationInviteList list) { }

	public static Request<DestinationList> GetPreviousDestinationListPage(DestinationList list) { }

	public static Request<ApplicationInviteList> GetSentInvites() { }

	public static Request<InvitePanelResultInfo> LaunchInvitePanel(InviteOptions options) { }

	public static Request LaunchMultiplayerErrorDialog(MultiplayerErrorOptions options) { }

	public static Request<RejoinDialogResult> LaunchRejoinDialog(string lobby_session_id, string match_session_id, string destination_api_name) { }

	public static Request LaunchRosterPanel(RosterOptions options) { }

	public static Request<SendInvitesResult> SendInvites(ulong[] userIds) { }

	public static Request Set(GroupPresenceOptions groupPresenceOptions) { }

	public static Request SetDeeplinkMessageOverride(string deeplinkMessage) { }

	public static Request SetDestination(string api_name) { }

	public static void SetInvitationsSentNotificationCallback(Callback<LaunchInvitePanelFlowResult> callback) { }

	public static Request SetIsJoinable(bool is_joinable) { }

	public static void SetJoinIntentReceivedNotificationCallback(Callback<GroupPresenceJoinIntent> callback) { }

	public static void SetLeaveIntentReceivedNotificationCallback(Callback<GroupPresenceLeaveIntent> callback) { }

	public static Request SetLobbySession(string id) { }

	public static Request SetMatchSession(string id) { }

}

