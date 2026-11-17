namespace Oculus.Platform;

public class Message
{
	public delegate Callback
	{

		public Callback(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(Message<T> message, AsyncCallback callback, object object) { }

		public virtual void EndInvoke(IAsyncResult result) { }

		public virtual void Invoke(Message<T> message) { }

	}

	public enum MessageType : uint
	{
		Unknown = null,
		AbuseReport_ReportRequestHandled = null,
		Achievements_AddCount = null,
		Achievements_AddFields = null,
		Achievements_GetAllDefinitions = null,
		Achievements_GetAllProgress = null,
		Achievements_GetDefinitionsByName = null,
		Achievements_GetNextAchievementDefinitionArrayPage = null,
		Achievements_GetNextAchievementProgressArrayPage = null,
		Achievements_GetProgressByName = null,
		Achievements_Unlock = null,
		ApplicationLifecycle_GetRegisteredPIDs = null,
		ApplicationLifecycle_GetSessionKey = null,
		ApplicationLifecycle_RegisterSessionKey = null,
		Application_CancelAppDownload = null,
		Application_CheckAppDownloadProgress = null,
		Application_GetVersion = null,
		Application_InstallAppUpdateAndRelaunch = null,
		Application_LaunchOtherApp = null,
		Application_StartAppDownload = null,
		AssetFile_Delete = null,
		AssetFile_DeleteById = null,
		AssetFile_DeleteByName = null,
		AssetFile_Download = null,
		AssetFile_DownloadById = null,
		AssetFile_DownloadByName = null,
		AssetFile_DownloadCancel = null,
		AssetFile_DownloadCancelById = null,
		AssetFile_DownloadCancelByName = null,
		AssetFile_GetList = null,
		AssetFile_Status = null,
		AssetFile_StatusById = null,
		AssetFile_StatusByName = null,
		Avatar_LaunchAvatarEditor = null,
		Challenges_Create = null,
		Challenges_DeclineInvite = null,
		Challenges_Delete = null,
		Challenges_Get = null,
		Challenges_GetEntries = null,
		Challenges_GetEntriesAfterRank = null,
		Challenges_GetEntriesByIds = null,
		Challenges_GetList = null,
		Challenges_GetNextChallenges = null,
		Challenges_GetNextEntries = null,
		Challenges_GetPreviousChallenges = null,
		Challenges_GetPreviousEntries = null,
		Challenges_Join = null,
		Challenges_Leave = null,
		Challenges_UpdateInfo = null,
		DeviceApplicationIntegrity_GetIntegrityToken = null,
		Entitlement_GetIsViewerEntitled = null,
		GroupPresence_Clear = null,
		GroupPresence_GetInvitableUsers = null,
		GroupPresence_GetNextApplicationInviteArrayPage = null,
		GroupPresence_GetSentInvites = null,
		GroupPresence_LaunchInvitePanel = null,
		GroupPresence_LaunchMultiplayerErrorDialog = null,
		GroupPresence_LaunchRejoinDialog = null,
		GroupPresence_LaunchRosterPanel = null,
		GroupPresence_SendInvites = null,
		GroupPresence_Set = null,
		GroupPresence_SetDeeplinkMessageOverride = null,
		GroupPresence_SetDestination = null,
		GroupPresence_SetIsJoinable = null,
		GroupPresence_SetLobbySession = null,
		GroupPresence_SetMatchSession = null,
		IAP_ConsumePurchase = null,
		IAP_GetNextProductArrayPage = null,
		IAP_GetNextPurchaseArrayPage = null,
		IAP_GetProductsBySKU = null,
		IAP_GetViewerPurchases = null,
		IAP_GetViewerPurchasesDurableCache = null,
		IAP_LaunchCheckoutFlow = null,
		LanguagePack_GetCurrent = null,
		LanguagePack_SetCurrent = null,
		Leaderboard_Get = null,
		Leaderboard_GetEntries = null,
		Leaderboard_GetEntriesAfterRank = null,
		Leaderboard_GetEntriesByIds = null,
		Leaderboard_GetNextEntries = null,
		Leaderboard_GetNextLeaderboardArrayPage = null,
		Leaderboard_GetPreviousEntries = null,
		Leaderboard_WriteEntry = null,
		Leaderboard_WriteEntryWithSupplementaryMetric = null,
		Media_ShareToFacebook = null,
		Notification_MarkAsRead = null,
		PushNotification_Register = null,
		RichPresence_Clear = null,
		RichPresence_GetDestinations = null,
		RichPresence_GetNextDestinationArrayPage = null,
		RichPresence_Set = null,
		UserAgeCategory_Get = null,
		UserAgeCategory_Report = null,
		User_Get = null,
		User_GetAccessToken = null,
		User_GetBlockedUsers = null,
		User_GetLinkedAccounts = null,
		User_GetLoggedInUser = null,
		User_GetLoggedInUserFriends = null,
		User_GetLoggedInUserManagedInfo = null,
		User_GetNextBlockedUserArrayPage = null,
		User_GetNextUserArrayPage = null,
		User_GetNextUserCapabilityArrayPage = null,
		User_GetOrgScopedID = null,
		User_GetSdkAccounts = null,
		User_GetUserProof = null,
		User_LaunchBlockFlow = null,
		User_LaunchFriendRequestFlow = null,
		User_LaunchUnblockFlow = null,
		Voip_GetMicrophoneAvailability = null,
		Voip_SetSystemVoipSuppressed = null,
		Notification_AbuseReport_ReportButtonPressed = null,
		Notification_ApplicationLifecycle_LaunchIntentChanged = null,
		Notification_AssetFile_DownloadUpdate = null,
		Notification_GroupPresence_InvitationsSent = null,
		Notification_GroupPresence_JoinIntentReceived = null,
		Notification_GroupPresence_LeaveIntentReceived = null,
		Notification_HTTP_Transfer = null,
		Notification_Livestreaming_StatusChange = null,
		Notification_NetSync_ConnectionStatusChanged = null,
		Notification_NetSync_SessionsChanged = null,
		Notification_Party_PartyUpdate = null,
		Notification_Voip_MicrophoneAvailabilityStateUpdate = null,
		Notification_Voip_SystemVoipState = null,
		Notification_Vrcamera_GetDataChannelMessageUpdate = null,
		Notification_Vrcamera_GetSurfaceUpdate = null,
		Platform_InitializeWithAccessToken = null,
		Platform_InitializeStandaloneOculus = null,
		Platform_InitializeAndroidAsynchronous = null,
		Platform_InitializeWindowsAsynchronous = null,
		Notification_Session_InvitationsSent = null,
	}

	public ulong requestID; //Field offset: 0x10
	public ulong sessionID; //Field offset: 0x18
	public int cookie; //Field offset: 0x20
	public string data; //Field offset: 0x28
	public HorizonStatus status; //Field offset: 0x30
	private Error error; //Field offset: 0x38

	public bool IsError
	{
		 get { } //Length: 32
	}

	public ulong RequestID
	{
		 get { } //Length: 8
	}

	[Obsolete("Type checking is no longer necessary — the OnComplete callback guarantees the correct type. This property always returns Unknown. If needed, use Message<T>.DataType instead.", True)]
	public MessageType Type
	{
		 get { } //Length: 8
	}

	public Message(ulong requestID, ulong sessionID, int cookie, string data, HorizonStatus status) { }

	public bool get_IsError() { }

	public ulong get_RequestID() { }

	public MessageType get_Type() { }

	public virtual AchievementDefinitionList GetAchievementDefinitions() { }

	public virtual AchievementProgressList GetAchievementProgressList() { }

	public virtual AchievementUpdate GetAchievementUpdate() { }

	public virtual AppDownloadProgressResult GetAppDownloadProgressResult() { }

	public virtual AppDownloadResult GetAppDownloadResult() { }

	public virtual ApplicationInviteList GetApplicationInviteList() { }

	public virtual ApplicationVersion GetApplicationVersion() { }

	public virtual AssetDetails GetAssetDetails() { }

	public virtual AssetDetailsList GetAssetDetailsList() { }

	public virtual AssetFileDeleteResult GetAssetFileDeleteResult() { }

	public virtual AssetFileDownloadCancelResult GetAssetFileDownloadCancelResult() { }

	public virtual AssetFileDownloadResult GetAssetFileDownloadResult() { }

	public virtual AssetFileDownloadUpdate GetAssetFileDownloadUpdate() { }

	public virtual AvatarEditorResult GetAvatarEditorResult() { }

	public virtual BlockedUserList GetBlockedUserList() { }

	public virtual Challenge GetChallenge() { }

	public virtual ChallengeEntryList GetChallengeEntryList() { }

	public virtual ChallengeList GetChallengeList() { }

	public virtual DestinationList GetDestinationList() { }

	public virtual Error GetError() { }

	public virtual GroupPresenceJoinIntent GetGroupPresenceJoinIntent() { }

	public virtual GroupPresenceLeaveIntent GetGroupPresenceLeaveIntent() { }

	public virtual InvitePanelResultInfo GetInvitePanelResultInfo() { }

	public virtual LaunchBlockFlowResult GetLaunchBlockFlowResult() { }

	public virtual LaunchFriendRequestFlowResult GetLaunchFriendRequestFlowResult() { }

	public virtual LaunchInvitePanelFlowResult GetLaunchInvitePanelFlowResult() { }

	public virtual LaunchReportFlowResult GetLaunchReportFlowResult() { }

	public virtual LaunchUnblockFlowResult GetLaunchUnblockFlowResult() { }

	public virtual bool GetLeaderboardDidUpdate() { }

	public virtual LeaderboardEntryList GetLeaderboardEntryList() { }

	public virtual LeaderboardList GetLeaderboardList() { }

	public virtual LinkedAccountList GetLinkedAccountList() { }

	public virtual LivestreamingStartResult GetLivestreamingStartResult() { }

	public virtual LivestreamingStatus GetLivestreamingStatus() { }

	public virtual MicrophoneAvailabilityState GetMicrophoneAvailabilityState() { }

	public virtual NetSyncConnection GetNetSyncConnection() { }

	public virtual NetSyncSessionList GetNetSyncSessionList() { }

	public virtual NetSyncSessionsChangedNotification GetNetSyncSessionsChangedNotification() { }

	public virtual NetSyncSetSessionPropertyResult GetNetSyncSetSessionPropertyResult() { }

	public virtual NetSyncVoipAttenuationValueList GetNetSyncVoipAttenuationValueList() { }

	public virtual OrgScopedID GetOrgScopedID() { }

	public virtual Party GetParty() { }

	public virtual PartyID GetPartyID() { }

	public virtual PartyUpdateNotification GetPartyUpdateNotification() { }

	public virtual PlatformInitialize GetPlatformInitialize() { }

	public virtual ProductList GetProductList() { }

	public virtual Purchase GetPurchase() { }

	public virtual PurchaseList GetPurchaseList() { }

	public virtual PushNotificationResult GetPushNotificationResult() { }

	public virtual RejoinDialogResult GetRejoinDialogResult() { }

	public virtual SdkAccountList GetSdkAccountList() { }

	public virtual SendInvitesResult GetSendInvitesResult() { }

	public virtual ShareMediaResult GetShareMediaResult() { }

	public virtual string GetString() { }

	public virtual SystemVoipState GetSystemVoipState() { }

	public virtual User GetUser() { }

	public virtual UserAccountAgeCategory GetUserAccountAgeCategory() { }

	public virtual UserCapabilityList GetUserCapabilityList() { }

	public virtual UserList GetUserList() { }

	public virtual UserProof GetUserProof() { }

	[Obsolete("PopMessage is now called automatically upon initialization", False)]
	public static Message PopMessage() { }

}

