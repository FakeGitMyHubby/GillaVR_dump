namespace Oculus.Platform;

public class Message`1 : Message
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_1
	{
		public Message<PlatformInitialize> message; //Field offset: 0x10
		public <>c__DisplayClass5_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass5_1() { }

		internal void <AsyncInitialize>b__1(object _) { }

	}

	private static readonly JsonSerializerSettings DeserializationSettings; //Field offset: 0x0
	public T Data; //Field offset: 0x0

	public Type DataType
	{
		 get { } //Length: 56
	}

	private static Message`1() { }

	public Message`1(ulong requestID, ulong sessionID, int cookie, string data, HorizonStatus status) { }

	public Type get_DataType() { }

	public override AchievementDefinitionList GetAchievementDefinitions() { }

	public override AchievementProgressList GetAchievementProgressList() { }

	public override AchievementUpdate GetAchievementUpdate() { }

	public override AppDownloadProgressResult GetAppDownloadProgressResult() { }

	public override AppDownloadResult GetAppDownloadResult() { }

	public override ApplicationInviteList GetApplicationInviteList() { }

	public override ApplicationVersion GetApplicationVersion() { }

	public override AssetDetails GetAssetDetails() { }

	public override AssetDetailsList GetAssetDetailsList() { }

	public override AssetFileDeleteResult GetAssetFileDeleteResult() { }

	public override AssetFileDownloadCancelResult GetAssetFileDownloadCancelResult() { }

	public override AssetFileDownloadResult GetAssetFileDownloadResult() { }

	public override AssetFileDownloadUpdate GetAssetFileDownloadUpdate() { }

	public override AvatarEditorResult GetAvatarEditorResult() { }

	public override BlockedUserList GetBlockedUserList() { }

	public override Challenge GetChallenge() { }

	public override ChallengeEntryList GetChallengeEntryList() { }

	public override ChallengeList GetChallengeList() { }

	public override DestinationList GetDestinationList() { }

	public override GroupPresenceJoinIntent GetGroupPresenceJoinIntent() { }

	public override GroupPresenceLeaveIntent GetGroupPresenceLeaveIntent() { }

	public override InvitePanelResultInfo GetInvitePanelResultInfo() { }

	public override LaunchBlockFlowResult GetLaunchBlockFlowResult() { }

	public override LaunchFriendRequestFlowResult GetLaunchFriendRequestFlowResult() { }

	public override LaunchInvitePanelFlowResult GetLaunchInvitePanelFlowResult() { }

	public override LaunchReportFlowResult GetLaunchReportFlowResult() { }

	public override LaunchUnblockFlowResult GetLaunchUnblockFlowResult() { }

	public override bool GetLeaderboardDidUpdate() { }

	public override LeaderboardEntryList GetLeaderboardEntryList() { }

	public override LeaderboardList GetLeaderboardList() { }

	public override LinkedAccountList GetLinkedAccountList() { }

	public override LivestreamingStartResult GetLivestreamingStartResult() { }

	public override LivestreamingStatus GetLivestreamingStatus() { }

	public override MicrophoneAvailabilityState GetMicrophoneAvailabilityState() { }

	public override NetSyncConnection GetNetSyncConnection() { }

	public override NetSyncSessionList GetNetSyncSessionList() { }

	public override NetSyncSessionsChangedNotification GetNetSyncSessionsChangedNotification() { }

	public override NetSyncSetSessionPropertyResult GetNetSyncSetSessionPropertyResult() { }

	public override NetSyncVoipAttenuationValueList GetNetSyncVoipAttenuationValueList() { }

	public override OrgScopedID GetOrgScopedID() { }

	public override Party GetParty() { }

	public override PartyID GetPartyID() { }

	public override PartyUpdateNotification GetPartyUpdateNotification() { }

	public override PlatformInitialize GetPlatformInitialize() { }

	public override ProductList GetProductList() { }

	public override Purchase GetPurchase() { }

	public override PurchaseList GetPurchaseList() { }

	public override PushNotificationResult GetPushNotificationResult() { }

	public override RejoinDialogResult GetRejoinDialogResult() { }

	public override SdkAccountList GetSdkAccountList() { }

	public override SendInvitesResult GetSendInvitesResult() { }

	public override ShareMediaResult GetShareMediaResult() { }

	public override string GetString() { }

	public override SystemVoipState GetSystemVoipState() { }

	public override User GetUser() { }

	public override UserAccountAgeCategory GetUserAccountAgeCategory() { }

	public override UserCapabilityList GetUserCapabilityList() { }

	public override UserList GetUserList() { }

	public override UserProof GetUserProof() { }

}

