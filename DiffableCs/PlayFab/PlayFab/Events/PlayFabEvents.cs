namespace PlayFab.Events;

public class PlayFabEvents
{
	private sealed class <>c__DisplayClass31_0
	{
		public CallRequestContainer reqContainer; //Field offset: 0x10

		public <>c__DisplayClass31_0() { }

		internal void <ProcessJsonResponse>b__0() { }

		internal void <ProcessJsonResponse>b__1() { }

	}

	public delegate PlayFabErrorEvent
	{

		public PlayFabErrorEvent(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(PlayFabRequestCommon request, PlayFabError error, AsyncCallback callback, object object) { }

		public virtual void EndInvoke(IAsyncResult result) { }

		public virtual void Invoke(PlayFabRequestCommon request, PlayFabError error) { }

	}

	public delegate PlayFabResultEvent`1
	{

		public PlayFabResultEvent`1(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(T result, AsyncCallback callback, object object) { }

		public virtual void EndInvoke(IAsyncResult result) { }

		public virtual void Invoke(T result) { }

	}

	private static PlayFabEvents _instance; //Field offset: 0x0
	private PlayFabRequestEvent<ConfigurePSNEventStreamsRequest> OnAddonConfigurePSNEventStreamsRequestEvent; //Field offset: 0x10
	private PlayFabResultEvent<ConfigurePSNEventStreamsResponse> OnAddonConfigurePSNEventStreamsResultEvent; //Field offset: 0x18
	private PlayFabRequestEvent<CreateOrUpdateAppleRequest> OnAddonCreateOrUpdateAppleRequestEvent; //Field offset: 0x20
	private PlayFabResultEvent<CreateOrUpdateAppleResponse> OnAddonCreateOrUpdateAppleResultEvent; //Field offset: 0x28
	private PlayFabRequestEvent<CreateOrUpdateFacebookRequest> OnAddonCreateOrUpdateFacebookRequestEvent; //Field offset: 0x30
	private PlayFabResultEvent<CreateOrUpdateFacebookResponse> OnAddonCreateOrUpdateFacebookResultEvent; //Field offset: 0x38
	private PlayFabRequestEvent<CreateOrUpdateFacebookInstantGamesRequest> OnAddonCreateOrUpdateFacebookInstantGamesRequestEvent; //Field offset: 0x40
	private PlayFabResultEvent<CreateOrUpdateFacebookInstantGamesResponse> OnAddonCreateOrUpdateFacebookInstantGamesResultEvent; //Field offset: 0x48
	private PlayFabRequestEvent<CreateOrUpdateGoogleRequest> OnAddonCreateOrUpdateGoogleRequestEvent; //Field offset: 0x50
	private PlayFabResultEvent<CreateOrUpdateGoogleResponse> OnAddonCreateOrUpdateGoogleResultEvent; //Field offset: 0x58
	private PlayFabRequestEvent<CreateOrUpdateKongregateRequest> OnAddonCreateOrUpdateKongregateRequestEvent; //Field offset: 0x60
	private PlayFabResultEvent<CreateOrUpdateKongregateResponse> OnAddonCreateOrUpdateKongregateResultEvent; //Field offset: 0x68
	private PlayFabRequestEvent<CreateOrUpdateNintendoRequest> OnAddonCreateOrUpdateNintendoRequestEvent; //Field offset: 0x70
	private PlayFabResultEvent<CreateOrUpdateNintendoResponse> OnAddonCreateOrUpdateNintendoResultEvent; //Field offset: 0x78
	private PlayFabRequestEvent<CreateOrUpdatePSNRequest> OnAddonCreateOrUpdatePSNRequestEvent; //Field offset: 0x80
	private PlayFabResultEvent<CreateOrUpdatePSNResponse> OnAddonCreateOrUpdatePSNResultEvent; //Field offset: 0x88
	private PlayFabRequestEvent<CreateOrUpdateSteamRequest> OnAddonCreateOrUpdateSteamRequestEvent; //Field offset: 0x90
	private PlayFabResultEvent<CreateOrUpdateSteamResponse> OnAddonCreateOrUpdateSteamResultEvent; //Field offset: 0x98
	private PlayFabRequestEvent<CreateOrUpdateToxModRequest> OnAddonCreateOrUpdateToxModRequestEvent; //Field offset: 0xA0
	private PlayFabResultEvent<CreateOrUpdateToxModResponse> OnAddonCreateOrUpdateToxModResultEvent; //Field offset: 0xA8
	private PlayFabRequestEvent<CreateOrUpdateTwitchRequest> OnAddonCreateOrUpdateTwitchRequestEvent; //Field offset: 0xB0
	private PlayFabResultEvent<CreateOrUpdateTwitchResponse> OnAddonCreateOrUpdateTwitchResultEvent; //Field offset: 0xB8
	private PlayFabRequestEvent<DeleteAppleRequest> OnAddonDeleteAppleRequestEvent; //Field offset: 0xC0
	private PlayFabResultEvent<DeleteAppleResponse> OnAddonDeleteAppleResultEvent; //Field offset: 0xC8
	private PlayFabRequestEvent<DeleteFacebookRequest> OnAddonDeleteFacebookRequestEvent; //Field offset: 0xD0
	private PlayFabResultEvent<DeleteFacebookResponse> OnAddonDeleteFacebookResultEvent; //Field offset: 0xD8
	private PlayFabRequestEvent<DeleteFacebookInstantGamesRequest> OnAddonDeleteFacebookInstantGamesRequestEvent; //Field offset: 0xE0
	private PlayFabResultEvent<DeleteFacebookInstantGamesResponse> OnAddonDeleteFacebookInstantGamesResultEvent; //Field offset: 0xE8
	private PlayFabRequestEvent<DeleteGoogleRequest> OnAddonDeleteGoogleRequestEvent; //Field offset: 0xF0
	private PlayFabResultEvent<DeleteGoogleResponse> OnAddonDeleteGoogleResultEvent; //Field offset: 0xF8
	private PlayFabRequestEvent<DeleteKongregateRequest> OnAddonDeleteKongregateRequestEvent; //Field offset: 0x100
	private PlayFabResultEvent<DeleteKongregateResponse> OnAddonDeleteKongregateResultEvent; //Field offset: 0x108
	private PlayFabRequestEvent<DeleteNintendoRequest> OnAddonDeleteNintendoRequestEvent; //Field offset: 0x110
	private PlayFabResultEvent<DeleteNintendoResponse> OnAddonDeleteNintendoResultEvent; //Field offset: 0x118
	private PlayFabRequestEvent<DeletePSNRequest> OnAddonDeletePSNRequestEvent; //Field offset: 0x120
	private PlayFabResultEvent<DeletePSNResponse> OnAddonDeletePSNResultEvent; //Field offset: 0x128
	private PlayFabRequestEvent<DeleteSteamRequest> OnAddonDeleteSteamRequestEvent; //Field offset: 0x130
	private PlayFabResultEvent<DeleteSteamResponse> OnAddonDeleteSteamResultEvent; //Field offset: 0x138
	private PlayFabRequestEvent<DeleteToxModRequest> OnAddonDeleteToxModRequestEvent; //Field offset: 0x140
	private PlayFabResultEvent<DeleteToxModResponse> OnAddonDeleteToxModResultEvent; //Field offset: 0x148
	private PlayFabRequestEvent<DeleteTwitchRequest> OnAddonDeleteTwitchRequestEvent; //Field offset: 0x150
	private PlayFabResultEvent<DeleteTwitchResponse> OnAddonDeleteTwitchResultEvent; //Field offset: 0x158
	private PlayFabRequestEvent<GetAppleRequest> OnAddonGetAppleRequestEvent; //Field offset: 0x160
	private PlayFabResultEvent<GetAppleResponse> OnAddonGetAppleResultEvent; //Field offset: 0x168
	private PlayFabRequestEvent<GetFacebookRequest> OnAddonGetFacebookRequestEvent; //Field offset: 0x170
	private PlayFabResultEvent<GetFacebookResponse> OnAddonGetFacebookResultEvent; //Field offset: 0x178
	private PlayFabRequestEvent<GetFacebookInstantGamesRequest> OnAddonGetFacebookInstantGamesRequestEvent; //Field offset: 0x180
	private PlayFabResultEvent<GetFacebookInstantGamesResponse> OnAddonGetFacebookInstantGamesResultEvent; //Field offset: 0x188
	private PlayFabRequestEvent<GetGoogleRequest> OnAddonGetGoogleRequestEvent; //Field offset: 0x190
	private PlayFabResultEvent<GetGoogleResponse> OnAddonGetGoogleResultEvent; //Field offset: 0x198
	private PlayFabRequestEvent<GetKongregateRequest> OnAddonGetKongregateRequestEvent; //Field offset: 0x1A0
	private PlayFabResultEvent<GetKongregateResponse> OnAddonGetKongregateResultEvent; //Field offset: 0x1A8
	private PlayFabRequestEvent<GetNintendoRequest> OnAddonGetNintendoRequestEvent; //Field offset: 0x1B0
	private PlayFabResultEvent<GetNintendoResponse> OnAddonGetNintendoResultEvent; //Field offset: 0x1B8
	private PlayFabRequestEvent<GetPSNRequest> OnAddonGetPSNRequestEvent; //Field offset: 0x1C0
	private PlayFabResultEvent<GetPSNResponse> OnAddonGetPSNResultEvent; //Field offset: 0x1C8
	private PlayFabRequestEvent<GetSteamRequest> OnAddonGetSteamRequestEvent; //Field offset: 0x1D0
	private PlayFabResultEvent<GetSteamResponse> OnAddonGetSteamResultEvent; //Field offset: 0x1D8
	private PlayFabRequestEvent<GetToxModRequest> OnAddonGetToxModRequestEvent; //Field offset: 0x1E0
	private PlayFabResultEvent<GetToxModResponse> OnAddonGetToxModResultEvent; //Field offset: 0x1E8
	private PlayFabRequestEvent<GetTwitchRequest> OnAddonGetTwitchRequestEvent; //Field offset: 0x1F0
	private PlayFabResultEvent<GetTwitchResponse> OnAddonGetTwitchResultEvent; //Field offset: 0x1F8
	private PlayFabRequestEvent<AuthenticateCustomIdRequest> OnAuthenticationAuthenticateGameServerWithCustomIdRequestEvent; //Field offset: 0x200
	private PlayFabResultEvent<AuthenticateCustomIdResult> OnAuthenticationAuthenticateGameServerWithCustomIdResultEvent; //Field offset: 0x208
	private PlayFabRequestEvent<DeleteRequest> OnAuthenticationDeleteRequestEvent; //Field offset: 0x210
	private PlayFabResultEvent<EmptyResponse> OnAuthenticationDeleteResultEvent; //Field offset: 0x218
	private PlayFabRequestEvent<GetEntityTokenRequest> OnAuthenticationGetEntityTokenRequestEvent; //Field offset: 0x220
	private PlayFabResultEvent<GetEntityTokenResponse> OnAuthenticationGetEntityTokenResultEvent; //Field offset: 0x228
	private PlayFabRequestEvent<ValidateEntityTokenRequest> OnAuthenticationValidateEntityTokenRequestEvent; //Field offset: 0x230
	private PlayFabResultEvent<ValidateEntityTokenResponse> OnAuthenticationValidateEntityTokenResultEvent; //Field offset: 0x238
	private PlayFabResultEvent<LoginResult> OnLoginResultEvent; //Field offset: 0x240
	private PlayFabRequestEvent<AcceptTradeRequest> OnAcceptTradeRequestEvent; //Field offset: 0x248
	private PlayFabResultEvent<AcceptTradeResponse> OnAcceptTradeResultEvent; //Field offset: 0x250
	private PlayFabRequestEvent<AddFriendRequest> OnAddFriendRequestEvent; //Field offset: 0x258
	private PlayFabResultEvent<AddFriendResult> OnAddFriendResultEvent; //Field offset: 0x260
	private PlayFabRequestEvent<AddGenericIDRequest> OnAddGenericIDRequestEvent; //Field offset: 0x268
	private PlayFabResultEvent<AddGenericIDResult> OnAddGenericIDResultEvent; //Field offset: 0x270
	private PlayFabRequestEvent<AddOrUpdateContactEmailRequest> OnAddOrUpdateContactEmailRequestEvent; //Field offset: 0x278
	private PlayFabResultEvent<AddOrUpdateContactEmailResult> OnAddOrUpdateContactEmailResultEvent; //Field offset: 0x280
	private PlayFabRequestEvent<AddSharedGroupMembersRequest> OnAddSharedGroupMembersRequestEvent; //Field offset: 0x288
	private PlayFabResultEvent<AddSharedGroupMembersResult> OnAddSharedGroupMembersResultEvent; //Field offset: 0x290
	private PlayFabRequestEvent<AddUsernamePasswordRequest> OnAddUsernamePasswordRequestEvent; //Field offset: 0x298
	private PlayFabResultEvent<AddUsernamePasswordResult> OnAddUsernamePasswordResultEvent; //Field offset: 0x2A0
	private PlayFabRequestEvent<AddUserVirtualCurrencyRequest> OnAddUserVirtualCurrencyRequestEvent; //Field offset: 0x2A8
	private PlayFabResultEvent<ModifyUserVirtualCurrencyResult> OnAddUserVirtualCurrencyResultEvent; //Field offset: 0x2B0
	private PlayFabRequestEvent<AndroidDevicePushNotificationRegistrationRequest> OnAndroidDevicePushNotificationRegistrationRequestEvent; //Field offset: 0x2B8
	private PlayFabResultEvent<AndroidDevicePushNotificationRegistrationResult> OnAndroidDevicePushNotificationRegistrationResultEvent; //Field offset: 0x2C0
	private PlayFabRequestEvent<AttributeInstallRequest> OnAttributeInstallRequestEvent; //Field offset: 0x2C8
	private PlayFabResultEvent<AttributeInstallResult> OnAttributeInstallResultEvent; //Field offset: 0x2D0
	private PlayFabRequestEvent<CancelTradeRequest> OnCancelTradeRequestEvent; //Field offset: 0x2D8
	private PlayFabResultEvent<CancelTradeResponse> OnCancelTradeResultEvent; //Field offset: 0x2E0
	private PlayFabRequestEvent<ConfirmPurchaseRequest> OnConfirmPurchaseRequestEvent; //Field offset: 0x2E8
	private PlayFabResultEvent<ConfirmPurchaseResult> OnConfirmPurchaseResultEvent; //Field offset: 0x2F0
	private PlayFabRequestEvent<ConsumeItemRequest> OnConsumeItemRequestEvent; //Field offset: 0x2F8
	private PlayFabResultEvent<ConsumeItemResult> OnConsumeItemResultEvent; //Field offset: 0x300
	private PlayFabRequestEvent<ConsumeMicrosoftStoreEntitlementsRequest> OnConsumeMicrosoftStoreEntitlementsRequestEvent; //Field offset: 0x308
	private PlayFabResultEvent<ConsumeMicrosoftStoreEntitlementsResponse> OnConsumeMicrosoftStoreEntitlementsResultEvent; //Field offset: 0x310
	private PlayFabRequestEvent<ConsumePS5EntitlementsRequest> OnConsumePS5EntitlementsRequestEvent; //Field offset: 0x318
	private PlayFabResultEvent<ConsumePS5EntitlementsResult> OnConsumePS5EntitlementsResultEvent; //Field offset: 0x320
	private PlayFabRequestEvent<ConsumePSNEntitlementsRequest> OnConsumePSNEntitlementsRequestEvent; //Field offset: 0x328
	private PlayFabResultEvent<ConsumePSNEntitlementsResult> OnConsumePSNEntitlementsResultEvent; //Field offset: 0x330
	private PlayFabRequestEvent<ConsumeXboxEntitlementsRequest> OnConsumeXboxEntitlementsRequestEvent; //Field offset: 0x338
	private PlayFabResultEvent<ConsumeXboxEntitlementsResult> OnConsumeXboxEntitlementsResultEvent; //Field offset: 0x340
	private PlayFabRequestEvent<CreateSharedGroupRequest> OnCreateSharedGroupRequestEvent; //Field offset: 0x348
	private PlayFabResultEvent<CreateSharedGroupResult> OnCreateSharedGroupResultEvent; //Field offset: 0x350
	private PlayFabRequestEvent<DeletePlayerCustomPropertiesRequest> OnDeletePlayerCustomPropertiesRequestEvent; //Field offset: 0x358
	private PlayFabResultEvent<DeletePlayerCustomPropertiesResult> OnDeletePlayerCustomPropertiesResultEvent; //Field offset: 0x360
	private PlayFabRequestEvent<ExecuteCloudScriptRequest> OnExecuteCloudScriptRequestEvent; //Field offset: 0x368
	private PlayFabResultEvent<ExecuteCloudScriptResult> OnExecuteCloudScriptResultEvent; //Field offset: 0x370
	private PlayFabRequestEvent<GetAccountInfoRequest> OnGetAccountInfoRequestEvent; //Field offset: 0x378
	private PlayFabResultEvent<GetAccountInfoResult> OnGetAccountInfoResultEvent; //Field offset: 0x380
	private PlayFabRequestEvent<GetAdPlacementsRequest> OnGetAdPlacementsRequestEvent; //Field offset: 0x388
	private PlayFabResultEvent<GetAdPlacementsResult> OnGetAdPlacementsResultEvent; //Field offset: 0x390
	private PlayFabRequestEvent<ListUsersCharactersRequest> OnGetAllUsersCharactersRequestEvent; //Field offset: 0x398
	private PlayFabResultEvent<ListUsersCharactersResult> OnGetAllUsersCharactersResultEvent; //Field offset: 0x3A0
	private PlayFabRequestEvent<GetCatalogItemsRequest> OnGetCatalogItemsRequestEvent; //Field offset: 0x3A8
	private PlayFabResultEvent<GetCatalogItemsResult> OnGetCatalogItemsResultEvent; //Field offset: 0x3B0
	private PlayFabRequestEvent<GetCharacterDataRequest> OnGetCharacterDataRequestEvent; //Field offset: 0x3B8
	private PlayFabResultEvent<GetCharacterDataResult> OnGetCharacterDataResultEvent; //Field offset: 0x3C0
	private PlayFabRequestEvent<GetCharacterInventoryRequest> OnGetCharacterInventoryRequestEvent; //Field offset: 0x3C8
	private PlayFabResultEvent<GetCharacterInventoryResult> OnGetCharacterInventoryResultEvent; //Field offset: 0x3D0
	private PlayFabRequestEvent<GetCharacterLeaderboardRequest> OnGetCharacterLeaderboardRequestEvent; //Field offset: 0x3D8
	private PlayFabResultEvent<GetCharacterLeaderboardResult> OnGetCharacterLeaderboardResultEvent; //Field offset: 0x3E0
	private PlayFabRequestEvent<GetCharacterDataRequest> OnGetCharacterReadOnlyDataRequestEvent; //Field offset: 0x3E8
	private PlayFabResultEvent<GetCharacterDataResult> OnGetCharacterReadOnlyDataResultEvent; //Field offset: 0x3F0
	private PlayFabRequestEvent<GetCharacterStatisticsRequest> OnGetCharacterStatisticsRequestEvent; //Field offset: 0x3F8
	private PlayFabResultEvent<GetCharacterStatisticsResult> OnGetCharacterStatisticsResultEvent; //Field offset: 0x400
	private PlayFabRequestEvent<GetContentDownloadUrlRequest> OnGetContentDownloadUrlRequestEvent; //Field offset: 0x408
	private PlayFabResultEvent<GetContentDownloadUrlResult> OnGetContentDownloadUrlResultEvent; //Field offset: 0x410
	private PlayFabRequestEvent<GetFriendLeaderboardRequest> OnGetFriendLeaderboardRequestEvent; //Field offset: 0x418
	private PlayFabResultEvent<GetLeaderboardResult> OnGetFriendLeaderboardResultEvent; //Field offset: 0x420
	private PlayFabRequestEvent<GetFriendLeaderboardAroundPlayerRequest> OnGetFriendLeaderboardAroundPlayerRequestEvent; //Field offset: 0x428
	private PlayFabResultEvent<GetFriendLeaderboardAroundPlayerResult> OnGetFriendLeaderboardAroundPlayerResultEvent; //Field offset: 0x430
	private PlayFabRequestEvent<GetFriendsListRequest> OnGetFriendsListRequestEvent; //Field offset: 0x438
	private PlayFabResultEvent<GetFriendsListResult> OnGetFriendsListResultEvent; //Field offset: 0x440
	private PlayFabRequestEvent<GetLeaderboardRequest> OnGetLeaderboardRequestEvent; //Field offset: 0x448
	private PlayFabResultEvent<GetLeaderboardResult> OnGetLeaderboardResultEvent; //Field offset: 0x450
	private PlayFabRequestEvent<GetLeaderboardAroundCharacterRequest> OnGetLeaderboardAroundCharacterRequestEvent; //Field offset: 0x458
	private PlayFabResultEvent<GetLeaderboardAroundCharacterResult> OnGetLeaderboardAroundCharacterResultEvent; //Field offset: 0x460
	private PlayFabRequestEvent<GetLeaderboardAroundPlayerRequest> OnGetLeaderboardAroundPlayerRequestEvent; //Field offset: 0x468
	private PlayFabResultEvent<GetLeaderboardAroundPlayerResult> OnGetLeaderboardAroundPlayerResultEvent; //Field offset: 0x470
	private PlayFabRequestEvent<GetLeaderboardForUsersCharactersRequest> OnGetLeaderboardForUserCharactersRequestEvent; //Field offset: 0x478
	private PlayFabResultEvent<GetLeaderboardForUsersCharactersResult> OnGetLeaderboardForUserCharactersResultEvent; //Field offset: 0x480
	private PlayFabRequestEvent<GetPaymentTokenRequest> OnGetPaymentTokenRequestEvent; //Field offset: 0x488
	private PlayFabResultEvent<GetPaymentTokenResult> OnGetPaymentTokenResultEvent; //Field offset: 0x490
	private PlayFabRequestEvent<GetPhotonAuthenticationTokenRequest> OnGetPhotonAuthenticationTokenRequestEvent; //Field offset: 0x498
	private PlayFabResultEvent<GetPhotonAuthenticationTokenResult> OnGetPhotonAuthenticationTokenResultEvent; //Field offset: 0x4A0
	private PlayFabRequestEvent<GetPlayerCombinedInfoRequest> OnGetPlayerCombinedInfoRequestEvent; //Field offset: 0x4A8
	private PlayFabResultEvent<GetPlayerCombinedInfoResult> OnGetPlayerCombinedInfoResultEvent; //Field offset: 0x4B0
	private PlayFabRequestEvent<GetPlayerCustomPropertyRequest> OnGetPlayerCustomPropertyRequestEvent; //Field offset: 0x4B8
	private PlayFabResultEvent<GetPlayerCustomPropertyResult> OnGetPlayerCustomPropertyResultEvent; //Field offset: 0x4C0
	private PlayFabRequestEvent<GetPlayerProfileRequest> OnGetPlayerProfileRequestEvent; //Field offset: 0x4C8
	private PlayFabResultEvent<GetPlayerProfileResult> OnGetPlayerProfileResultEvent; //Field offset: 0x4D0
	private PlayFabRequestEvent<GetPlayerSegmentsRequest> OnGetPlayerSegmentsRequestEvent; //Field offset: 0x4D8
	private PlayFabResultEvent<GetPlayerSegmentsResult> OnGetPlayerSegmentsResultEvent; //Field offset: 0x4E0
	private PlayFabRequestEvent<GetPlayerStatisticsRequest> OnGetPlayerStatisticsRequestEvent; //Field offset: 0x4E8
	private PlayFabResultEvent<GetPlayerStatisticsResult> OnGetPlayerStatisticsResultEvent; //Field offset: 0x4F0
	private PlayFabRequestEvent<GetPlayerStatisticVersionsRequest> OnGetPlayerStatisticVersionsRequestEvent; //Field offset: 0x4F8
	private PlayFabResultEvent<GetPlayerStatisticVersionsResult> OnGetPlayerStatisticVersionsResultEvent; //Field offset: 0x500
	private PlayFabRequestEvent<GetPlayerTagsRequest> OnGetPlayerTagsRequestEvent; //Field offset: 0x508
	private PlayFabResultEvent<GetPlayerTagsResult> OnGetPlayerTagsResultEvent; //Field offset: 0x510
	private PlayFabRequestEvent<GetPlayerTradesRequest> OnGetPlayerTradesRequestEvent; //Field offset: 0x518
	private PlayFabResultEvent<GetPlayerTradesResponse> OnGetPlayerTradesResultEvent; //Field offset: 0x520
	private PlayFabRequestEvent<GetPlayFabIDsFromBattleNetAccountIdsRequest> OnGetPlayFabIDsFromBattleNetAccountIdsRequestEvent; //Field offset: 0x528
	private PlayFabResultEvent<GetPlayFabIDsFromBattleNetAccountIdsResult> OnGetPlayFabIDsFromBattleNetAccountIdsResultEvent; //Field offset: 0x530
	private PlayFabRequestEvent<GetPlayFabIDsFromFacebookIDsRequest> OnGetPlayFabIDsFromFacebookIDsRequestEvent; //Field offset: 0x538
	private PlayFabResultEvent<GetPlayFabIDsFromFacebookIDsResult> OnGetPlayFabIDsFromFacebookIDsResultEvent; //Field offset: 0x540
	private PlayFabRequestEvent<GetPlayFabIDsFromFacebookInstantGamesIdsRequest> OnGetPlayFabIDsFromFacebookInstantGamesIdsRequestEvent; //Field offset: 0x548
	private PlayFabResultEvent<GetPlayFabIDsFromFacebookInstantGamesIdsResult> OnGetPlayFabIDsFromFacebookInstantGamesIdsResultEvent; //Field offset: 0x550
	private PlayFabRequestEvent<GetPlayFabIDsFromGameCenterIDsRequest> OnGetPlayFabIDsFromGameCenterIDsRequestEvent; //Field offset: 0x558
	private PlayFabResultEvent<GetPlayFabIDsFromGameCenterIDsResult> OnGetPlayFabIDsFromGameCenterIDsResultEvent; //Field offset: 0x560
	private PlayFabRequestEvent<GetPlayFabIDsFromGenericIDsRequest> OnGetPlayFabIDsFromGenericIDsRequestEvent; //Field offset: 0x568
	private PlayFabResultEvent<GetPlayFabIDsFromGenericIDsResult> OnGetPlayFabIDsFromGenericIDsResultEvent; //Field offset: 0x570
	private PlayFabRequestEvent<GetPlayFabIDsFromGoogleIDsRequest> OnGetPlayFabIDsFromGoogleIDsRequestEvent; //Field offset: 0x578
	private PlayFabResultEvent<GetPlayFabIDsFromGoogleIDsResult> OnGetPlayFabIDsFromGoogleIDsResultEvent; //Field offset: 0x580
	private PlayFabRequestEvent<GetPlayFabIDsFromGooglePlayGamesPlayerIDsRequest> OnGetPlayFabIDsFromGooglePlayGamesPlayerIDsRequestEvent; //Field offset: 0x588
	private PlayFabResultEvent<GetPlayFabIDsFromGooglePlayGamesPlayerIDsResult> OnGetPlayFabIDsFromGooglePlayGamesPlayerIDsResultEvent; //Field offset: 0x590
	private PlayFabRequestEvent<GetPlayFabIDsFromKongregateIDsRequest> OnGetPlayFabIDsFromKongregateIDsRequestEvent; //Field offset: 0x598
	private PlayFabResultEvent<GetPlayFabIDsFromKongregateIDsResult> OnGetPlayFabIDsFromKongregateIDsResultEvent; //Field offset: 0x5A0
	private PlayFabRequestEvent<GetPlayFabIDsFromNintendoServiceAccountIdsRequest> OnGetPlayFabIDsFromNintendoServiceAccountIdsRequestEvent; //Field offset: 0x5A8
	private PlayFabResultEvent<GetPlayFabIDsFromNintendoServiceAccountIdsResult> OnGetPlayFabIDsFromNintendoServiceAccountIdsResultEvent; //Field offset: 0x5B0
	private PlayFabRequestEvent<GetPlayFabIDsFromNintendoSwitchDeviceIdsRequest> OnGetPlayFabIDsFromNintendoSwitchDeviceIdsRequestEvent; //Field offset: 0x5B8
	private PlayFabResultEvent<GetPlayFabIDsFromNintendoSwitchDeviceIdsResult> OnGetPlayFabIDsFromNintendoSwitchDeviceIdsResultEvent; //Field offset: 0x5C0
	private PlayFabRequestEvent<GetPlayFabIDsFromOpenIdsRequest> OnGetPlayFabIDsFromOpenIdSubjectIdentifiersRequestEvent; //Field offset: 0x5C8
	private PlayFabResultEvent<GetPlayFabIDsFromOpenIdsResult> OnGetPlayFabIDsFromOpenIdSubjectIdentifiersResultEvent; //Field offset: 0x5D0
	private PlayFabRequestEvent<GetPlayFabIDsFromPSNAccountIDsRequest> OnGetPlayFabIDsFromPSNAccountIDsRequestEvent; //Field offset: 0x5D8
	private PlayFabResultEvent<GetPlayFabIDsFromPSNAccountIDsResult> OnGetPlayFabIDsFromPSNAccountIDsResultEvent; //Field offset: 0x5E0
	private PlayFabRequestEvent<GetPlayFabIDsFromPSNOnlineIDsRequest> OnGetPlayFabIDsFromPSNOnlineIDsRequestEvent; //Field offset: 0x5E8
	private PlayFabResultEvent<GetPlayFabIDsFromPSNOnlineIDsResult> OnGetPlayFabIDsFromPSNOnlineIDsResultEvent; //Field offset: 0x5F0
	private PlayFabRequestEvent<GetPlayFabIDsFromSteamIDsRequest> OnGetPlayFabIDsFromSteamIDsRequestEvent; //Field offset: 0x5F8
	private PlayFabResultEvent<GetPlayFabIDsFromSteamIDsResult> OnGetPlayFabIDsFromSteamIDsResultEvent; //Field offset: 0x600
	private PlayFabRequestEvent<GetPlayFabIDsFromSteamNamesRequest> OnGetPlayFabIDsFromSteamNamesRequestEvent; //Field offset: 0x608
	private PlayFabResultEvent<GetPlayFabIDsFromSteamNamesResult> OnGetPlayFabIDsFromSteamNamesResultEvent; //Field offset: 0x610
	private PlayFabRequestEvent<GetPlayFabIDsFromTwitchIDsRequest> OnGetPlayFabIDsFromTwitchIDsRequestEvent; //Field offset: 0x618
	private PlayFabResultEvent<GetPlayFabIDsFromTwitchIDsResult> OnGetPlayFabIDsFromTwitchIDsResultEvent; //Field offset: 0x620
	private PlayFabRequestEvent<GetPlayFabIDsFromXboxLiveIDsRequest> OnGetPlayFabIDsFromXboxLiveIDsRequestEvent; //Field offset: 0x628
	private PlayFabResultEvent<GetPlayFabIDsFromXboxLiveIDsResult> OnGetPlayFabIDsFromXboxLiveIDsResultEvent; //Field offset: 0x630
	private PlayFabRequestEvent<GetPublisherDataRequest> OnGetPublisherDataRequestEvent; //Field offset: 0x638
	private PlayFabResultEvent<GetPublisherDataResult> OnGetPublisherDataResultEvent; //Field offset: 0x640
	private PlayFabRequestEvent<GetPurchaseRequest> OnGetPurchaseRequestEvent; //Field offset: 0x648
	private PlayFabResultEvent<GetPurchaseResult> OnGetPurchaseResultEvent; //Field offset: 0x650
	private PlayFabRequestEvent<GetSharedGroupDataRequest> OnGetSharedGroupDataRequestEvent; //Field offset: 0x658
	private PlayFabResultEvent<GetSharedGroupDataResult> OnGetSharedGroupDataResultEvent; //Field offset: 0x660
	private PlayFabRequestEvent<GetStoreItemsRequest> OnGetStoreItemsRequestEvent; //Field offset: 0x668
	private PlayFabResultEvent<GetStoreItemsResult> OnGetStoreItemsResultEvent; //Field offset: 0x670
	private PlayFabRequestEvent<GetTimeRequest> OnGetTimeRequestEvent; //Field offset: 0x678
	private PlayFabResultEvent<GetTimeResult> OnGetTimeResultEvent; //Field offset: 0x680
	private PlayFabRequestEvent<GetTitleDataRequest> OnGetTitleDataRequestEvent; //Field offset: 0x688
	private PlayFabResultEvent<GetTitleDataResult> OnGetTitleDataResultEvent; //Field offset: 0x690
	private PlayFabRequestEvent<GetTitleNewsRequest> OnGetTitleNewsRequestEvent; //Field offset: 0x698
	private PlayFabResultEvent<GetTitleNewsResult> OnGetTitleNewsResultEvent; //Field offset: 0x6A0
	private PlayFabRequestEvent<GetTitlePublicKeyRequest> OnGetTitlePublicKeyRequestEvent; //Field offset: 0x6A8
	private PlayFabResultEvent<GetTitlePublicKeyResult> OnGetTitlePublicKeyResultEvent; //Field offset: 0x6B0
	private PlayFabRequestEvent<GetTradeStatusRequest> OnGetTradeStatusRequestEvent; //Field offset: 0x6B8
	private PlayFabResultEvent<GetTradeStatusResponse> OnGetTradeStatusResultEvent; //Field offset: 0x6C0
	private PlayFabRequestEvent<GetUserDataRequest> OnGetUserDataRequestEvent; //Field offset: 0x6C8
	private PlayFabResultEvent<GetUserDataResult> OnGetUserDataResultEvent; //Field offset: 0x6D0
	private PlayFabRequestEvent<GetUserInventoryRequest> OnGetUserInventoryRequestEvent; //Field offset: 0x6D8
	private PlayFabResultEvent<GetUserInventoryResult> OnGetUserInventoryResultEvent; //Field offset: 0x6E0
	private PlayFabRequestEvent<GetUserDataRequest> OnGetUserPublisherDataRequestEvent; //Field offset: 0x6E8
	private PlayFabResultEvent<GetUserDataResult> OnGetUserPublisherDataResultEvent; //Field offset: 0x6F0
	private PlayFabRequestEvent<GetUserDataRequest> OnGetUserPublisherReadOnlyDataRequestEvent; //Field offset: 0x6F8
	private PlayFabResultEvent<GetUserDataResult> OnGetUserPublisherReadOnlyDataResultEvent; //Field offset: 0x700
	private PlayFabRequestEvent<GetUserDataRequest> OnGetUserReadOnlyDataRequestEvent; //Field offset: 0x708
	private PlayFabResultEvent<GetUserDataResult> OnGetUserReadOnlyDataResultEvent; //Field offset: 0x710
	private PlayFabRequestEvent<GrantCharacterToUserRequest> OnGrantCharacterToUserRequestEvent; //Field offset: 0x718
	private PlayFabResultEvent<GrantCharacterToUserResult> OnGrantCharacterToUserResultEvent; //Field offset: 0x720
	private PlayFabRequestEvent<LinkAndroidDeviceIDRequest> OnLinkAndroidDeviceIDRequestEvent; //Field offset: 0x728
	private PlayFabResultEvent<LinkAndroidDeviceIDResult> OnLinkAndroidDeviceIDResultEvent; //Field offset: 0x730
	private PlayFabRequestEvent<LinkAppleRequest> OnLinkAppleRequestEvent; //Field offset: 0x738
	private PlayFabResultEvent<EmptyResult> OnLinkAppleResultEvent; //Field offset: 0x740
	private PlayFabRequestEvent<LinkBattleNetAccountRequest> OnLinkBattleNetAccountRequestEvent; //Field offset: 0x748
	private PlayFabResultEvent<EmptyResponse> OnLinkBattleNetAccountResultEvent; //Field offset: 0x750
	private PlayFabRequestEvent<LinkCustomIDRequest> OnLinkCustomIDRequestEvent; //Field offset: 0x758
	private PlayFabResultEvent<LinkCustomIDResult> OnLinkCustomIDResultEvent; //Field offset: 0x760
	private PlayFabRequestEvent<LinkFacebookAccountRequest> OnLinkFacebookAccountRequestEvent; //Field offset: 0x768
	private PlayFabResultEvent<LinkFacebookAccountResult> OnLinkFacebookAccountResultEvent; //Field offset: 0x770
	private PlayFabRequestEvent<LinkFacebookInstantGamesIdRequest> OnLinkFacebookInstantGamesIdRequestEvent; //Field offset: 0x778
	private PlayFabResultEvent<LinkFacebookInstantGamesIdResult> OnLinkFacebookInstantGamesIdResultEvent; //Field offset: 0x780
	private PlayFabRequestEvent<LinkGameCenterAccountRequest> OnLinkGameCenterAccountRequestEvent; //Field offset: 0x788
	private PlayFabResultEvent<LinkGameCenterAccountResult> OnLinkGameCenterAccountResultEvent; //Field offset: 0x790
	private PlayFabRequestEvent<LinkGoogleAccountRequest> OnLinkGoogleAccountRequestEvent; //Field offset: 0x798
	private PlayFabResultEvent<LinkGoogleAccountResult> OnLinkGoogleAccountResultEvent; //Field offset: 0x7A0
	private PlayFabRequestEvent<LinkGooglePlayGamesServicesAccountRequest> OnLinkGooglePlayGamesServicesAccountRequestEvent; //Field offset: 0x7A8
	private PlayFabResultEvent<LinkGooglePlayGamesServicesAccountResult> OnLinkGooglePlayGamesServicesAccountResultEvent; //Field offset: 0x7B0
	private PlayFabRequestEvent<LinkIOSDeviceIDRequest> OnLinkIOSDeviceIDRequestEvent; //Field offset: 0x7B8
	private PlayFabResultEvent<LinkIOSDeviceIDResult> OnLinkIOSDeviceIDResultEvent; //Field offset: 0x7C0
	private PlayFabRequestEvent<LinkKongregateAccountRequest> OnLinkKongregateRequestEvent; //Field offset: 0x7C8
	private PlayFabResultEvent<LinkKongregateAccountResult> OnLinkKongregateResultEvent; //Field offset: 0x7D0
	private PlayFabRequestEvent<LinkNintendoServiceAccountRequest> OnLinkNintendoServiceAccountRequestEvent; //Field offset: 0x7D8
	private PlayFabResultEvent<EmptyResult> OnLinkNintendoServiceAccountResultEvent; //Field offset: 0x7E0
	private PlayFabRequestEvent<LinkNintendoSwitchDeviceIdRequest> OnLinkNintendoSwitchDeviceIdRequestEvent; //Field offset: 0x7E8
	private PlayFabResultEvent<LinkNintendoSwitchDeviceIdResult> OnLinkNintendoSwitchDeviceIdResultEvent; //Field offset: 0x7F0
	private PlayFabRequestEvent<LinkOpenIdConnectRequest> OnLinkOpenIdConnectRequestEvent; //Field offset: 0x7F8
	private PlayFabResultEvent<EmptyResult> OnLinkOpenIdConnectResultEvent; //Field offset: 0x800
	private PlayFabRequestEvent<LinkPSNAccountRequest> OnLinkPSNAccountRequestEvent; //Field offset: 0x808
	private PlayFabResultEvent<LinkPSNAccountResult> OnLinkPSNAccountResultEvent; //Field offset: 0x810
	private PlayFabRequestEvent<LinkSteamAccountRequest> OnLinkSteamAccountRequestEvent; //Field offset: 0x818
	private PlayFabResultEvent<LinkSteamAccountResult> OnLinkSteamAccountResultEvent; //Field offset: 0x820
	private PlayFabRequestEvent<LinkTwitchAccountRequest> OnLinkTwitchRequestEvent; //Field offset: 0x828
	private PlayFabResultEvent<LinkTwitchAccountResult> OnLinkTwitchResultEvent; //Field offset: 0x830
	private PlayFabRequestEvent<LinkXboxAccountRequest> OnLinkXboxAccountRequestEvent; //Field offset: 0x838
	private PlayFabResultEvent<LinkXboxAccountResult> OnLinkXboxAccountResultEvent; //Field offset: 0x840
	private PlayFabRequestEvent<ListPlayerCustomPropertiesRequest> OnListPlayerCustomPropertiesRequestEvent; //Field offset: 0x848
	private PlayFabResultEvent<ListPlayerCustomPropertiesResult> OnListPlayerCustomPropertiesResultEvent; //Field offset: 0x850
	private PlayFabRequestEvent<LoginWithAndroidDeviceIDRequest> OnLoginWithAndroidDeviceIDRequestEvent; //Field offset: 0x858
	private PlayFabRequestEvent<LoginWithAppleRequest> OnLoginWithAppleRequestEvent; //Field offset: 0x860
	private PlayFabRequestEvent<LoginWithBattleNetRequest> OnLoginWithBattleNetRequestEvent; //Field offset: 0x868
	private PlayFabRequestEvent<LoginWithCustomIDRequest> OnLoginWithCustomIDRequestEvent; //Field offset: 0x870
	private PlayFabRequestEvent<LoginWithEmailAddressRequest> OnLoginWithEmailAddressRequestEvent; //Field offset: 0x878
	private PlayFabRequestEvent<LoginWithFacebookRequest> OnLoginWithFacebookRequestEvent; //Field offset: 0x880
	private PlayFabRequestEvent<LoginWithFacebookInstantGamesIdRequest> OnLoginWithFacebookInstantGamesIdRequestEvent; //Field offset: 0x888
	private PlayFabRequestEvent<LoginWithGameCenterRequest> OnLoginWithGameCenterRequestEvent; //Field offset: 0x890
	private PlayFabRequestEvent<LoginWithGoogleAccountRequest> OnLoginWithGoogleAccountRequestEvent; //Field offset: 0x898
	private PlayFabRequestEvent<LoginWithGooglePlayGamesServicesRequest> OnLoginWithGooglePlayGamesServicesRequestEvent; //Field offset: 0x8A0
	private PlayFabRequestEvent<LoginWithIOSDeviceIDRequest> OnLoginWithIOSDeviceIDRequestEvent; //Field offset: 0x8A8
	private PlayFabRequestEvent<LoginWithKongregateRequest> OnLoginWithKongregateRequestEvent; //Field offset: 0x8B0
	private PlayFabRequestEvent<LoginWithNintendoServiceAccountRequest> OnLoginWithNintendoServiceAccountRequestEvent; //Field offset: 0x8B8
	private PlayFabRequestEvent<LoginWithNintendoSwitchDeviceIdRequest> OnLoginWithNintendoSwitchDeviceIdRequestEvent; //Field offset: 0x8C0
	private PlayFabRequestEvent<LoginWithOpenIdConnectRequest> OnLoginWithOpenIdConnectRequestEvent; //Field offset: 0x8C8
	private PlayFabRequestEvent<LoginWithPlayFabRequest> OnLoginWithPlayFabRequestEvent; //Field offset: 0x8D0
	private PlayFabRequestEvent<LoginWithPSNRequest> OnLoginWithPSNRequestEvent; //Field offset: 0x8D8
	private PlayFabRequestEvent<LoginWithSteamRequest> OnLoginWithSteamRequestEvent; //Field offset: 0x8E0
	private PlayFabRequestEvent<LoginWithTwitchRequest> OnLoginWithTwitchRequestEvent; //Field offset: 0x8E8
	private PlayFabRequestEvent<LoginWithXboxRequest> OnLoginWithXboxRequestEvent; //Field offset: 0x8F0
	private PlayFabRequestEvent<OpenTradeRequest> OnOpenTradeRequestEvent; //Field offset: 0x8F8
	private PlayFabResultEvent<OpenTradeResponse> OnOpenTradeResultEvent; //Field offset: 0x900
	private PlayFabRequestEvent<PayForPurchaseRequest> OnPayForPurchaseRequestEvent; //Field offset: 0x908
	private PlayFabResultEvent<PayForPurchaseResult> OnPayForPurchaseResultEvent; //Field offset: 0x910
	private PlayFabRequestEvent<PurchaseItemRequest> OnPurchaseItemRequestEvent; //Field offset: 0x918
	private PlayFabResultEvent<PurchaseItemResult> OnPurchaseItemResultEvent; //Field offset: 0x920
	private PlayFabRequestEvent<RedeemCouponRequest> OnRedeemCouponRequestEvent; //Field offset: 0x928
	private PlayFabResultEvent<RedeemCouponResult> OnRedeemCouponResultEvent; //Field offset: 0x930
	private PlayFabRequestEvent<RefreshPSNAuthTokenRequest> OnRefreshPSNAuthTokenRequestEvent; //Field offset: 0x938
	private PlayFabResultEvent<EmptyResponse> OnRefreshPSNAuthTokenResultEvent; //Field offset: 0x940
	private PlayFabRequestEvent<RegisterForIOSPushNotificationRequest> OnRegisterForIOSPushNotificationRequestEvent; //Field offset: 0x948
	private PlayFabResultEvent<RegisterForIOSPushNotificationResult> OnRegisterForIOSPushNotificationResultEvent; //Field offset: 0x950
	private PlayFabRequestEvent<RegisterPlayFabUserRequest> OnRegisterPlayFabUserRequestEvent; //Field offset: 0x958
	private PlayFabResultEvent<RegisterPlayFabUserResult> OnRegisterPlayFabUserResultEvent; //Field offset: 0x960
	private PlayFabRequestEvent<RemoveContactEmailRequest> OnRemoveContactEmailRequestEvent; //Field offset: 0x968
	private PlayFabResultEvent<RemoveContactEmailResult> OnRemoveContactEmailResultEvent; //Field offset: 0x970
	private PlayFabRequestEvent<RemoveFriendRequest> OnRemoveFriendRequestEvent; //Field offset: 0x978
	private PlayFabResultEvent<RemoveFriendResult> OnRemoveFriendResultEvent; //Field offset: 0x980
	private PlayFabRequestEvent<RemoveGenericIDRequest> OnRemoveGenericIDRequestEvent; //Field offset: 0x988
	private PlayFabResultEvent<RemoveGenericIDResult> OnRemoveGenericIDResultEvent; //Field offset: 0x990
	private PlayFabRequestEvent<RemoveSharedGroupMembersRequest> OnRemoveSharedGroupMembersRequestEvent; //Field offset: 0x998
	private PlayFabResultEvent<RemoveSharedGroupMembersResult> OnRemoveSharedGroupMembersResultEvent; //Field offset: 0x9A0
	private PlayFabRequestEvent<ReportAdActivityRequest> OnReportAdActivityRequestEvent; //Field offset: 0x9A8
	private PlayFabResultEvent<ReportAdActivityResult> OnReportAdActivityResultEvent; //Field offset: 0x9B0
	private PlayFabRequestEvent<DeviceInfoRequest> OnReportDeviceInfoRequestEvent; //Field offset: 0x9B8
	private PlayFabResultEvent<EmptyResponse> OnReportDeviceInfoResultEvent; //Field offset: 0x9C0
	private PlayFabRequestEvent<ReportPlayerClientRequest> OnReportPlayerRequestEvent; //Field offset: 0x9C8
	private PlayFabResultEvent<ReportPlayerClientResult> OnReportPlayerResultEvent; //Field offset: 0x9D0
	private PlayFabRequestEvent<RestoreIOSPurchasesRequest> OnRestoreIOSPurchasesRequestEvent; //Field offset: 0x9D8
	private PlayFabResultEvent<RestoreIOSPurchasesResult> OnRestoreIOSPurchasesResultEvent; //Field offset: 0x9E0
	private PlayFabRequestEvent<RewardAdActivityRequest> OnRewardAdActivityRequestEvent; //Field offset: 0x9E8
	private PlayFabResultEvent<RewardAdActivityResult> OnRewardAdActivityResultEvent; //Field offset: 0x9F0
	private PlayFabRequestEvent<SendAccountRecoveryEmailRequest> OnSendAccountRecoveryEmailRequestEvent; //Field offset: 0x9F8
	private PlayFabResultEvent<SendAccountRecoveryEmailResult> OnSendAccountRecoveryEmailResultEvent; //Field offset: 0xA00
	private PlayFabRequestEvent<SetFriendTagsRequest> OnSetFriendTagsRequestEvent; //Field offset: 0xA08
	private PlayFabResultEvent<SetFriendTagsResult> OnSetFriendTagsResultEvent; //Field offset: 0xA10
	private PlayFabRequestEvent<SetPlayerSecretRequest> OnSetPlayerSecretRequestEvent; //Field offset: 0xA18
	private PlayFabResultEvent<SetPlayerSecretResult> OnSetPlayerSecretResultEvent; //Field offset: 0xA20
	private PlayFabRequestEvent<StartPurchaseRequest> OnStartPurchaseRequestEvent; //Field offset: 0xA28
	private PlayFabResultEvent<StartPurchaseResult> OnStartPurchaseResultEvent; //Field offset: 0xA30
	private PlayFabRequestEvent<SubtractUserVirtualCurrencyRequest> OnSubtractUserVirtualCurrencyRequestEvent; //Field offset: 0xA38
	private PlayFabResultEvent<ModifyUserVirtualCurrencyResult> OnSubtractUserVirtualCurrencyResultEvent; //Field offset: 0xA40
	private PlayFabRequestEvent<UnlinkAndroidDeviceIDRequest> OnUnlinkAndroidDeviceIDRequestEvent; //Field offset: 0xA48
	private PlayFabResultEvent<UnlinkAndroidDeviceIDResult> OnUnlinkAndroidDeviceIDResultEvent; //Field offset: 0xA50
	private PlayFabRequestEvent<UnlinkAppleRequest> OnUnlinkAppleRequestEvent; //Field offset: 0xA58
	private PlayFabResultEvent<EmptyResponse> OnUnlinkAppleResultEvent; //Field offset: 0xA60
	private PlayFabRequestEvent<UnlinkBattleNetAccountRequest> OnUnlinkBattleNetAccountRequestEvent; //Field offset: 0xA68
	private PlayFabResultEvent<EmptyResponse> OnUnlinkBattleNetAccountResultEvent; //Field offset: 0xA70
	private PlayFabRequestEvent<UnlinkCustomIDRequest> OnUnlinkCustomIDRequestEvent; //Field offset: 0xA78
	private PlayFabResultEvent<UnlinkCustomIDResult> OnUnlinkCustomIDResultEvent; //Field offset: 0xA80
	private PlayFabRequestEvent<UnlinkFacebookAccountRequest> OnUnlinkFacebookAccountRequestEvent; //Field offset: 0xA88
	private PlayFabResultEvent<UnlinkFacebookAccountResult> OnUnlinkFacebookAccountResultEvent; //Field offset: 0xA90
	private PlayFabRequestEvent<UnlinkFacebookInstantGamesIdRequest> OnUnlinkFacebookInstantGamesIdRequestEvent; //Field offset: 0xA98
	private PlayFabResultEvent<UnlinkFacebookInstantGamesIdResult> OnUnlinkFacebookInstantGamesIdResultEvent; //Field offset: 0xAA0
	private PlayFabRequestEvent<UnlinkGameCenterAccountRequest> OnUnlinkGameCenterAccountRequestEvent; //Field offset: 0xAA8
	private PlayFabResultEvent<UnlinkGameCenterAccountResult> OnUnlinkGameCenterAccountResultEvent; //Field offset: 0xAB0
	private PlayFabRequestEvent<UnlinkGoogleAccountRequest> OnUnlinkGoogleAccountRequestEvent; //Field offset: 0xAB8
	private PlayFabResultEvent<UnlinkGoogleAccountResult> OnUnlinkGoogleAccountResultEvent; //Field offset: 0xAC0
	private PlayFabRequestEvent<UnlinkGooglePlayGamesServicesAccountRequest> OnUnlinkGooglePlayGamesServicesAccountRequestEvent; //Field offset: 0xAC8
	private PlayFabResultEvent<UnlinkGooglePlayGamesServicesAccountResult> OnUnlinkGooglePlayGamesServicesAccountResultEvent; //Field offset: 0xAD0
	private PlayFabRequestEvent<UnlinkIOSDeviceIDRequest> OnUnlinkIOSDeviceIDRequestEvent; //Field offset: 0xAD8
	private PlayFabResultEvent<UnlinkIOSDeviceIDResult> OnUnlinkIOSDeviceIDResultEvent; //Field offset: 0xAE0
	private PlayFabRequestEvent<UnlinkKongregateAccountRequest> OnUnlinkKongregateRequestEvent; //Field offset: 0xAE8
	private PlayFabResultEvent<UnlinkKongregateAccountResult> OnUnlinkKongregateResultEvent; //Field offset: 0xAF0
	private PlayFabRequestEvent<UnlinkNintendoServiceAccountRequest> OnUnlinkNintendoServiceAccountRequestEvent; //Field offset: 0xAF8
	private PlayFabResultEvent<EmptyResponse> OnUnlinkNintendoServiceAccountResultEvent; //Field offset: 0xB00
	private PlayFabRequestEvent<UnlinkNintendoSwitchDeviceIdRequest> OnUnlinkNintendoSwitchDeviceIdRequestEvent; //Field offset: 0xB08
	private PlayFabResultEvent<UnlinkNintendoSwitchDeviceIdResult> OnUnlinkNintendoSwitchDeviceIdResultEvent; //Field offset: 0xB10
	private PlayFabRequestEvent<UnlinkOpenIdConnectRequest> OnUnlinkOpenIdConnectRequestEvent; //Field offset: 0xB18
	private PlayFabResultEvent<EmptyResponse> OnUnlinkOpenIdConnectResultEvent; //Field offset: 0xB20
	private PlayFabRequestEvent<UnlinkPSNAccountRequest> OnUnlinkPSNAccountRequestEvent; //Field offset: 0xB28
	private PlayFabResultEvent<UnlinkPSNAccountResult> OnUnlinkPSNAccountResultEvent; //Field offset: 0xB30
	private PlayFabRequestEvent<UnlinkSteamAccountRequest> OnUnlinkSteamAccountRequestEvent; //Field offset: 0xB38
	private PlayFabResultEvent<UnlinkSteamAccountResult> OnUnlinkSteamAccountResultEvent; //Field offset: 0xB40
	private PlayFabRequestEvent<UnlinkTwitchAccountRequest> OnUnlinkTwitchRequestEvent; //Field offset: 0xB48
	private PlayFabResultEvent<UnlinkTwitchAccountResult> OnUnlinkTwitchResultEvent; //Field offset: 0xB50
	private PlayFabRequestEvent<UnlinkXboxAccountRequest> OnUnlinkXboxAccountRequestEvent; //Field offset: 0xB58
	private PlayFabResultEvent<UnlinkXboxAccountResult> OnUnlinkXboxAccountResultEvent; //Field offset: 0xB60
	private PlayFabRequestEvent<UnlockContainerInstanceRequest> OnUnlockContainerInstanceRequestEvent; //Field offset: 0xB68
	private PlayFabResultEvent<UnlockContainerItemResult> OnUnlockContainerInstanceResultEvent; //Field offset: 0xB70
	private PlayFabRequestEvent<UnlockContainerItemRequest> OnUnlockContainerItemRequestEvent; //Field offset: 0xB78
	private PlayFabResultEvent<UnlockContainerItemResult> OnUnlockContainerItemResultEvent; //Field offset: 0xB80
	private PlayFabRequestEvent<UpdateAvatarUrlRequest> OnUpdateAvatarUrlRequestEvent; //Field offset: 0xB88
	private PlayFabResultEvent<EmptyResponse> OnUpdateAvatarUrlResultEvent; //Field offset: 0xB90
	private PlayFabRequestEvent<UpdateCharacterDataRequest> OnUpdateCharacterDataRequestEvent; //Field offset: 0xB98
	private PlayFabResultEvent<UpdateCharacterDataResult> OnUpdateCharacterDataResultEvent; //Field offset: 0xBA0
	private PlayFabRequestEvent<UpdateCharacterStatisticsRequest> OnUpdateCharacterStatisticsRequestEvent; //Field offset: 0xBA8
	private PlayFabResultEvent<UpdateCharacterStatisticsResult> OnUpdateCharacterStatisticsResultEvent; //Field offset: 0xBB0
	private PlayFabRequestEvent<UpdatePlayerCustomPropertiesRequest> OnUpdatePlayerCustomPropertiesRequestEvent; //Field offset: 0xBB8
	private PlayFabResultEvent<UpdatePlayerCustomPropertiesResult> OnUpdatePlayerCustomPropertiesResultEvent; //Field offset: 0xBC0
	private PlayFabRequestEvent<UpdatePlayerStatisticsRequest> OnUpdatePlayerStatisticsRequestEvent; //Field offset: 0xBC8
	private PlayFabResultEvent<UpdatePlayerStatisticsResult> OnUpdatePlayerStatisticsResultEvent; //Field offset: 0xBD0
	private PlayFabRequestEvent<UpdateSharedGroupDataRequest> OnUpdateSharedGroupDataRequestEvent; //Field offset: 0xBD8
	private PlayFabResultEvent<UpdateSharedGroupDataResult> OnUpdateSharedGroupDataResultEvent; //Field offset: 0xBE0
	private PlayFabRequestEvent<UpdateUserDataRequest> OnUpdateUserDataRequestEvent; //Field offset: 0xBE8
	private PlayFabResultEvent<UpdateUserDataResult> OnUpdateUserDataResultEvent; //Field offset: 0xBF0
	private PlayFabRequestEvent<UpdateUserDataRequest> OnUpdateUserPublisherDataRequestEvent; //Field offset: 0xBF8
	private PlayFabResultEvent<UpdateUserDataResult> OnUpdateUserPublisherDataResultEvent; //Field offset: 0xC00
	private PlayFabRequestEvent<UpdateUserTitleDisplayNameRequest> OnUpdateUserTitleDisplayNameRequestEvent; //Field offset: 0xC08
	private PlayFabResultEvent<UpdateUserTitleDisplayNameResult> OnUpdateUserTitleDisplayNameResultEvent; //Field offset: 0xC10
	private PlayFabRequestEvent<ValidateAmazonReceiptRequest> OnValidateAmazonIAPReceiptRequestEvent; //Field offset: 0xC18
	private PlayFabResultEvent<ValidateAmazonReceiptResult> OnValidateAmazonIAPReceiptResultEvent; //Field offset: 0xC20
	private PlayFabRequestEvent<ValidateGooglePlayPurchaseRequest> OnValidateGooglePlayPurchaseRequestEvent; //Field offset: 0xC28
	private PlayFabResultEvent<ValidateGooglePlayPurchaseResult> OnValidateGooglePlayPurchaseResultEvent; //Field offset: 0xC30
	private PlayFabRequestEvent<ValidateIOSReceiptRequest> OnValidateIOSReceiptRequestEvent; //Field offset: 0xC38
	private PlayFabResultEvent<ValidateIOSReceiptResult> OnValidateIOSReceiptResultEvent; //Field offset: 0xC40
	private PlayFabRequestEvent<ValidateWindowsReceiptRequest> OnValidateWindowsStoreReceiptRequestEvent; //Field offset: 0xC48
	private PlayFabResultEvent<ValidateWindowsReceiptResult> OnValidateWindowsStoreReceiptResultEvent; //Field offset: 0xC50
	private PlayFabRequestEvent<WriteClientCharacterEventRequest> OnWriteCharacterEventRequestEvent; //Field offset: 0xC58
	private PlayFabResultEvent<WriteEventResponse> OnWriteCharacterEventResultEvent; //Field offset: 0xC60
	private PlayFabRequestEvent<WriteClientPlayerEventRequest> OnWritePlayerEventRequestEvent; //Field offset: 0xC68
	private PlayFabResultEvent<WriteEventResponse> OnWritePlayerEventResultEvent; //Field offset: 0xC70
	private PlayFabRequestEvent<WriteTitleEventRequest> OnWriteTitleEventRequestEvent; //Field offset: 0xC78
	private PlayFabResultEvent<WriteEventResponse> OnWriteTitleEventResultEvent; //Field offset: 0xC80
	private PlayFabRequestEvent<ExecuteEntityCloudScriptRequest> OnCloudScriptExecuteEntityCloudScriptRequestEvent; //Field offset: 0xC88
	private PlayFabResultEvent<ExecuteCloudScriptResult> OnCloudScriptExecuteEntityCloudScriptResultEvent; //Field offset: 0xC90
	private PlayFabRequestEvent<ExecuteFunctionRequest> OnCloudScriptExecuteFunctionRequestEvent; //Field offset: 0xC98
	private PlayFabResultEvent<ExecuteFunctionResult> OnCloudScriptExecuteFunctionResultEvent; //Field offset: 0xCA0
	private PlayFabRequestEvent<GetFunctionRequest> OnCloudScriptGetFunctionRequestEvent; //Field offset: 0xCA8
	private PlayFabResultEvent<GetFunctionResult> OnCloudScriptGetFunctionResultEvent; //Field offset: 0xCB0
	private PlayFabRequestEvent<ListFunctionsRequest> OnCloudScriptListEventHubFunctionsRequestEvent; //Field offset: 0xCB8
	private PlayFabResultEvent<ListEventHubFunctionsResult> OnCloudScriptListEventHubFunctionsResultEvent; //Field offset: 0xCC0
	private PlayFabRequestEvent<ListFunctionsRequest> OnCloudScriptListFunctionsRequestEvent; //Field offset: 0xCC8
	private PlayFabResultEvent<ListFunctionsResult> OnCloudScriptListFunctionsResultEvent; //Field offset: 0xCD0
	private PlayFabRequestEvent<ListFunctionsRequest> OnCloudScriptListHttpFunctionsRequestEvent; //Field offset: 0xCD8
	private PlayFabResultEvent<ListHttpFunctionsResult> OnCloudScriptListHttpFunctionsResultEvent; //Field offset: 0xCE0
	private PlayFabRequestEvent<ListFunctionsRequest> OnCloudScriptListQueuedFunctionsRequestEvent; //Field offset: 0xCE8
	private PlayFabResultEvent<ListQueuedFunctionsResult> OnCloudScriptListQueuedFunctionsResultEvent; //Field offset: 0xCF0
	private PlayFabRequestEvent<PostFunctionResultForEntityTriggeredActionRequest> OnCloudScriptPostFunctionResultForEntityTriggeredActionRequestEvent; //Field offset: 0xCF8
	private PlayFabResultEvent<EmptyResult> OnCloudScriptPostFunctionResultForEntityTriggeredActionResultEvent; //Field offset: 0xD00
	private PlayFabRequestEvent<PostFunctionResultForFunctionExecutionRequest> OnCloudScriptPostFunctionResultForFunctionExecutionRequestEvent; //Field offset: 0xD08
	private PlayFabResultEvent<EmptyResult> OnCloudScriptPostFunctionResultForFunctionExecutionResultEvent; //Field offset: 0xD10
	private PlayFabRequestEvent<PostFunctionResultForPlayerTriggeredActionRequest> OnCloudScriptPostFunctionResultForPlayerTriggeredActionRequestEvent; //Field offset: 0xD18
	private PlayFabResultEvent<EmptyResult> OnCloudScriptPostFunctionResultForPlayerTriggeredActionResultEvent; //Field offset: 0xD20
	private PlayFabRequestEvent<PostFunctionResultForScheduledTaskRequest> OnCloudScriptPostFunctionResultForScheduledTaskRequestEvent; //Field offset: 0xD28
	private PlayFabResultEvent<EmptyResult> OnCloudScriptPostFunctionResultForScheduledTaskResultEvent; //Field offset: 0xD30
	private PlayFabRequestEvent<RegisterEventHubFunctionRequest> OnCloudScriptRegisterEventHubFunctionRequestEvent; //Field offset: 0xD38
	private PlayFabResultEvent<EmptyResult> OnCloudScriptRegisterEventHubFunctionResultEvent; //Field offset: 0xD40
	private PlayFabRequestEvent<RegisterHttpFunctionRequest> OnCloudScriptRegisterHttpFunctionRequestEvent; //Field offset: 0xD48
	private PlayFabResultEvent<EmptyResult> OnCloudScriptRegisterHttpFunctionResultEvent; //Field offset: 0xD50
	private PlayFabRequestEvent<RegisterQueuedFunctionRequest> OnCloudScriptRegisterQueuedFunctionRequestEvent; //Field offset: 0xD58
	private PlayFabResultEvent<EmptyResult> OnCloudScriptRegisterQueuedFunctionResultEvent; //Field offset: 0xD60
	private PlayFabRequestEvent<UnregisterFunctionRequest> OnCloudScriptUnregisterFunctionRequestEvent; //Field offset: 0xD68
	private PlayFabResultEvent<EmptyResult> OnCloudScriptUnregisterFunctionResultEvent; //Field offset: 0xD70
	private PlayFabRequestEvent<AbortFileUploadsRequest> OnDataAbortFileUploadsRequestEvent; //Field offset: 0xD78
	private PlayFabResultEvent<AbortFileUploadsResponse> OnDataAbortFileUploadsResultEvent; //Field offset: 0xD80
	private PlayFabRequestEvent<DeleteFilesRequest> OnDataDeleteFilesRequestEvent; //Field offset: 0xD88
	private PlayFabResultEvent<DeleteFilesResponse> OnDataDeleteFilesResultEvent; //Field offset: 0xD90
	private PlayFabRequestEvent<FinalizeFileUploadsRequest> OnDataFinalizeFileUploadsRequestEvent; //Field offset: 0xD98
	private PlayFabResultEvent<FinalizeFileUploadsResponse> OnDataFinalizeFileUploadsResultEvent; //Field offset: 0xDA0
	private PlayFabRequestEvent<GetFilesRequest> OnDataGetFilesRequestEvent; //Field offset: 0xDA8
	private PlayFabResultEvent<GetFilesResponse> OnDataGetFilesResultEvent; //Field offset: 0xDB0
	private PlayFabRequestEvent<GetObjectsRequest> OnDataGetObjectsRequestEvent; //Field offset: 0xDB8
	private PlayFabResultEvent<GetObjectsResponse> OnDataGetObjectsResultEvent; //Field offset: 0xDC0
	private PlayFabRequestEvent<InitiateFileUploadsRequest> OnDataInitiateFileUploadsRequestEvent; //Field offset: 0xDC8
	private PlayFabResultEvent<InitiateFileUploadsResponse> OnDataInitiateFileUploadsResultEvent; //Field offset: 0xDD0
	private PlayFabRequestEvent<SetObjectsRequest> OnDataSetObjectsRequestEvent; //Field offset: 0xDD8
	private PlayFabResultEvent<SetObjectsResponse> OnDataSetObjectsResultEvent; //Field offset: 0xDE0
	private PlayFabRequestEvent<AddInventoryItemsRequest> OnEconomyAddInventoryItemsRequestEvent; //Field offset: 0xDE8
	private PlayFabResultEvent<AddInventoryItemsResponse> OnEconomyAddInventoryItemsResultEvent; //Field offset: 0xDF0
	private PlayFabRequestEvent<CreateDraftItemRequest> OnEconomyCreateDraftItemRequestEvent; //Field offset: 0xDF8
	private PlayFabResultEvent<CreateDraftItemResponse> OnEconomyCreateDraftItemResultEvent; //Field offset: 0xE00
	private PlayFabRequestEvent<CreateUploadUrlsRequest> OnEconomyCreateUploadUrlsRequestEvent; //Field offset: 0xE08
	private PlayFabResultEvent<CreateUploadUrlsResponse> OnEconomyCreateUploadUrlsResultEvent; //Field offset: 0xE10
	private PlayFabRequestEvent<DeleteEntityItemReviewsRequest> OnEconomyDeleteEntityItemReviewsRequestEvent; //Field offset: 0xE18
	private PlayFabResultEvent<DeleteEntityItemReviewsResponse> OnEconomyDeleteEntityItemReviewsResultEvent; //Field offset: 0xE20
	private PlayFabRequestEvent<DeleteInventoryCollectionRequest> OnEconomyDeleteInventoryCollectionRequestEvent; //Field offset: 0xE28
	private PlayFabResultEvent<DeleteInventoryCollectionResponse> OnEconomyDeleteInventoryCollectionResultEvent; //Field offset: 0xE30
	private PlayFabRequestEvent<DeleteInventoryItemsRequest> OnEconomyDeleteInventoryItemsRequestEvent; //Field offset: 0xE38
	private PlayFabResultEvent<DeleteInventoryItemsResponse> OnEconomyDeleteInventoryItemsResultEvent; //Field offset: 0xE40
	private PlayFabRequestEvent<DeleteItemRequest> OnEconomyDeleteItemRequestEvent; //Field offset: 0xE48
	private PlayFabResultEvent<DeleteItemResponse> OnEconomyDeleteItemResultEvent; //Field offset: 0xE50
	private PlayFabRequestEvent<ExecuteInventoryOperationsRequest> OnEconomyExecuteInventoryOperationsRequestEvent; //Field offset: 0xE58
	private PlayFabResultEvent<ExecuteInventoryOperationsResponse> OnEconomyExecuteInventoryOperationsResultEvent; //Field offset: 0xE60
	private PlayFabRequestEvent<ExecuteTransferOperationsRequest> OnEconomyExecuteTransferOperationsRequestEvent; //Field offset: 0xE68
	private PlayFabResultEvent<ExecuteTransferOperationsResponse> OnEconomyExecuteTransferOperationsResultEvent; //Field offset: 0xE70
	private PlayFabRequestEvent<GetCatalogConfigRequest> OnEconomyGetCatalogConfigRequestEvent; //Field offset: 0xE78
	private PlayFabResultEvent<GetCatalogConfigResponse> OnEconomyGetCatalogConfigResultEvent; //Field offset: 0xE80
	private PlayFabRequestEvent<GetDraftItemRequest> OnEconomyGetDraftItemRequestEvent; //Field offset: 0xE88
	private PlayFabResultEvent<GetDraftItemResponse> OnEconomyGetDraftItemResultEvent; //Field offset: 0xE90
	private PlayFabRequestEvent<GetDraftItemsRequest> OnEconomyGetDraftItemsRequestEvent; //Field offset: 0xE98
	private PlayFabResultEvent<GetDraftItemsResponse> OnEconomyGetDraftItemsResultEvent; //Field offset: 0xEA0
	private PlayFabRequestEvent<GetEntityDraftItemsRequest> OnEconomyGetEntityDraftItemsRequestEvent; //Field offset: 0xEA8
	private PlayFabResultEvent<GetEntityDraftItemsResponse> OnEconomyGetEntityDraftItemsResultEvent; //Field offset: 0xEB0
	private PlayFabRequestEvent<GetEntityItemReviewRequest> OnEconomyGetEntityItemReviewRequestEvent; //Field offset: 0xEB8
	private PlayFabResultEvent<GetEntityItemReviewResponse> OnEconomyGetEntityItemReviewResultEvent; //Field offset: 0xEC0
	private PlayFabRequestEvent<GetInventoryCollectionIdsRequest> OnEconomyGetInventoryCollectionIdsRequestEvent; //Field offset: 0xEC8
	private PlayFabResultEvent<GetInventoryCollectionIdsResponse> OnEconomyGetInventoryCollectionIdsResultEvent; //Field offset: 0xED0
	private PlayFabRequestEvent<GetInventoryItemsRequest> OnEconomyGetInventoryItemsRequestEvent; //Field offset: 0xED8
	private PlayFabResultEvent<GetInventoryItemsResponse> OnEconomyGetInventoryItemsResultEvent; //Field offset: 0xEE0
	private PlayFabRequestEvent<GetInventoryOperationStatusRequest> OnEconomyGetInventoryOperationStatusRequestEvent; //Field offset: 0xEE8
	private PlayFabResultEvent<GetInventoryOperationStatusResponse> OnEconomyGetInventoryOperationStatusResultEvent; //Field offset: 0xEF0
	private PlayFabRequestEvent<GetItemRequest> OnEconomyGetItemRequestEvent; //Field offset: 0xEF8
	private PlayFabResultEvent<GetItemResponse> OnEconomyGetItemResultEvent; //Field offset: 0xF00
	private PlayFabRequestEvent<GetItemContainersRequest> OnEconomyGetItemContainersRequestEvent; //Field offset: 0xF08
	private PlayFabResultEvent<GetItemContainersResponse> OnEconomyGetItemContainersResultEvent; //Field offset: 0xF10
	private PlayFabRequestEvent<GetItemModerationStateRequest> OnEconomyGetItemModerationStateRequestEvent; //Field offset: 0xF18
	private PlayFabResultEvent<GetItemModerationStateResponse> OnEconomyGetItemModerationStateResultEvent; //Field offset: 0xF20
	private PlayFabRequestEvent<GetItemPublishStatusRequest> OnEconomyGetItemPublishStatusRequestEvent; //Field offset: 0xF28
	private PlayFabResultEvent<GetItemPublishStatusResponse> OnEconomyGetItemPublishStatusResultEvent; //Field offset: 0xF30
	private PlayFabRequestEvent<GetItemReviewsRequest> OnEconomyGetItemReviewsRequestEvent; //Field offset: 0xF38
	private PlayFabResultEvent<GetItemReviewsResponse> OnEconomyGetItemReviewsResultEvent; //Field offset: 0xF40
	private PlayFabRequestEvent<GetItemReviewSummaryRequest> OnEconomyGetItemReviewSummaryRequestEvent; //Field offset: 0xF48
	private PlayFabResultEvent<GetItemReviewSummaryResponse> OnEconomyGetItemReviewSummaryResultEvent; //Field offset: 0xF50
	private PlayFabRequestEvent<GetItemsRequest> OnEconomyGetItemsRequestEvent; //Field offset: 0xF58
	private PlayFabResultEvent<GetItemsResponse> OnEconomyGetItemsResultEvent; //Field offset: 0xF60
	private PlayFabRequestEvent<GetTransactionHistoryRequest> OnEconomyGetTransactionHistoryRequestEvent; //Field offset: 0xF68
	private PlayFabResultEvent<GetTransactionHistoryResponse> OnEconomyGetTransactionHistoryResultEvent; //Field offset: 0xF70
	private PlayFabRequestEvent<PublishDraftItemRequest> OnEconomyPublishDraftItemRequestEvent; //Field offset: 0xF78
	private PlayFabResultEvent<PublishDraftItemResponse> OnEconomyPublishDraftItemResultEvent; //Field offset: 0xF80
	private PlayFabRequestEvent<PurchaseInventoryItemsRequest> OnEconomyPurchaseInventoryItemsRequestEvent; //Field offset: 0xF88
	private PlayFabResultEvent<PurchaseInventoryItemsResponse> OnEconomyPurchaseInventoryItemsResultEvent; //Field offset: 0xF90
	private PlayFabRequestEvent<RedeemAppleAppStoreInventoryItemsRequest> OnEconomyRedeemAppleAppStoreInventoryItemsRequestEvent; //Field offset: 0xF98
	private PlayFabResultEvent<RedeemAppleAppStoreInventoryItemsResponse> OnEconomyRedeemAppleAppStoreInventoryItemsResultEvent; //Field offset: 0xFA0
	private PlayFabRequestEvent<RedeemAppleAppStoreWithJwsInventoryItemsRequest> OnEconomyRedeemAppleAppStoreWithJwsInventoryItemsRequestEvent; //Field offset: 0xFA8
	private PlayFabResultEvent<RedeemAppleAppStoreWithJwsInventoryItemsResponse> OnEconomyRedeemAppleAppStoreWithJwsInventoryItemsResultEvent; //Field offset: 0xFB0
	private PlayFabRequestEvent<RedeemGooglePlayInventoryItemsRequest> OnEconomyRedeemGooglePlayInventoryItemsRequestEvent; //Field offset: 0xFB8
	private PlayFabResultEvent<RedeemGooglePlayInventoryItemsResponse> OnEconomyRedeemGooglePlayInventoryItemsResultEvent; //Field offset: 0xFC0
	private PlayFabRequestEvent<RedeemMicrosoftStoreInventoryItemsRequest> OnEconomyRedeemMicrosoftStoreInventoryItemsRequestEvent; //Field offset: 0xFC8
	private PlayFabResultEvent<RedeemMicrosoftStoreInventoryItemsResponse> OnEconomyRedeemMicrosoftStoreInventoryItemsResultEvent; //Field offset: 0xFD0
	private PlayFabRequestEvent<RedeemNintendoEShopInventoryItemsRequest> OnEconomyRedeemNintendoEShopInventoryItemsRequestEvent; //Field offset: 0xFD8
	private PlayFabResultEvent<RedeemNintendoEShopInventoryItemsResponse> OnEconomyRedeemNintendoEShopInventoryItemsResultEvent; //Field offset: 0xFE0
	private PlayFabRequestEvent<RedeemPlayStationStoreInventoryItemsRequest> OnEconomyRedeemPlayStationStoreInventoryItemsRequestEvent; //Field offset: 0xFE8
	private PlayFabResultEvent<RedeemPlayStationStoreInventoryItemsResponse> OnEconomyRedeemPlayStationStoreInventoryItemsResultEvent; //Field offset: 0xFF0
	private PlayFabRequestEvent<RedeemSteamInventoryItemsRequest> OnEconomyRedeemSteamInventoryItemsRequestEvent; //Field offset: 0xFF8
	private PlayFabResultEvent<RedeemSteamInventoryItemsResponse> OnEconomyRedeemSteamInventoryItemsResultEvent; //Field offset: 0x1000
	private PlayFabRequestEvent<ReportItemRequest> OnEconomyReportItemRequestEvent; //Field offset: 0x1008
	private PlayFabResultEvent<ReportItemResponse> OnEconomyReportItemResultEvent; //Field offset: 0x1010
	private PlayFabRequestEvent<ReportItemReviewRequest> OnEconomyReportItemReviewRequestEvent; //Field offset: 0x1018
	private PlayFabResultEvent<ReportItemReviewResponse> OnEconomyReportItemReviewResultEvent; //Field offset: 0x1020
	private PlayFabRequestEvent<ReviewItemRequest> OnEconomyReviewItemRequestEvent; //Field offset: 0x1028
	private PlayFabResultEvent<ReviewItemResponse> OnEconomyReviewItemResultEvent; //Field offset: 0x1030
	private PlayFabRequestEvent<SearchItemsRequest> OnEconomySearchItemsRequestEvent; //Field offset: 0x1038
	private PlayFabResultEvent<SearchItemsResponse> OnEconomySearchItemsResultEvent; //Field offset: 0x1040
	private PlayFabRequestEvent<SetItemModerationStateRequest> OnEconomySetItemModerationStateRequestEvent; //Field offset: 0x1048
	private PlayFabResultEvent<SetItemModerationStateResponse> OnEconomySetItemModerationStateResultEvent; //Field offset: 0x1050
	private PlayFabRequestEvent<SubmitItemReviewVoteRequest> OnEconomySubmitItemReviewVoteRequestEvent; //Field offset: 0x1058
	private PlayFabResultEvent<SubmitItemReviewVoteResponse> OnEconomySubmitItemReviewVoteResultEvent; //Field offset: 0x1060
	private PlayFabRequestEvent<SubtractInventoryItemsRequest> OnEconomySubtractInventoryItemsRequestEvent; //Field offset: 0x1068
	private PlayFabResultEvent<SubtractInventoryItemsResponse> OnEconomySubtractInventoryItemsResultEvent; //Field offset: 0x1070
	private PlayFabRequestEvent<TakedownItemReviewsRequest> OnEconomyTakedownItemReviewsRequestEvent; //Field offset: 0x1078
	private PlayFabResultEvent<TakedownItemReviewsResponse> OnEconomyTakedownItemReviewsResultEvent; //Field offset: 0x1080
	private PlayFabRequestEvent<TransferInventoryItemsRequest> OnEconomyTransferInventoryItemsRequestEvent; //Field offset: 0x1088
	private PlayFabResultEvent<TransferInventoryItemsResponse> OnEconomyTransferInventoryItemsResultEvent; //Field offset: 0x1090
	private PlayFabRequestEvent<UpdateCatalogConfigRequest> OnEconomyUpdateCatalogConfigRequestEvent; //Field offset: 0x1098
	private PlayFabResultEvent<UpdateCatalogConfigResponse> OnEconomyUpdateCatalogConfigResultEvent; //Field offset: 0x10A0
	private PlayFabRequestEvent<UpdateDraftItemRequest> OnEconomyUpdateDraftItemRequestEvent; //Field offset: 0x10A8
	private PlayFabResultEvent<UpdateDraftItemResponse> OnEconomyUpdateDraftItemResultEvent; //Field offset: 0x10B0
	private PlayFabRequestEvent<UpdateInventoryItemsRequest> OnEconomyUpdateInventoryItemsRequestEvent; //Field offset: 0x10B8
	private PlayFabResultEvent<UpdateInventoryItemsResponse> OnEconomyUpdateInventoryItemsResultEvent; //Field offset: 0x10C0
	private PlayFabRequestEvent<CreateTelemetryKeyRequest> OnEventsCreateTelemetryKeyRequestEvent; //Field offset: 0x10C8
	private PlayFabResultEvent<CreateTelemetryKeyResponse> OnEventsCreateTelemetryKeyResultEvent; //Field offset: 0x10D0
	private PlayFabRequestEvent<DeleteDataConnectionRequest> OnEventsDeleteDataConnectionRequestEvent; //Field offset: 0x10D8
	private PlayFabResultEvent<DeleteDataConnectionResponse> OnEventsDeleteDataConnectionResultEvent; //Field offset: 0x10E0
	private PlayFabRequestEvent<DeleteTelemetryKeyRequest> OnEventsDeleteTelemetryKeyRequestEvent; //Field offset: 0x10E8
	private PlayFabResultEvent<DeleteTelemetryKeyResponse> OnEventsDeleteTelemetryKeyResultEvent; //Field offset: 0x10F0
	private PlayFabRequestEvent<GetDataConnectionRequest> OnEventsGetDataConnectionRequestEvent; //Field offset: 0x10F8
	private PlayFabResultEvent<GetDataConnectionResponse> OnEventsGetDataConnectionResultEvent; //Field offset: 0x1100
	private PlayFabRequestEvent<GetTelemetryKeyRequest> OnEventsGetTelemetryKeyRequestEvent; //Field offset: 0x1108
	private PlayFabResultEvent<GetTelemetryKeyResponse> OnEventsGetTelemetryKeyResultEvent; //Field offset: 0x1110
	private PlayFabRequestEvent<ListDataConnectionsRequest> OnEventsListDataConnectionsRequestEvent; //Field offset: 0x1118
	private PlayFabResultEvent<ListDataConnectionsResponse> OnEventsListDataConnectionsResultEvent; //Field offset: 0x1120
	private PlayFabRequestEvent<ListTelemetryKeysRequest> OnEventsListTelemetryKeysRequestEvent; //Field offset: 0x1128
	private PlayFabResultEvent<ListTelemetryKeysResponse> OnEventsListTelemetryKeysResultEvent; //Field offset: 0x1130
	private PlayFabRequestEvent<SetDataConnectionRequest> OnEventsSetDataConnectionRequestEvent; //Field offset: 0x1138
	private PlayFabResultEvent<SetDataConnectionResponse> OnEventsSetDataConnectionResultEvent; //Field offset: 0x1140
	private PlayFabRequestEvent<SetDataConnectionActiveRequest> OnEventsSetDataConnectionActiveRequestEvent; //Field offset: 0x1148
	private PlayFabResultEvent<SetDataConnectionActiveResponse> OnEventsSetDataConnectionActiveResultEvent; //Field offset: 0x1150
	private PlayFabRequestEvent<SetTelemetryKeyActiveRequest> OnEventsSetTelemetryKeyActiveRequestEvent; //Field offset: 0x1158
	private PlayFabResultEvent<SetTelemetryKeyActiveResponse> OnEventsSetTelemetryKeyActiveResultEvent; //Field offset: 0x1160
	private PlayFabRequestEvent<WriteEventsRequest> OnEventsWriteEventsRequestEvent; //Field offset: 0x1168
	private PlayFabResultEvent<WriteEventsResponse> OnEventsWriteEventsResultEvent; //Field offset: 0x1170
	private PlayFabRequestEvent<WriteEventsRequest> OnEventsWriteTelemetryEventsRequestEvent; //Field offset: 0x1178
	private PlayFabResultEvent<WriteEventsResponse> OnEventsWriteTelemetryEventsResultEvent; //Field offset: 0x1180
	private PlayFabRequestEvent<CreateExclusionGroupRequest> OnExperimentationCreateExclusionGroupRequestEvent; //Field offset: 0x1188
	private PlayFabResultEvent<CreateExclusionGroupResult> OnExperimentationCreateExclusionGroupResultEvent; //Field offset: 0x1190
	private PlayFabRequestEvent<CreateExperimentRequest> OnExperimentationCreateExperimentRequestEvent; //Field offset: 0x1198
	private PlayFabResultEvent<CreateExperimentResult> OnExperimentationCreateExperimentResultEvent; //Field offset: 0x11A0
	private PlayFabRequestEvent<DeleteExclusionGroupRequest> OnExperimentationDeleteExclusionGroupRequestEvent; //Field offset: 0x11A8
	private PlayFabResultEvent<EmptyResponse> OnExperimentationDeleteExclusionGroupResultEvent; //Field offset: 0x11B0
	private PlayFabRequestEvent<DeleteExperimentRequest> OnExperimentationDeleteExperimentRequestEvent; //Field offset: 0x11B8
	private PlayFabResultEvent<EmptyResponse> OnExperimentationDeleteExperimentResultEvent; //Field offset: 0x11C0
	private PlayFabRequestEvent<GetExclusionGroupsRequest> OnExperimentationGetExclusionGroupsRequestEvent; //Field offset: 0x11C8
	private PlayFabResultEvent<GetExclusionGroupsResult> OnExperimentationGetExclusionGroupsResultEvent; //Field offset: 0x11D0
	private PlayFabRequestEvent<GetExclusionGroupTrafficRequest> OnExperimentationGetExclusionGroupTrafficRequestEvent; //Field offset: 0x11D8
	private PlayFabResultEvent<GetExclusionGroupTrafficResult> OnExperimentationGetExclusionGroupTrafficResultEvent; //Field offset: 0x11E0
	private PlayFabRequestEvent<GetExperimentsRequest> OnExperimentationGetExperimentsRequestEvent; //Field offset: 0x11E8
	private PlayFabResultEvent<GetExperimentsResult> OnExperimentationGetExperimentsResultEvent; //Field offset: 0x11F0
	private PlayFabRequestEvent<GetLatestScorecardRequest> OnExperimentationGetLatestScorecardRequestEvent; //Field offset: 0x11F8
	private PlayFabResultEvent<GetLatestScorecardResult> OnExperimentationGetLatestScorecardResultEvent; //Field offset: 0x1200
	private PlayFabRequestEvent<GetTreatmentAssignmentRequest> OnExperimentationGetTreatmentAssignmentRequestEvent; //Field offset: 0x1208
	private PlayFabResultEvent<GetTreatmentAssignmentResult> OnExperimentationGetTreatmentAssignmentResultEvent; //Field offset: 0x1210
	private PlayFabRequestEvent<StartExperimentRequest> OnExperimentationStartExperimentRequestEvent; //Field offset: 0x1218
	private PlayFabResultEvent<EmptyResponse> OnExperimentationStartExperimentResultEvent; //Field offset: 0x1220
	private PlayFabRequestEvent<StopExperimentRequest> OnExperimentationStopExperimentRequestEvent; //Field offset: 0x1228
	private PlayFabResultEvent<EmptyResponse> OnExperimentationStopExperimentResultEvent; //Field offset: 0x1230
	private PlayFabRequestEvent<UpdateExclusionGroupRequest> OnExperimentationUpdateExclusionGroupRequestEvent; //Field offset: 0x1238
	private PlayFabResultEvent<EmptyResponse> OnExperimentationUpdateExclusionGroupResultEvent; //Field offset: 0x1240
	private PlayFabRequestEvent<UpdateExperimentRequest> OnExperimentationUpdateExperimentRequestEvent; //Field offset: 0x1248
	private PlayFabResultEvent<EmptyResponse> OnExperimentationUpdateExperimentResultEvent; //Field offset: 0x1250
	private PlayFabRequestEvent<AcceptGroupApplicationRequest> OnGroupsAcceptGroupApplicationRequestEvent; //Field offset: 0x1258
	private PlayFabResultEvent<EmptyResponse> OnGroupsAcceptGroupApplicationResultEvent; //Field offset: 0x1260
	private PlayFabRequestEvent<AcceptGroupInvitationRequest> OnGroupsAcceptGroupInvitationRequestEvent; //Field offset: 0x1268
	private PlayFabResultEvent<EmptyResponse> OnGroupsAcceptGroupInvitationResultEvent; //Field offset: 0x1270
	private PlayFabRequestEvent<AddMembersRequest> OnGroupsAddMembersRequestEvent; //Field offset: 0x1278
	private PlayFabResultEvent<EmptyResponse> OnGroupsAddMembersResultEvent; //Field offset: 0x1280
	private PlayFabRequestEvent<ApplyToGroupRequest> OnGroupsApplyToGroupRequestEvent; //Field offset: 0x1288
	private PlayFabResultEvent<ApplyToGroupResponse> OnGroupsApplyToGroupResultEvent; //Field offset: 0x1290
	private PlayFabRequestEvent<BlockEntityRequest> OnGroupsBlockEntityRequestEvent; //Field offset: 0x1298
	private PlayFabResultEvent<EmptyResponse> OnGroupsBlockEntityResultEvent; //Field offset: 0x12A0
	private PlayFabRequestEvent<ChangeMemberRoleRequest> OnGroupsChangeMemberRoleRequestEvent; //Field offset: 0x12A8
	private PlayFabResultEvent<EmptyResponse> OnGroupsChangeMemberRoleResultEvent; //Field offset: 0x12B0
	private PlayFabRequestEvent<CreateGroupRequest> OnGroupsCreateGroupRequestEvent; //Field offset: 0x12B8
	private PlayFabResultEvent<CreateGroupResponse> OnGroupsCreateGroupResultEvent; //Field offset: 0x12C0
	private PlayFabRequestEvent<CreateGroupRoleRequest> OnGroupsCreateRoleRequestEvent; //Field offset: 0x12C8
	private PlayFabResultEvent<CreateGroupRoleResponse> OnGroupsCreateRoleResultEvent; //Field offset: 0x12D0
	private PlayFabRequestEvent<DeleteGroupRequest> OnGroupsDeleteGroupRequestEvent; //Field offset: 0x12D8
	private PlayFabResultEvent<EmptyResponse> OnGroupsDeleteGroupResultEvent; //Field offset: 0x12E0
	private PlayFabRequestEvent<DeleteRoleRequest> OnGroupsDeleteRoleRequestEvent; //Field offset: 0x12E8
	private PlayFabResultEvent<EmptyResponse> OnGroupsDeleteRoleResultEvent; //Field offset: 0x12F0
	private PlayFabRequestEvent<GetGroupRequest> OnGroupsGetGroupRequestEvent; //Field offset: 0x12F8
	private PlayFabResultEvent<GetGroupResponse> OnGroupsGetGroupResultEvent; //Field offset: 0x1300
	private PlayFabRequestEvent<InviteToGroupRequest> OnGroupsInviteToGroupRequestEvent; //Field offset: 0x1308
	private PlayFabResultEvent<InviteToGroupResponse> OnGroupsInviteToGroupResultEvent; //Field offset: 0x1310
	private PlayFabRequestEvent<IsMemberRequest> OnGroupsIsMemberRequestEvent; //Field offset: 0x1318
	private PlayFabResultEvent<IsMemberResponse> OnGroupsIsMemberResultEvent; //Field offset: 0x1320
	private PlayFabRequestEvent<ListGroupApplicationsRequest> OnGroupsListGroupApplicationsRequestEvent; //Field offset: 0x1328
	private PlayFabResultEvent<ListGroupApplicationsResponse> OnGroupsListGroupApplicationsResultEvent; //Field offset: 0x1330
	private PlayFabRequestEvent<ListGroupBlocksRequest> OnGroupsListGroupBlocksRequestEvent; //Field offset: 0x1338
	private PlayFabResultEvent<ListGroupBlocksResponse> OnGroupsListGroupBlocksResultEvent; //Field offset: 0x1340
	private PlayFabRequestEvent<ListGroupInvitationsRequest> OnGroupsListGroupInvitationsRequestEvent; //Field offset: 0x1348
	private PlayFabResultEvent<ListGroupInvitationsResponse> OnGroupsListGroupInvitationsResultEvent; //Field offset: 0x1350
	private PlayFabRequestEvent<ListGroupMembersRequest> OnGroupsListGroupMembersRequestEvent; //Field offset: 0x1358
	private PlayFabResultEvent<ListGroupMembersResponse> OnGroupsListGroupMembersResultEvent; //Field offset: 0x1360
	private PlayFabRequestEvent<ListMembershipRequest> OnGroupsListMembershipRequestEvent; //Field offset: 0x1368
	private PlayFabResultEvent<ListMembershipResponse> OnGroupsListMembershipResultEvent; //Field offset: 0x1370
	private PlayFabRequestEvent<ListMembershipOpportunitiesRequest> OnGroupsListMembershipOpportunitiesRequestEvent; //Field offset: 0x1378
	private PlayFabResultEvent<ListMembershipOpportunitiesResponse> OnGroupsListMembershipOpportunitiesResultEvent; //Field offset: 0x1380
	private PlayFabRequestEvent<RemoveGroupApplicationRequest> OnGroupsRemoveGroupApplicationRequestEvent; //Field offset: 0x1388
	private PlayFabResultEvent<EmptyResponse> OnGroupsRemoveGroupApplicationResultEvent; //Field offset: 0x1390
	private PlayFabRequestEvent<RemoveGroupInvitationRequest> OnGroupsRemoveGroupInvitationRequestEvent; //Field offset: 0x1398
	private PlayFabResultEvent<EmptyResponse> OnGroupsRemoveGroupInvitationResultEvent; //Field offset: 0x13A0
	private PlayFabRequestEvent<RemoveMembersRequest> OnGroupsRemoveMembersRequestEvent; //Field offset: 0x13A8
	private PlayFabResultEvent<EmptyResponse> OnGroupsRemoveMembersResultEvent; //Field offset: 0x13B0
	private PlayFabRequestEvent<UnblockEntityRequest> OnGroupsUnblockEntityRequestEvent; //Field offset: 0x13B8
	private PlayFabResultEvent<EmptyResponse> OnGroupsUnblockEntityResultEvent; //Field offset: 0x13C0
	private PlayFabRequestEvent<UpdateGroupRequest> OnGroupsUpdateGroupRequestEvent; //Field offset: 0x13C8
	private PlayFabResultEvent<UpdateGroupResponse> OnGroupsUpdateGroupResultEvent; //Field offset: 0x13D0
	private PlayFabRequestEvent<UpdateGroupRoleRequest> OnGroupsUpdateRoleRequestEvent; //Field offset: 0x13D8
	private PlayFabResultEvent<UpdateGroupRoleResponse> OnGroupsUpdateRoleResultEvent; //Field offset: 0x13E0
	private PlayFabRequestEvent<InsightsEmptyRequest> OnInsightsGetDetailsRequestEvent; //Field offset: 0x13E8
	private PlayFabResultEvent<InsightsGetDetailsResponse> OnInsightsGetDetailsResultEvent; //Field offset: 0x13F0
	private PlayFabRequestEvent<InsightsEmptyRequest> OnInsightsGetLimitsRequestEvent; //Field offset: 0x13F8
	private PlayFabResultEvent<InsightsGetLimitsResponse> OnInsightsGetLimitsResultEvent; //Field offset: 0x1400
	private PlayFabRequestEvent<InsightsGetOperationStatusRequest> OnInsightsGetOperationStatusRequestEvent; //Field offset: 0x1408
	private PlayFabResultEvent<InsightsGetOperationStatusResponse> OnInsightsGetOperationStatusResultEvent; //Field offset: 0x1410
	private PlayFabRequestEvent<InsightsGetPendingOperationsRequest> OnInsightsGetPendingOperationsRequestEvent; //Field offset: 0x1418
	private PlayFabResultEvent<InsightsGetPendingOperationsResponse> OnInsightsGetPendingOperationsResultEvent; //Field offset: 0x1420
	private PlayFabRequestEvent<InsightsSetPerformanceRequest> OnInsightsSetPerformanceRequestEvent; //Field offset: 0x1428
	private PlayFabResultEvent<InsightsOperationResponse> OnInsightsSetPerformanceResultEvent; //Field offset: 0x1430
	private PlayFabRequestEvent<InsightsSetStorageRetentionRequest> OnInsightsSetStorageRetentionRequestEvent; //Field offset: 0x1438
	private PlayFabResultEvent<InsightsOperationResponse> OnInsightsSetStorageRetentionResultEvent; //Field offset: 0x1440
	private PlayFabRequestEvent<GetLanguageListRequest> OnLocalizationGetLanguageListRequestEvent; //Field offset: 0x1448
	private PlayFabResultEvent<GetLanguageListResponse> OnLocalizationGetLanguageListResultEvent; //Field offset: 0x1450
	private PlayFabRequestEvent<CancelAllMatchmakingTicketsForPlayerRequest> OnMultiplayerCancelAllMatchmakingTicketsForPlayerRequestEvent; //Field offset: 0x1458
	private PlayFabResultEvent<CancelAllMatchmakingTicketsForPlayerResult> OnMultiplayerCancelAllMatchmakingTicketsForPlayerResultEvent; //Field offset: 0x1460
	private PlayFabRequestEvent<CancelAllServerBackfillTicketsForPlayerRequest> OnMultiplayerCancelAllServerBackfillTicketsForPlayerRequestEvent; //Field offset: 0x1468
	private PlayFabResultEvent<CancelAllServerBackfillTicketsForPlayerResult> OnMultiplayerCancelAllServerBackfillTicketsForPlayerResultEvent; //Field offset: 0x1470
	private PlayFabRequestEvent<CancelMatchmakingTicketRequest> OnMultiplayerCancelMatchmakingTicketRequestEvent; //Field offset: 0x1478
	private PlayFabResultEvent<CancelMatchmakingTicketResult> OnMultiplayerCancelMatchmakingTicketResultEvent; //Field offset: 0x1480
	private PlayFabRequestEvent<CancelServerBackfillTicketRequest> OnMultiplayerCancelServerBackfillTicketRequestEvent; //Field offset: 0x1488
	private PlayFabResultEvent<CancelServerBackfillTicketResult> OnMultiplayerCancelServerBackfillTicketResultEvent; //Field offset: 0x1490
	private PlayFabRequestEvent<CreateBuildAliasRequest> OnMultiplayerCreateBuildAliasRequestEvent; //Field offset: 0x1498
	private PlayFabResultEvent<BuildAliasDetailsResponse> OnMultiplayerCreateBuildAliasResultEvent; //Field offset: 0x14A0
	private PlayFabRequestEvent<CreateBuildWithCustomContainerRequest> OnMultiplayerCreateBuildWithCustomContainerRequestEvent; //Field offset: 0x14A8
	private PlayFabResultEvent<CreateBuildWithCustomContainerResponse> OnMultiplayerCreateBuildWithCustomContainerResultEvent; //Field offset: 0x14B0
	private PlayFabRequestEvent<CreateBuildWithManagedContainerRequest> OnMultiplayerCreateBuildWithManagedContainerRequestEvent; //Field offset: 0x14B8
	private PlayFabResultEvent<CreateBuildWithManagedContainerResponse> OnMultiplayerCreateBuildWithManagedContainerResultEvent; //Field offset: 0x14C0
	private PlayFabRequestEvent<CreateBuildWithProcessBasedServerRequest> OnMultiplayerCreateBuildWithProcessBasedServerRequestEvent; //Field offset: 0x14C8
	private PlayFabResultEvent<CreateBuildWithProcessBasedServerResponse> OnMultiplayerCreateBuildWithProcessBasedServerResultEvent; //Field offset: 0x14D0
	private PlayFabRequestEvent<CreateLobbyRequest> OnMultiplayerCreateLobbyRequestEvent; //Field offset: 0x14D8
	private PlayFabResultEvent<CreateLobbyResult> OnMultiplayerCreateLobbyResultEvent; //Field offset: 0x14E0
	private PlayFabRequestEvent<CreateMatchmakingTicketRequest> OnMultiplayerCreateMatchmakingTicketRequestEvent; //Field offset: 0x14E8
	private PlayFabResultEvent<CreateMatchmakingTicketResult> OnMultiplayerCreateMatchmakingTicketResultEvent; //Field offset: 0x14F0
	private PlayFabRequestEvent<CreateRemoteUserRequest> OnMultiplayerCreateRemoteUserRequestEvent; //Field offset: 0x14F8
	private PlayFabResultEvent<CreateRemoteUserResponse> OnMultiplayerCreateRemoteUserResultEvent; //Field offset: 0x1500
	private PlayFabRequestEvent<CreateServerBackfillTicketRequest> OnMultiplayerCreateServerBackfillTicketRequestEvent; //Field offset: 0x1508
	private PlayFabResultEvent<CreateServerBackfillTicketResult> OnMultiplayerCreateServerBackfillTicketResultEvent; //Field offset: 0x1510
	private PlayFabRequestEvent<CreateServerMatchmakingTicketRequest> OnMultiplayerCreateServerMatchmakingTicketRequestEvent; //Field offset: 0x1518
	private PlayFabResultEvent<CreateMatchmakingTicketResult> OnMultiplayerCreateServerMatchmakingTicketResultEvent; //Field offset: 0x1520
	private PlayFabRequestEvent<CreateTitleMultiplayerServersQuotaChangeRequest> OnMultiplayerCreateTitleMultiplayerServersQuotaChangeRequestEvent; //Field offset: 0x1528
	private PlayFabResultEvent<CreateTitleMultiplayerServersQuotaChangeResponse> OnMultiplayerCreateTitleMultiplayerServersQuotaChangeResultEvent; //Field offset: 0x1530
	private PlayFabRequestEvent<DeleteAssetRequest> OnMultiplayerDeleteAssetRequestEvent; //Field offset: 0x1538
	private PlayFabResultEvent<EmptyResponse> OnMultiplayerDeleteAssetResultEvent; //Field offset: 0x1540
	private PlayFabRequestEvent<DeleteBuildRequest> OnMultiplayerDeleteBuildRequestEvent; //Field offset: 0x1548
	private PlayFabResultEvent<EmptyResponse> OnMultiplayerDeleteBuildResultEvent; //Field offset: 0x1550
	private PlayFabRequestEvent<DeleteBuildAliasRequest> OnMultiplayerDeleteBuildAliasRequestEvent; //Field offset: 0x1558
	private PlayFabResultEvent<EmptyResponse> OnMultiplayerDeleteBuildAliasResultEvent; //Field offset: 0x1560
	private PlayFabRequestEvent<DeleteBuildRegionRequest> OnMultiplayerDeleteBuildRegionRequestEvent; //Field offset: 0x1568
	private PlayFabResultEvent<EmptyResponse> OnMultiplayerDeleteBuildRegionResultEvent; //Field offset: 0x1570
	private PlayFabRequestEvent<DeleteCertificateRequest> OnMultiplayerDeleteCertificateRequestEvent; //Field offset: 0x1578
	private PlayFabResultEvent<EmptyResponse> OnMultiplayerDeleteCertificateResultEvent; //Field offset: 0x1580
	private PlayFabRequestEvent<DeleteContainerImageRequest> OnMultiplayerDeleteContainerImageRepositoryRequestEvent; //Field offset: 0x1588
	private PlayFabResultEvent<EmptyResponse> OnMultiplayerDeleteContainerImageRepositoryResultEvent; //Field offset: 0x1590
	private PlayFabRequestEvent<DeleteLobbyRequest> OnMultiplayerDeleteLobbyRequestEvent; //Field offset: 0x1598
	private PlayFabResultEvent<LobbyEmptyResult> OnMultiplayerDeleteLobbyResultEvent; //Field offset: 0x15A0
	private PlayFabRequestEvent<DeleteRemoteUserRequest> OnMultiplayerDeleteRemoteUserRequestEvent; //Field offset: 0x15A8
	private PlayFabResultEvent<EmptyResponse> OnMultiplayerDeleteRemoteUserResultEvent; //Field offset: 0x15B0
	private PlayFabRequestEvent<DeleteSecretRequest> OnMultiplayerDeleteSecretRequestEvent; //Field offset: 0x15B8
	private PlayFabResultEvent<EmptyResponse> OnMultiplayerDeleteSecretResultEvent; //Field offset: 0x15C0
	private PlayFabRequestEvent<EnableMultiplayerServersForTitleRequest> OnMultiplayerEnableMultiplayerServersForTitleRequestEvent; //Field offset: 0x15C8
	private PlayFabResultEvent<EnableMultiplayerServersForTitleResponse> OnMultiplayerEnableMultiplayerServersForTitleResultEvent; //Field offset: 0x15D0
	private PlayFabRequestEvent<FindFriendLobbiesRequest> OnMultiplayerFindFriendLobbiesRequestEvent; //Field offset: 0x15D8
	private PlayFabResultEvent<FindFriendLobbiesResult> OnMultiplayerFindFriendLobbiesResultEvent; //Field offset: 0x15E0
	private PlayFabRequestEvent<FindLobbiesRequest> OnMultiplayerFindLobbiesRequestEvent; //Field offset: 0x15E8
	private PlayFabResultEvent<FindLobbiesResult> OnMultiplayerFindLobbiesResultEvent; //Field offset: 0x15F0
	private PlayFabRequestEvent<GetAssetDownloadUrlRequest> OnMultiplayerGetAssetDownloadUrlRequestEvent; //Field offset: 0x15F8
	private PlayFabResultEvent<GetAssetDownloadUrlResponse> OnMultiplayerGetAssetDownloadUrlResultEvent; //Field offset: 0x1600
	private PlayFabRequestEvent<GetAssetUploadUrlRequest> OnMultiplayerGetAssetUploadUrlRequestEvent; //Field offset: 0x1608
	private PlayFabResultEvent<GetAssetUploadUrlResponse> OnMultiplayerGetAssetUploadUrlResultEvent; //Field offset: 0x1610
	private PlayFabRequestEvent<GetBuildRequest> OnMultiplayerGetBuildRequestEvent; //Field offset: 0x1618
	private PlayFabResultEvent<GetBuildResponse> OnMultiplayerGetBuildResultEvent; //Field offset: 0x1620
	private PlayFabRequestEvent<GetBuildAliasRequest> OnMultiplayerGetBuildAliasRequestEvent; //Field offset: 0x1628
	private PlayFabResultEvent<BuildAliasDetailsResponse> OnMultiplayerGetBuildAliasResultEvent; //Field offset: 0x1630
	private PlayFabRequestEvent<GetContainerRegistryCredentialsRequest> OnMultiplayerGetContainerRegistryCredentialsRequestEvent; //Field offset: 0x1638
	private PlayFabResultEvent<GetContainerRegistryCredentialsResponse> OnMultiplayerGetContainerRegistryCredentialsResultEvent; //Field offset: 0x1640
	private PlayFabRequestEvent<GetLobbyRequest> OnMultiplayerGetLobbyRequestEvent; //Field offset: 0x1648
	private PlayFabResultEvent<GetLobbyResult> OnMultiplayerGetLobbyResultEvent; //Field offset: 0x1650
	private PlayFabRequestEvent<GetMatchRequest> OnMultiplayerGetMatchRequestEvent; //Field offset: 0x1658
	private PlayFabResultEvent<GetMatchResult> OnMultiplayerGetMatchResultEvent; //Field offset: 0x1660
	private PlayFabRequestEvent<GetMatchmakingQueueRequest> OnMultiplayerGetMatchmakingQueueRequestEvent; //Field offset: 0x1668
	private PlayFabResultEvent<GetMatchmakingQueueResult> OnMultiplayerGetMatchmakingQueueResultEvent; //Field offset: 0x1670
	private PlayFabRequestEvent<GetMatchmakingTicketRequest> OnMultiplayerGetMatchmakingTicketRequestEvent; //Field offset: 0x1678
	private PlayFabResultEvent<GetMatchmakingTicketResult> OnMultiplayerGetMatchmakingTicketResultEvent; //Field offset: 0x1680
	private PlayFabRequestEvent<GetMultiplayerServerDetailsRequest> OnMultiplayerGetMultiplayerServerDetailsRequestEvent; //Field offset: 0x1688
	private PlayFabResultEvent<GetMultiplayerServerDetailsResponse> OnMultiplayerGetMultiplayerServerDetailsResultEvent; //Field offset: 0x1690
	private PlayFabRequestEvent<GetMultiplayerServerLogsRequest> OnMultiplayerGetMultiplayerServerLogsRequestEvent; //Field offset: 0x1698
	private PlayFabResultEvent<GetMultiplayerServerLogsResponse> OnMultiplayerGetMultiplayerServerLogsResultEvent; //Field offset: 0x16A0
	private PlayFabRequestEvent<GetMultiplayerSessionLogsBySessionIdRequest> OnMultiplayerGetMultiplayerSessionLogsBySessionIdRequestEvent; //Field offset: 0x16A8
	private PlayFabResultEvent<GetMultiplayerServerLogsResponse> OnMultiplayerGetMultiplayerSessionLogsBySessionIdResultEvent; //Field offset: 0x16B0
	private PlayFabRequestEvent<GetQueueStatisticsRequest> OnMultiplayerGetQueueStatisticsRequestEvent; //Field offset: 0x16B8
	private PlayFabResultEvent<GetQueueStatisticsResult> OnMultiplayerGetQueueStatisticsResultEvent; //Field offset: 0x16C0
	private PlayFabRequestEvent<GetRemoteLoginEndpointRequest> OnMultiplayerGetRemoteLoginEndpointRequestEvent; //Field offset: 0x16C8
	private PlayFabResultEvent<GetRemoteLoginEndpointResponse> OnMultiplayerGetRemoteLoginEndpointResultEvent; //Field offset: 0x16D0
	private PlayFabRequestEvent<GetServerBackfillTicketRequest> OnMultiplayerGetServerBackfillTicketRequestEvent; //Field offset: 0x16D8
	private PlayFabResultEvent<GetServerBackfillTicketResult> OnMultiplayerGetServerBackfillTicketResultEvent; //Field offset: 0x16E0
	private PlayFabRequestEvent<GetTitleEnabledForMultiplayerServersStatusRequest> OnMultiplayerGetTitleEnabledForMultiplayerServersStatusRequestEvent; //Field offset: 0x16E8
	private PlayFabResultEvent<GetTitleEnabledForMultiplayerServersStatusResponse> OnMultiplayerGetTitleEnabledForMultiplayerServersStatusResultEvent; //Field offset: 0x16F0
	private PlayFabRequestEvent<GetTitleMultiplayerServersQuotaChangeRequest> OnMultiplayerGetTitleMultiplayerServersQuotaChangeRequestEvent; //Field offset: 0x16F8
	private PlayFabResultEvent<GetTitleMultiplayerServersQuotaChangeResponse> OnMultiplayerGetTitleMultiplayerServersQuotaChangeResultEvent; //Field offset: 0x1700
	private PlayFabRequestEvent<GetTitleMultiplayerServersQuotasRequest> OnMultiplayerGetTitleMultiplayerServersQuotasRequestEvent; //Field offset: 0x1708
	private PlayFabResultEvent<GetTitleMultiplayerServersQuotasResponse> OnMultiplayerGetTitleMultiplayerServersQuotasResultEvent; //Field offset: 0x1710
	private PlayFabRequestEvent<InviteToLobbyRequest> OnMultiplayerInviteToLobbyRequestEvent; //Field offset: 0x1718
	private PlayFabResultEvent<LobbyEmptyResult> OnMultiplayerInviteToLobbyResultEvent; //Field offset: 0x1720
	private PlayFabRequestEvent<JoinArrangedLobbyRequest> OnMultiplayerJoinArrangedLobbyRequestEvent; //Field offset: 0x1728
	private PlayFabResultEvent<JoinLobbyResult> OnMultiplayerJoinArrangedLobbyResultEvent; //Field offset: 0x1730
	private PlayFabRequestEvent<JoinLobbyRequest> OnMultiplayerJoinLobbyRequestEvent; //Field offset: 0x1738
	private PlayFabResultEvent<JoinLobbyResult> OnMultiplayerJoinLobbyResultEvent; //Field offset: 0x1740
	private PlayFabRequestEvent<JoinLobbyAsServerRequest> OnMultiplayerJoinLobbyAsServerRequestEvent; //Field offset: 0x1748
	private PlayFabResultEvent<JoinLobbyAsServerResult> OnMultiplayerJoinLobbyAsServerResultEvent; //Field offset: 0x1750
	private PlayFabRequestEvent<JoinMatchmakingTicketRequest> OnMultiplayerJoinMatchmakingTicketRequestEvent; //Field offset: 0x1758
	private PlayFabResultEvent<JoinMatchmakingTicketResult> OnMultiplayerJoinMatchmakingTicketResultEvent; //Field offset: 0x1760
	private PlayFabRequestEvent<LeaveLobbyRequest> OnMultiplayerLeaveLobbyRequestEvent; //Field offset: 0x1768
	private PlayFabResultEvent<LobbyEmptyResult> OnMultiplayerLeaveLobbyResultEvent; //Field offset: 0x1770
	private PlayFabRequestEvent<LeaveLobbyAsServerRequest> OnMultiplayerLeaveLobbyAsServerRequestEvent; //Field offset: 0x1778
	private PlayFabResultEvent<LobbyEmptyResult> OnMultiplayerLeaveLobbyAsServerResultEvent; //Field offset: 0x1780
	private PlayFabRequestEvent<ListMultiplayerServersRequest> OnMultiplayerListArchivedMultiplayerServersRequestEvent; //Field offset: 0x1788
	private PlayFabResultEvent<ListMultiplayerServersResponse> OnMultiplayerListArchivedMultiplayerServersResultEvent; //Field offset: 0x1790
	private PlayFabRequestEvent<ListAssetSummariesRequest> OnMultiplayerListAssetSummariesRequestEvent; //Field offset: 0x1798
	private PlayFabResultEvent<ListAssetSummariesResponse> OnMultiplayerListAssetSummariesResultEvent; //Field offset: 0x17A0
	private PlayFabRequestEvent<ListBuildAliasesRequest> OnMultiplayerListBuildAliasesRequestEvent; //Field offset: 0x17A8
	private PlayFabResultEvent<ListBuildAliasesResponse> OnMultiplayerListBuildAliasesResultEvent; //Field offset: 0x17B0
	private PlayFabRequestEvent<ListBuildSummariesRequest> OnMultiplayerListBuildSummariesV2RequestEvent; //Field offset: 0x17B8
	private PlayFabResultEvent<ListBuildSummariesResponse> OnMultiplayerListBuildSummariesV2ResultEvent; //Field offset: 0x17C0
	private PlayFabRequestEvent<ListCertificateSummariesRequest> OnMultiplayerListCertificateSummariesRequestEvent; //Field offset: 0x17C8
	private PlayFabResultEvent<ListCertificateSummariesResponse> OnMultiplayerListCertificateSummariesResultEvent; //Field offset: 0x17D0
	private PlayFabRequestEvent<ListContainerImagesRequest> OnMultiplayerListContainerImagesRequestEvent; //Field offset: 0x17D8
	private PlayFabResultEvent<ListContainerImagesResponse> OnMultiplayerListContainerImagesResultEvent; //Field offset: 0x17E0
	private PlayFabRequestEvent<ListContainerImageTagsRequest> OnMultiplayerListContainerImageTagsRequestEvent; //Field offset: 0x17E8
	private PlayFabResultEvent<ListContainerImageTagsResponse> OnMultiplayerListContainerImageTagsResultEvent; //Field offset: 0x17F0
	private PlayFabRequestEvent<ListMatchmakingQueuesRequest> OnMultiplayerListMatchmakingQueuesRequestEvent; //Field offset: 0x17F8
	private PlayFabResultEvent<ListMatchmakingQueuesResult> OnMultiplayerListMatchmakingQueuesResultEvent; //Field offset: 0x1800
	private PlayFabRequestEvent<ListMatchmakingTicketsForPlayerRequest> OnMultiplayerListMatchmakingTicketsForPlayerRequestEvent; //Field offset: 0x1808
	private PlayFabResultEvent<ListMatchmakingTicketsForPlayerResult> OnMultiplayerListMatchmakingTicketsForPlayerResultEvent; //Field offset: 0x1810
	private PlayFabRequestEvent<ListMultiplayerServersRequest> OnMultiplayerListMultiplayerServersRequestEvent; //Field offset: 0x1818
	private PlayFabResultEvent<ListMultiplayerServersResponse> OnMultiplayerListMultiplayerServersResultEvent; //Field offset: 0x1820
	private PlayFabRequestEvent<ListPartyQosServersRequest> OnMultiplayerListPartyQosServersRequestEvent; //Field offset: 0x1828
	private PlayFabResultEvent<ListPartyQosServersResponse> OnMultiplayerListPartyQosServersResultEvent; //Field offset: 0x1830
	private PlayFabRequestEvent<ListQosServersForTitleRequest> OnMultiplayerListQosServersForTitleRequestEvent; //Field offset: 0x1838
	private PlayFabResultEvent<ListQosServersForTitleResponse> OnMultiplayerListQosServersForTitleResultEvent; //Field offset: 0x1840
	private PlayFabRequestEvent<ListSecretSummariesRequest> OnMultiplayerListSecretSummariesRequestEvent; //Field offset: 0x1848
	private PlayFabResultEvent<ListSecretSummariesResponse> OnMultiplayerListSecretSummariesResultEvent; //Field offset: 0x1850
	private PlayFabRequestEvent<ListServerBackfillTicketsForPlayerRequest> OnMultiplayerListServerBackfillTicketsForPlayerRequestEvent; //Field offset: 0x1858
	private PlayFabResultEvent<ListServerBackfillTicketsForPlayerResult> OnMultiplayerListServerBackfillTicketsForPlayerResultEvent; //Field offset: 0x1860
	private PlayFabRequestEvent<ListTitleMultiplayerServersQuotaChangesRequest> OnMultiplayerListTitleMultiplayerServersQuotaChangesRequestEvent; //Field offset: 0x1868
	private PlayFabResultEvent<ListTitleMultiplayerServersQuotaChangesResponse> OnMultiplayerListTitleMultiplayerServersQuotaChangesResultEvent; //Field offset: 0x1870
	private PlayFabRequestEvent<ListVirtualMachineSummariesRequest> OnMultiplayerListVirtualMachineSummariesRequestEvent; //Field offset: 0x1878
	private PlayFabResultEvent<ListVirtualMachineSummariesResponse> OnMultiplayerListVirtualMachineSummariesResultEvent; //Field offset: 0x1880
	private PlayFabRequestEvent<RemoveMatchmakingQueueRequest> OnMultiplayerRemoveMatchmakingQueueRequestEvent; //Field offset: 0x1888
	private PlayFabResultEvent<RemoveMatchmakingQueueResult> OnMultiplayerRemoveMatchmakingQueueResultEvent; //Field offset: 0x1890
	private PlayFabRequestEvent<RemoveMemberFromLobbyRequest> OnMultiplayerRemoveMemberRequestEvent; //Field offset: 0x1898
	private PlayFabResultEvent<LobbyEmptyResult> OnMultiplayerRemoveMemberResultEvent; //Field offset: 0x18A0
	private PlayFabRequestEvent<RequestMultiplayerServerRequest> OnMultiplayerRequestMultiplayerServerRequestEvent; //Field offset: 0x18A8
	private PlayFabResultEvent<RequestMultiplayerServerResponse> OnMultiplayerRequestMultiplayerServerResultEvent; //Field offset: 0x18B0
	private PlayFabRequestEvent<RequestPartyServiceRequest> OnMultiplayerRequestPartyServiceRequestEvent; //Field offset: 0x18B8
	private PlayFabResultEvent<RequestPartyServiceResponse> OnMultiplayerRequestPartyServiceResultEvent; //Field offset: 0x18C0
	private PlayFabRequestEvent<RolloverContainerRegistryCredentialsRequest> OnMultiplayerRolloverContainerRegistryCredentialsRequestEvent; //Field offset: 0x18C8
	private PlayFabResultEvent<RolloverContainerRegistryCredentialsResponse> OnMultiplayerRolloverContainerRegistryCredentialsResultEvent; //Field offset: 0x18D0
	private PlayFabRequestEvent<SetMatchmakingQueueRequest> OnMultiplayerSetMatchmakingQueueRequestEvent; //Field offset: 0x18D8
	private PlayFabResultEvent<SetMatchmakingQueueResult> OnMultiplayerSetMatchmakingQueueResultEvent; //Field offset: 0x18E0
	private PlayFabRequestEvent<ShutdownMultiplayerServerRequest> OnMultiplayerShutdownMultiplayerServerRequestEvent; //Field offset: 0x18E8
	private PlayFabResultEvent<EmptyResponse> OnMultiplayerShutdownMultiplayerServerResultEvent; //Field offset: 0x18F0
	private PlayFabRequestEvent<SubscribeToLobbyResourceRequest> OnMultiplayerSubscribeToLobbyResourceRequestEvent; //Field offset: 0x18F8
	private PlayFabResultEvent<SubscribeToLobbyResourceResult> OnMultiplayerSubscribeToLobbyResourceResultEvent; //Field offset: 0x1900
	private PlayFabRequestEvent<SubscribeToMatchResourceRequest> OnMultiplayerSubscribeToMatchmakingResourceRequestEvent; //Field offset: 0x1908
	private PlayFabResultEvent<SubscribeToMatchResourceResult> OnMultiplayerSubscribeToMatchmakingResourceResultEvent; //Field offset: 0x1910
	private PlayFabRequestEvent<UnsubscribeFromLobbyResourceRequest> OnMultiplayerUnsubscribeFromLobbyResourceRequestEvent; //Field offset: 0x1918
	private PlayFabResultEvent<LobbyEmptyResult> OnMultiplayerUnsubscribeFromLobbyResourceResultEvent; //Field offset: 0x1920
	private PlayFabRequestEvent<UnsubscribeFromMatchResourceRequest> OnMultiplayerUnsubscribeFromMatchmakingResourceRequestEvent; //Field offset: 0x1928
	private PlayFabResultEvent<UnsubscribeFromMatchResourceResult> OnMultiplayerUnsubscribeFromMatchmakingResourceResultEvent; //Field offset: 0x1930
	private PlayFabRequestEvent<UntagContainerImageRequest> OnMultiplayerUntagContainerImageRequestEvent; //Field offset: 0x1938
	private PlayFabResultEvent<EmptyResponse> OnMultiplayerUntagContainerImageResultEvent; //Field offset: 0x1940
	private PlayFabRequestEvent<UpdateBuildAliasRequest> OnMultiplayerUpdateBuildAliasRequestEvent; //Field offset: 0x1948
	private PlayFabResultEvent<BuildAliasDetailsResponse> OnMultiplayerUpdateBuildAliasResultEvent; //Field offset: 0x1950
	private PlayFabRequestEvent<UpdateBuildNameRequest> OnMultiplayerUpdateBuildNameRequestEvent; //Field offset: 0x1958
	private PlayFabResultEvent<EmptyResponse> OnMultiplayerUpdateBuildNameResultEvent; //Field offset: 0x1960
	private PlayFabRequestEvent<UpdateBuildRegionRequest> OnMultiplayerUpdateBuildRegionRequestEvent; //Field offset: 0x1968
	private PlayFabResultEvent<EmptyResponse> OnMultiplayerUpdateBuildRegionResultEvent; //Field offset: 0x1970
	private PlayFabRequestEvent<UpdateBuildRegionsRequest> OnMultiplayerUpdateBuildRegionsRequestEvent; //Field offset: 0x1978
	private PlayFabResultEvent<EmptyResponse> OnMultiplayerUpdateBuildRegionsResultEvent; //Field offset: 0x1980
	private PlayFabRequestEvent<UpdateLobbyRequest> OnMultiplayerUpdateLobbyRequestEvent; //Field offset: 0x1988
	private PlayFabResultEvent<LobbyEmptyResult> OnMultiplayerUpdateLobbyResultEvent; //Field offset: 0x1990
	private PlayFabRequestEvent<UpdateLobbyAsServerRequest> OnMultiplayerUpdateLobbyAsServerRequestEvent; //Field offset: 0x1998
	private PlayFabResultEvent<LobbyEmptyResult> OnMultiplayerUpdateLobbyAsServerResultEvent; //Field offset: 0x19A0
	private PlayFabRequestEvent<UploadCertificateRequest> OnMultiplayerUploadCertificateRequestEvent; //Field offset: 0x19A8
	private PlayFabResultEvent<EmptyResponse> OnMultiplayerUploadCertificateResultEvent; //Field offset: 0x19B0
	private PlayFabRequestEvent<UploadSecretRequest> OnMultiplayerUploadSecretRequestEvent; //Field offset: 0x19B8
	private PlayFabResultEvent<EmptyResponse> OnMultiplayerUploadSecretResultEvent; //Field offset: 0x19C0
	private PlayFabRequestEvent<GetGlobalPolicyRequest> OnProfilesGetGlobalPolicyRequestEvent; //Field offset: 0x19C8
	private PlayFabResultEvent<GetGlobalPolicyResponse> OnProfilesGetGlobalPolicyResultEvent; //Field offset: 0x19D0
	private PlayFabRequestEvent<GetEntityProfileRequest> OnProfilesGetProfileRequestEvent; //Field offset: 0x19D8
	private PlayFabResultEvent<GetEntityProfileResponse> OnProfilesGetProfileResultEvent; //Field offset: 0x19E0
	private PlayFabRequestEvent<GetEntityProfilesRequest> OnProfilesGetProfilesRequestEvent; //Field offset: 0x19E8
	private PlayFabResultEvent<GetEntityProfilesResponse> OnProfilesGetProfilesResultEvent; //Field offset: 0x19F0
	private PlayFabRequestEvent<GetTitlePlayersFromMasterPlayerAccountIdsRequest> OnProfilesGetTitlePlayersFromMasterPlayerAccountIdsRequestEvent; //Field offset: 0x19F8
	private PlayFabResultEvent<GetTitlePlayersFromMasterPlayerAccountIdsResponse> OnProfilesGetTitlePlayersFromMasterPlayerAccountIdsResultEvent; //Field offset: 0x1A00
	private PlayFabRequestEvent<GetTitlePlayersFromXboxLiveIDsRequest> OnProfilesGetTitlePlayersFromXboxLiveIDsRequestEvent; //Field offset: 0x1A08
	private PlayFabResultEvent<GetTitlePlayersFromProviderIDsResponse> OnProfilesGetTitlePlayersFromXboxLiveIDsResultEvent; //Field offset: 0x1A10
	private PlayFabRequestEvent<SetDisplayNameRequest> OnProfilesSetDisplayNameRequestEvent; //Field offset: 0x1A18
	private PlayFabResultEvent<SetDisplayNameResponse> OnProfilesSetDisplayNameResultEvent; //Field offset: 0x1A20
	private PlayFabRequestEvent<SetGlobalPolicyRequest> OnProfilesSetGlobalPolicyRequestEvent; //Field offset: 0x1A28
	private PlayFabResultEvent<SetGlobalPolicyResponse> OnProfilesSetGlobalPolicyResultEvent; //Field offset: 0x1A30
	private PlayFabRequestEvent<SetProfileLanguageRequest> OnProfilesSetProfileLanguageRequestEvent; //Field offset: 0x1A38
	private PlayFabResultEvent<SetProfileLanguageResponse> OnProfilesSetProfileLanguageResultEvent; //Field offset: 0x1A40
	private PlayFabRequestEvent<SetEntityProfilePolicyRequest> OnProfilesSetProfilePolicyRequestEvent; //Field offset: 0x1A48
	private PlayFabResultEvent<SetEntityProfilePolicyResponse> OnProfilesSetProfilePolicyResultEvent; //Field offset: 0x1A50
	private PlayFabRequestEvent<CreateLeaderboardDefinitionRequest> OnProgressionCreateLeaderboardDefinitionRequestEvent; //Field offset: 0x1A58
	private PlayFabResultEvent<EmptyResponse> OnProgressionCreateLeaderboardDefinitionResultEvent; //Field offset: 0x1A60
	private PlayFabRequestEvent<CreateStatisticDefinitionRequest> OnProgressionCreateStatisticDefinitionRequestEvent; //Field offset: 0x1A68
	private PlayFabResultEvent<EmptyResponse> OnProgressionCreateStatisticDefinitionResultEvent; //Field offset: 0x1A70
	private PlayFabRequestEvent<DeleteLeaderboardDefinitionRequest> OnProgressionDeleteLeaderboardDefinitionRequestEvent; //Field offset: 0x1A78
	private PlayFabResultEvent<EmptyResponse> OnProgressionDeleteLeaderboardDefinitionResultEvent; //Field offset: 0x1A80
	private PlayFabRequestEvent<DeleteLeaderboardEntriesRequest> OnProgressionDeleteLeaderboardEntriesRequestEvent; //Field offset: 0x1A88
	private PlayFabResultEvent<EmptyResponse> OnProgressionDeleteLeaderboardEntriesResultEvent; //Field offset: 0x1A90
	private PlayFabRequestEvent<DeleteStatisticDefinitionRequest> OnProgressionDeleteStatisticDefinitionRequestEvent; //Field offset: 0x1A98
	private PlayFabResultEvent<EmptyResponse> OnProgressionDeleteStatisticDefinitionResultEvent; //Field offset: 0x1AA0
	private PlayFabRequestEvent<DeleteStatisticsRequest> OnProgressionDeleteStatisticsRequestEvent; //Field offset: 0x1AA8
	private PlayFabResultEvent<DeleteStatisticsResponse> OnProgressionDeleteStatisticsResultEvent; //Field offset: 0x1AB0
	private PlayFabRequestEvent<GetFriendLeaderboardForEntityRequest> OnProgressionGetFriendLeaderboardForEntityRequestEvent; //Field offset: 0x1AB8
	private PlayFabResultEvent<GetEntityLeaderboardResponse> OnProgressionGetFriendLeaderboardForEntityResultEvent; //Field offset: 0x1AC0
	private PlayFabRequestEvent<GetEntityLeaderboardRequest> OnProgressionGetLeaderboardRequestEvent; //Field offset: 0x1AC8
	private PlayFabResultEvent<GetEntityLeaderboardResponse> OnProgressionGetLeaderboardResultEvent; //Field offset: 0x1AD0
	private PlayFabRequestEvent<GetLeaderboardAroundEntityRequest> OnProgressionGetLeaderboardAroundEntityRequestEvent; //Field offset: 0x1AD8
	private PlayFabResultEvent<GetEntityLeaderboardResponse> OnProgressionGetLeaderboardAroundEntityResultEvent; //Field offset: 0x1AE0
	private PlayFabRequestEvent<GetLeaderboardDefinitionRequest> OnProgressionGetLeaderboardDefinitionRequestEvent; //Field offset: 0x1AE8
	private PlayFabResultEvent<GetLeaderboardDefinitionResponse> OnProgressionGetLeaderboardDefinitionResultEvent; //Field offset: 0x1AF0
	private PlayFabRequestEvent<GetLeaderboardForEntitiesRequest> OnProgressionGetLeaderboardForEntitiesRequestEvent; //Field offset: 0x1AF8
	private PlayFabResultEvent<GetEntityLeaderboardResponse> OnProgressionGetLeaderboardForEntitiesResultEvent; //Field offset: 0x1B00
	private PlayFabRequestEvent<GetStatisticDefinitionRequest> OnProgressionGetStatisticDefinitionRequestEvent; //Field offset: 0x1B08
	private PlayFabResultEvent<GetStatisticDefinitionResponse> OnProgressionGetStatisticDefinitionResultEvent; //Field offset: 0x1B10
	private PlayFabRequestEvent<GetStatisticsRequest> OnProgressionGetStatisticsRequestEvent; //Field offset: 0x1B18
	private PlayFabResultEvent<GetStatisticsResponse> OnProgressionGetStatisticsResultEvent; //Field offset: 0x1B20
	private PlayFabRequestEvent<GetStatisticsForEntitiesRequest> OnProgressionGetStatisticsForEntitiesRequestEvent; //Field offset: 0x1B28
	private PlayFabResultEvent<GetStatisticsForEntitiesResponse> OnProgressionGetStatisticsForEntitiesResultEvent; //Field offset: 0x1B30
	private PlayFabRequestEvent<IncrementLeaderboardVersionRequest> OnProgressionIncrementLeaderboardVersionRequestEvent; //Field offset: 0x1B38
	private PlayFabResultEvent<IncrementLeaderboardVersionResponse> OnProgressionIncrementLeaderboardVersionResultEvent; //Field offset: 0x1B40
	private PlayFabRequestEvent<IncrementStatisticVersionRequest> OnProgressionIncrementStatisticVersionRequestEvent; //Field offset: 0x1B48
	private PlayFabResultEvent<IncrementStatisticVersionResponse> OnProgressionIncrementStatisticVersionResultEvent; //Field offset: 0x1B50
	private PlayFabRequestEvent<ListLeaderboardDefinitionsRequest> OnProgressionListLeaderboardDefinitionsRequestEvent; //Field offset: 0x1B58
	private PlayFabResultEvent<ListLeaderboardDefinitionsResponse> OnProgressionListLeaderboardDefinitionsResultEvent; //Field offset: 0x1B60
	private PlayFabRequestEvent<ListStatisticDefinitionsRequest> OnProgressionListStatisticDefinitionsRequestEvent; //Field offset: 0x1B68
	private PlayFabResultEvent<ListStatisticDefinitionsResponse> OnProgressionListStatisticDefinitionsResultEvent; //Field offset: 0x1B70
	private PlayFabRequestEvent<UnlinkAggregationSourceFromStatisticRequest> OnProgressionUnlinkAggregationSourceFromStatisticRequestEvent; //Field offset: 0x1B78
	private PlayFabResultEvent<EmptyResponse> OnProgressionUnlinkAggregationSourceFromStatisticResultEvent; //Field offset: 0x1B80
	private PlayFabRequestEvent<UnlinkLeaderboardFromStatisticRequest> OnProgressionUnlinkLeaderboardFromStatisticRequestEvent; //Field offset: 0x1B88
	private PlayFabResultEvent<EmptyResponse> OnProgressionUnlinkLeaderboardFromStatisticResultEvent; //Field offset: 0x1B90
	private PlayFabRequestEvent<UpdateLeaderboardDefinitionRequest> OnProgressionUpdateLeaderboardDefinitionRequestEvent; //Field offset: 0x1B98
	private PlayFabResultEvent<EmptyResponse> OnProgressionUpdateLeaderboardDefinitionResultEvent; //Field offset: 0x1BA0
	private PlayFabRequestEvent<UpdateLeaderboardEntriesRequest> OnProgressionUpdateLeaderboardEntriesRequestEvent; //Field offset: 0x1BA8
	private PlayFabResultEvent<EmptyResponse> OnProgressionUpdateLeaderboardEntriesResultEvent; //Field offset: 0x1BB0
	private PlayFabRequestEvent<UpdateStatisticDefinitionRequest> OnProgressionUpdateStatisticDefinitionRequestEvent; //Field offset: 0x1BB8
	private PlayFabResultEvent<EmptyResponse> OnProgressionUpdateStatisticDefinitionResultEvent; //Field offset: 0x1BC0
	private PlayFabRequestEvent<UpdateStatisticsRequest> OnProgressionUpdateStatisticsRequestEvent; //Field offset: 0x1BC8
	private PlayFabResultEvent<UpdateStatisticsResponse> OnProgressionUpdateStatisticsResultEvent; //Field offset: 0x1BD0
	private PlayFabErrorEvent OnGlobalErrorEvent; //Field offset: 0x1BD8

	public event PlayFabRequestEvent<AcceptTradeRequest> OnAcceptTradeRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<AcceptTradeResponse> OnAcceptTradeResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<AddFriendRequest> OnAddFriendRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<AddFriendResult> OnAddFriendResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<AddGenericIDRequest> OnAddGenericIDRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<AddGenericIDResult> OnAddGenericIDResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<ConfigurePSNEventStreamsRequest> OnAddonConfigurePSNEventStreamsRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<ConfigurePSNEventStreamsResponse> OnAddonConfigurePSNEventStreamsResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<CreateOrUpdateAppleRequest> OnAddonCreateOrUpdateAppleRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<CreateOrUpdateAppleResponse> OnAddonCreateOrUpdateAppleResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<CreateOrUpdateFacebookInstantGamesRequest> OnAddonCreateOrUpdateFacebookInstantGamesRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<CreateOrUpdateFacebookInstantGamesResponse> OnAddonCreateOrUpdateFacebookInstantGamesResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<CreateOrUpdateFacebookRequest> OnAddonCreateOrUpdateFacebookRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<CreateOrUpdateFacebookResponse> OnAddonCreateOrUpdateFacebookResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<CreateOrUpdateGoogleRequest> OnAddonCreateOrUpdateGoogleRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<CreateOrUpdateGoogleResponse> OnAddonCreateOrUpdateGoogleResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<CreateOrUpdateKongregateRequest> OnAddonCreateOrUpdateKongregateRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<CreateOrUpdateKongregateResponse> OnAddonCreateOrUpdateKongregateResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<CreateOrUpdateNintendoRequest> OnAddonCreateOrUpdateNintendoRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<CreateOrUpdateNintendoResponse> OnAddonCreateOrUpdateNintendoResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<CreateOrUpdatePSNRequest> OnAddonCreateOrUpdatePSNRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<CreateOrUpdatePSNResponse> OnAddonCreateOrUpdatePSNResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<CreateOrUpdateSteamRequest> OnAddonCreateOrUpdateSteamRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<CreateOrUpdateSteamResponse> OnAddonCreateOrUpdateSteamResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<CreateOrUpdateToxModRequest> OnAddonCreateOrUpdateToxModRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<CreateOrUpdateToxModResponse> OnAddonCreateOrUpdateToxModResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<CreateOrUpdateTwitchRequest> OnAddonCreateOrUpdateTwitchRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<CreateOrUpdateTwitchResponse> OnAddonCreateOrUpdateTwitchResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<DeleteAppleRequest> OnAddonDeleteAppleRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<DeleteAppleResponse> OnAddonDeleteAppleResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<DeleteFacebookInstantGamesRequest> OnAddonDeleteFacebookInstantGamesRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<DeleteFacebookInstantGamesResponse> OnAddonDeleteFacebookInstantGamesResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<DeleteFacebookRequest> OnAddonDeleteFacebookRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<DeleteFacebookResponse> OnAddonDeleteFacebookResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<DeleteGoogleRequest> OnAddonDeleteGoogleRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<DeleteGoogleResponse> OnAddonDeleteGoogleResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<DeleteKongregateRequest> OnAddonDeleteKongregateRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<DeleteKongregateResponse> OnAddonDeleteKongregateResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<DeleteNintendoRequest> OnAddonDeleteNintendoRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<DeleteNintendoResponse> OnAddonDeleteNintendoResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<DeletePSNRequest> OnAddonDeletePSNRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<DeletePSNResponse> OnAddonDeletePSNResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<DeleteSteamRequest> OnAddonDeleteSteamRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<DeleteSteamResponse> OnAddonDeleteSteamResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<DeleteToxModRequest> OnAddonDeleteToxModRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<DeleteToxModResponse> OnAddonDeleteToxModResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<DeleteTwitchRequest> OnAddonDeleteTwitchRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<DeleteTwitchResponse> OnAddonDeleteTwitchResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetAppleRequest> OnAddonGetAppleRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetAppleResponse> OnAddonGetAppleResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetFacebookInstantGamesRequest> OnAddonGetFacebookInstantGamesRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetFacebookInstantGamesResponse> OnAddonGetFacebookInstantGamesResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetFacebookRequest> OnAddonGetFacebookRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetFacebookResponse> OnAddonGetFacebookResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetGoogleRequest> OnAddonGetGoogleRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetGoogleResponse> OnAddonGetGoogleResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetKongregateRequest> OnAddonGetKongregateRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetKongregateResponse> OnAddonGetKongregateResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetNintendoRequest> OnAddonGetNintendoRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetNintendoResponse> OnAddonGetNintendoResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetPSNRequest> OnAddonGetPSNRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetPSNResponse> OnAddonGetPSNResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetSteamRequest> OnAddonGetSteamRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetSteamResponse> OnAddonGetSteamResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetToxModRequest> OnAddonGetToxModRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetToxModResponse> OnAddonGetToxModResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetTwitchRequest> OnAddonGetTwitchRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetTwitchResponse> OnAddonGetTwitchResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<AddOrUpdateContactEmailRequest> OnAddOrUpdateContactEmailRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<AddOrUpdateContactEmailResult> OnAddOrUpdateContactEmailResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<AddSharedGroupMembersRequest> OnAddSharedGroupMembersRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<AddSharedGroupMembersResult> OnAddSharedGroupMembersResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<AddUsernamePasswordRequest> OnAddUsernamePasswordRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<AddUsernamePasswordResult> OnAddUsernamePasswordResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<AddUserVirtualCurrencyRequest> OnAddUserVirtualCurrencyRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<ModifyUserVirtualCurrencyResult> OnAddUserVirtualCurrencyResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<AndroidDevicePushNotificationRegistrationRequest> OnAndroidDevicePushNotificationRegistrationRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<AndroidDevicePushNotificationRegistrationResult> OnAndroidDevicePushNotificationRegistrationResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<AttributeInstallRequest> OnAttributeInstallRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<AttributeInstallResult> OnAttributeInstallResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<AuthenticateCustomIdRequest> OnAuthenticationAuthenticateGameServerWithCustomIdRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<AuthenticateCustomIdResult> OnAuthenticationAuthenticateGameServerWithCustomIdResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<DeleteRequest> OnAuthenticationDeleteRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<EmptyResponse> OnAuthenticationDeleteResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetEntityTokenRequest> OnAuthenticationGetEntityTokenRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetEntityTokenResponse> OnAuthenticationGetEntityTokenResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<ValidateEntityTokenRequest> OnAuthenticationValidateEntityTokenRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<ValidateEntityTokenResponse> OnAuthenticationValidateEntityTokenResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<CancelTradeRequest> OnCancelTradeRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<CancelTradeResponse> OnCancelTradeResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<ExecuteEntityCloudScriptRequest> OnCloudScriptExecuteEntityCloudScriptRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<ExecuteCloudScriptResult> OnCloudScriptExecuteEntityCloudScriptResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<ExecuteFunctionRequest> OnCloudScriptExecuteFunctionRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<ExecuteFunctionResult> OnCloudScriptExecuteFunctionResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetFunctionRequest> OnCloudScriptGetFunctionRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetFunctionResult> OnCloudScriptGetFunctionResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<ListFunctionsRequest> OnCloudScriptListEventHubFunctionsRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<ListEventHubFunctionsResult> OnCloudScriptListEventHubFunctionsResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<ListFunctionsRequest> OnCloudScriptListFunctionsRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<ListFunctionsResult> OnCloudScriptListFunctionsResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<ListFunctionsRequest> OnCloudScriptListHttpFunctionsRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<ListHttpFunctionsResult> OnCloudScriptListHttpFunctionsResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<ListFunctionsRequest> OnCloudScriptListQueuedFunctionsRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<ListQueuedFunctionsResult> OnCloudScriptListQueuedFunctionsResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<PostFunctionResultForEntityTriggeredActionRequest> OnCloudScriptPostFunctionResultForEntityTriggeredActionRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<EmptyResult> OnCloudScriptPostFunctionResultForEntityTriggeredActionResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<PostFunctionResultForFunctionExecutionRequest> OnCloudScriptPostFunctionResultForFunctionExecutionRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<EmptyResult> OnCloudScriptPostFunctionResultForFunctionExecutionResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<PostFunctionResultForPlayerTriggeredActionRequest> OnCloudScriptPostFunctionResultForPlayerTriggeredActionRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<EmptyResult> OnCloudScriptPostFunctionResultForPlayerTriggeredActionResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<PostFunctionResultForScheduledTaskRequest> OnCloudScriptPostFunctionResultForScheduledTaskRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<EmptyResult> OnCloudScriptPostFunctionResultForScheduledTaskResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<RegisterEventHubFunctionRequest> OnCloudScriptRegisterEventHubFunctionRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<EmptyResult> OnCloudScriptRegisterEventHubFunctionResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<RegisterHttpFunctionRequest> OnCloudScriptRegisterHttpFunctionRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<EmptyResult> OnCloudScriptRegisterHttpFunctionResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<RegisterQueuedFunctionRequest> OnCloudScriptRegisterQueuedFunctionRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<EmptyResult> OnCloudScriptRegisterQueuedFunctionResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<UnregisterFunctionRequest> OnCloudScriptUnregisterFunctionRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<EmptyResult> OnCloudScriptUnregisterFunctionResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<ConfirmPurchaseRequest> OnConfirmPurchaseRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<ConfirmPurchaseResult> OnConfirmPurchaseResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<ConsumeItemRequest> OnConsumeItemRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<ConsumeItemResult> OnConsumeItemResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<ConsumeMicrosoftStoreEntitlementsRequest> OnConsumeMicrosoftStoreEntitlementsRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<ConsumeMicrosoftStoreEntitlementsResponse> OnConsumeMicrosoftStoreEntitlementsResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<ConsumePS5EntitlementsRequest> OnConsumePS5EntitlementsRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<ConsumePS5EntitlementsResult> OnConsumePS5EntitlementsResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<ConsumePSNEntitlementsRequest> OnConsumePSNEntitlementsRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<ConsumePSNEntitlementsResult> OnConsumePSNEntitlementsResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<ConsumeXboxEntitlementsRequest> OnConsumeXboxEntitlementsRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<ConsumeXboxEntitlementsResult> OnConsumeXboxEntitlementsResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<CreateSharedGroupRequest> OnCreateSharedGroupRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<CreateSharedGroupResult> OnCreateSharedGroupResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<AbortFileUploadsRequest> OnDataAbortFileUploadsRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<AbortFileUploadsResponse> OnDataAbortFileUploadsResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<DeleteFilesRequest> OnDataDeleteFilesRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<DeleteFilesResponse> OnDataDeleteFilesResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<FinalizeFileUploadsRequest> OnDataFinalizeFileUploadsRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<FinalizeFileUploadsResponse> OnDataFinalizeFileUploadsResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetFilesRequest> OnDataGetFilesRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetFilesResponse> OnDataGetFilesResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetObjectsRequest> OnDataGetObjectsRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetObjectsResponse> OnDataGetObjectsResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<InitiateFileUploadsRequest> OnDataInitiateFileUploadsRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<InitiateFileUploadsResponse> OnDataInitiateFileUploadsResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<SetObjectsRequest> OnDataSetObjectsRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<SetObjectsResponse> OnDataSetObjectsResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<DeletePlayerCustomPropertiesRequest> OnDeletePlayerCustomPropertiesRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<DeletePlayerCustomPropertiesResult> OnDeletePlayerCustomPropertiesResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<AddInventoryItemsRequest> OnEconomyAddInventoryItemsRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<AddInventoryItemsResponse> OnEconomyAddInventoryItemsResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<CreateDraftItemRequest> OnEconomyCreateDraftItemRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<CreateDraftItemResponse> OnEconomyCreateDraftItemResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<CreateUploadUrlsRequest> OnEconomyCreateUploadUrlsRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<CreateUploadUrlsResponse> OnEconomyCreateUploadUrlsResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<DeleteEntityItemReviewsRequest> OnEconomyDeleteEntityItemReviewsRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<DeleteEntityItemReviewsResponse> OnEconomyDeleteEntityItemReviewsResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<DeleteInventoryCollectionRequest> OnEconomyDeleteInventoryCollectionRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<DeleteInventoryCollectionResponse> OnEconomyDeleteInventoryCollectionResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<DeleteInventoryItemsRequest> OnEconomyDeleteInventoryItemsRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<DeleteInventoryItemsResponse> OnEconomyDeleteInventoryItemsResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<DeleteItemRequest> OnEconomyDeleteItemRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<DeleteItemResponse> OnEconomyDeleteItemResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<ExecuteInventoryOperationsRequest> OnEconomyExecuteInventoryOperationsRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<ExecuteInventoryOperationsResponse> OnEconomyExecuteInventoryOperationsResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<ExecuteTransferOperationsRequest> OnEconomyExecuteTransferOperationsRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<ExecuteTransferOperationsResponse> OnEconomyExecuteTransferOperationsResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetCatalogConfigRequest> OnEconomyGetCatalogConfigRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetCatalogConfigResponse> OnEconomyGetCatalogConfigResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetDraftItemRequest> OnEconomyGetDraftItemRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetDraftItemResponse> OnEconomyGetDraftItemResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetDraftItemsRequest> OnEconomyGetDraftItemsRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetDraftItemsResponse> OnEconomyGetDraftItemsResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetEntityDraftItemsRequest> OnEconomyGetEntityDraftItemsRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetEntityDraftItemsResponse> OnEconomyGetEntityDraftItemsResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetEntityItemReviewRequest> OnEconomyGetEntityItemReviewRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetEntityItemReviewResponse> OnEconomyGetEntityItemReviewResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetInventoryCollectionIdsRequest> OnEconomyGetInventoryCollectionIdsRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetInventoryCollectionIdsResponse> OnEconomyGetInventoryCollectionIdsResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetInventoryItemsRequest> OnEconomyGetInventoryItemsRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetInventoryItemsResponse> OnEconomyGetInventoryItemsResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetInventoryOperationStatusRequest> OnEconomyGetInventoryOperationStatusRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetInventoryOperationStatusResponse> OnEconomyGetInventoryOperationStatusResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetItemContainersRequest> OnEconomyGetItemContainersRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetItemContainersResponse> OnEconomyGetItemContainersResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetItemModerationStateRequest> OnEconomyGetItemModerationStateRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetItemModerationStateResponse> OnEconomyGetItemModerationStateResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetItemPublishStatusRequest> OnEconomyGetItemPublishStatusRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetItemPublishStatusResponse> OnEconomyGetItemPublishStatusResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetItemRequest> OnEconomyGetItemRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetItemResponse> OnEconomyGetItemResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetItemReviewsRequest> OnEconomyGetItemReviewsRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetItemReviewsResponse> OnEconomyGetItemReviewsResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetItemReviewSummaryRequest> OnEconomyGetItemReviewSummaryRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetItemReviewSummaryResponse> OnEconomyGetItemReviewSummaryResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetItemsRequest> OnEconomyGetItemsRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetItemsResponse> OnEconomyGetItemsResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetTransactionHistoryRequest> OnEconomyGetTransactionHistoryRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetTransactionHistoryResponse> OnEconomyGetTransactionHistoryResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<PublishDraftItemRequest> OnEconomyPublishDraftItemRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<PublishDraftItemResponse> OnEconomyPublishDraftItemResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<PurchaseInventoryItemsRequest> OnEconomyPurchaseInventoryItemsRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<PurchaseInventoryItemsResponse> OnEconomyPurchaseInventoryItemsResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<RedeemAppleAppStoreInventoryItemsRequest> OnEconomyRedeemAppleAppStoreInventoryItemsRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<RedeemAppleAppStoreInventoryItemsResponse> OnEconomyRedeemAppleAppStoreInventoryItemsResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<RedeemAppleAppStoreWithJwsInventoryItemsRequest> OnEconomyRedeemAppleAppStoreWithJwsInventoryItemsRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<RedeemAppleAppStoreWithJwsInventoryItemsResponse> OnEconomyRedeemAppleAppStoreWithJwsInventoryItemsResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<RedeemGooglePlayInventoryItemsRequest> OnEconomyRedeemGooglePlayInventoryItemsRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<RedeemGooglePlayInventoryItemsResponse> OnEconomyRedeemGooglePlayInventoryItemsResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<RedeemMicrosoftStoreInventoryItemsRequest> OnEconomyRedeemMicrosoftStoreInventoryItemsRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<RedeemMicrosoftStoreInventoryItemsResponse> OnEconomyRedeemMicrosoftStoreInventoryItemsResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<RedeemNintendoEShopInventoryItemsRequest> OnEconomyRedeemNintendoEShopInventoryItemsRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<RedeemNintendoEShopInventoryItemsResponse> OnEconomyRedeemNintendoEShopInventoryItemsResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<RedeemPlayStationStoreInventoryItemsRequest> OnEconomyRedeemPlayStationStoreInventoryItemsRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<RedeemPlayStationStoreInventoryItemsResponse> OnEconomyRedeemPlayStationStoreInventoryItemsResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<RedeemSteamInventoryItemsRequest> OnEconomyRedeemSteamInventoryItemsRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<RedeemSteamInventoryItemsResponse> OnEconomyRedeemSteamInventoryItemsResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<ReportItemRequest> OnEconomyReportItemRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<ReportItemResponse> OnEconomyReportItemResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<ReportItemReviewRequest> OnEconomyReportItemReviewRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<ReportItemReviewResponse> OnEconomyReportItemReviewResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<ReviewItemRequest> OnEconomyReviewItemRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<ReviewItemResponse> OnEconomyReviewItemResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<SearchItemsRequest> OnEconomySearchItemsRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<SearchItemsResponse> OnEconomySearchItemsResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<SetItemModerationStateRequest> OnEconomySetItemModerationStateRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<SetItemModerationStateResponse> OnEconomySetItemModerationStateResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<SubmitItemReviewVoteRequest> OnEconomySubmitItemReviewVoteRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<SubmitItemReviewVoteResponse> OnEconomySubmitItemReviewVoteResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<SubtractInventoryItemsRequest> OnEconomySubtractInventoryItemsRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<SubtractInventoryItemsResponse> OnEconomySubtractInventoryItemsResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<TakedownItemReviewsRequest> OnEconomyTakedownItemReviewsRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<TakedownItemReviewsResponse> OnEconomyTakedownItemReviewsResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<TransferInventoryItemsRequest> OnEconomyTransferInventoryItemsRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<TransferInventoryItemsResponse> OnEconomyTransferInventoryItemsResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<UpdateCatalogConfigRequest> OnEconomyUpdateCatalogConfigRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<UpdateCatalogConfigResponse> OnEconomyUpdateCatalogConfigResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<UpdateDraftItemRequest> OnEconomyUpdateDraftItemRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<UpdateDraftItemResponse> OnEconomyUpdateDraftItemResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<UpdateInventoryItemsRequest> OnEconomyUpdateInventoryItemsRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<UpdateInventoryItemsResponse> OnEconomyUpdateInventoryItemsResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<CreateTelemetryKeyRequest> OnEventsCreateTelemetryKeyRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<CreateTelemetryKeyResponse> OnEventsCreateTelemetryKeyResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<DeleteDataConnectionRequest> OnEventsDeleteDataConnectionRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<DeleteDataConnectionResponse> OnEventsDeleteDataConnectionResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<DeleteTelemetryKeyRequest> OnEventsDeleteTelemetryKeyRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<DeleteTelemetryKeyResponse> OnEventsDeleteTelemetryKeyResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetDataConnectionRequest> OnEventsGetDataConnectionRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetDataConnectionResponse> OnEventsGetDataConnectionResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetTelemetryKeyRequest> OnEventsGetTelemetryKeyRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetTelemetryKeyResponse> OnEventsGetTelemetryKeyResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<ListDataConnectionsRequest> OnEventsListDataConnectionsRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<ListDataConnectionsResponse> OnEventsListDataConnectionsResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<ListTelemetryKeysRequest> OnEventsListTelemetryKeysRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<ListTelemetryKeysResponse> OnEventsListTelemetryKeysResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<SetDataConnectionActiveRequest> OnEventsSetDataConnectionActiveRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<SetDataConnectionActiveResponse> OnEventsSetDataConnectionActiveResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<SetDataConnectionRequest> OnEventsSetDataConnectionRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<SetDataConnectionResponse> OnEventsSetDataConnectionResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<SetTelemetryKeyActiveRequest> OnEventsSetTelemetryKeyActiveRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<SetTelemetryKeyActiveResponse> OnEventsSetTelemetryKeyActiveResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<WriteEventsRequest> OnEventsWriteEventsRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<WriteEventsResponse> OnEventsWriteEventsResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<WriteEventsRequest> OnEventsWriteTelemetryEventsRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<WriteEventsResponse> OnEventsWriteTelemetryEventsResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<ExecuteCloudScriptRequest> OnExecuteCloudScriptRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<ExecuteCloudScriptResult> OnExecuteCloudScriptResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<CreateExclusionGroupRequest> OnExperimentationCreateExclusionGroupRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<CreateExclusionGroupResult> OnExperimentationCreateExclusionGroupResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<CreateExperimentRequest> OnExperimentationCreateExperimentRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<CreateExperimentResult> OnExperimentationCreateExperimentResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<DeleteExclusionGroupRequest> OnExperimentationDeleteExclusionGroupRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<EmptyResponse> OnExperimentationDeleteExclusionGroupResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<DeleteExperimentRequest> OnExperimentationDeleteExperimentRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<EmptyResponse> OnExperimentationDeleteExperimentResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetExclusionGroupsRequest> OnExperimentationGetExclusionGroupsRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetExclusionGroupsResult> OnExperimentationGetExclusionGroupsResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetExclusionGroupTrafficRequest> OnExperimentationGetExclusionGroupTrafficRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetExclusionGroupTrafficResult> OnExperimentationGetExclusionGroupTrafficResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetExperimentsRequest> OnExperimentationGetExperimentsRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetExperimentsResult> OnExperimentationGetExperimentsResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetLatestScorecardRequest> OnExperimentationGetLatestScorecardRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetLatestScorecardResult> OnExperimentationGetLatestScorecardResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetTreatmentAssignmentRequest> OnExperimentationGetTreatmentAssignmentRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetTreatmentAssignmentResult> OnExperimentationGetTreatmentAssignmentResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<StartExperimentRequest> OnExperimentationStartExperimentRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<EmptyResponse> OnExperimentationStartExperimentResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<StopExperimentRequest> OnExperimentationStopExperimentRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<EmptyResponse> OnExperimentationStopExperimentResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<UpdateExclusionGroupRequest> OnExperimentationUpdateExclusionGroupRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<EmptyResponse> OnExperimentationUpdateExclusionGroupResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<UpdateExperimentRequest> OnExperimentationUpdateExperimentRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<EmptyResponse> OnExperimentationUpdateExperimentResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetAccountInfoRequest> OnGetAccountInfoRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetAccountInfoResult> OnGetAccountInfoResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetAdPlacementsRequest> OnGetAdPlacementsRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetAdPlacementsResult> OnGetAdPlacementsResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<ListUsersCharactersRequest> OnGetAllUsersCharactersRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<ListUsersCharactersResult> OnGetAllUsersCharactersResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetCatalogItemsRequest> OnGetCatalogItemsRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetCatalogItemsResult> OnGetCatalogItemsResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetCharacterDataRequest> OnGetCharacterDataRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetCharacterDataResult> OnGetCharacterDataResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetCharacterInventoryRequest> OnGetCharacterInventoryRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetCharacterInventoryResult> OnGetCharacterInventoryResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetCharacterLeaderboardRequest> OnGetCharacterLeaderboardRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetCharacterLeaderboardResult> OnGetCharacterLeaderboardResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetCharacterDataRequest> OnGetCharacterReadOnlyDataRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetCharacterDataResult> OnGetCharacterReadOnlyDataResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetCharacterStatisticsRequest> OnGetCharacterStatisticsRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetCharacterStatisticsResult> OnGetCharacterStatisticsResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetContentDownloadUrlRequest> OnGetContentDownloadUrlRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetContentDownloadUrlResult> OnGetContentDownloadUrlResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetFriendLeaderboardAroundPlayerRequest> OnGetFriendLeaderboardAroundPlayerRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetFriendLeaderboardAroundPlayerResult> OnGetFriendLeaderboardAroundPlayerResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetFriendLeaderboardRequest> OnGetFriendLeaderboardRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetLeaderboardResult> OnGetFriendLeaderboardResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetFriendsListRequest> OnGetFriendsListRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetFriendsListResult> OnGetFriendsListResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetLeaderboardAroundCharacterRequest> OnGetLeaderboardAroundCharacterRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetLeaderboardAroundCharacterResult> OnGetLeaderboardAroundCharacterResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetLeaderboardAroundPlayerRequest> OnGetLeaderboardAroundPlayerRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetLeaderboardAroundPlayerResult> OnGetLeaderboardAroundPlayerResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetLeaderboardForUsersCharactersRequest> OnGetLeaderboardForUserCharactersRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetLeaderboardForUsersCharactersResult> OnGetLeaderboardForUserCharactersResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetLeaderboardRequest> OnGetLeaderboardRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetLeaderboardResult> OnGetLeaderboardResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetPaymentTokenRequest> OnGetPaymentTokenRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetPaymentTokenResult> OnGetPaymentTokenResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetPhotonAuthenticationTokenRequest> OnGetPhotonAuthenticationTokenRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetPhotonAuthenticationTokenResult> OnGetPhotonAuthenticationTokenResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetPlayerCombinedInfoRequest> OnGetPlayerCombinedInfoRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetPlayerCombinedInfoResult> OnGetPlayerCombinedInfoResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetPlayerCustomPropertyRequest> OnGetPlayerCustomPropertyRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetPlayerCustomPropertyResult> OnGetPlayerCustomPropertyResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetPlayerProfileRequest> OnGetPlayerProfileRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetPlayerProfileResult> OnGetPlayerProfileResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetPlayerSegmentsRequest> OnGetPlayerSegmentsRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetPlayerSegmentsResult> OnGetPlayerSegmentsResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetPlayerStatisticsRequest> OnGetPlayerStatisticsRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetPlayerStatisticsResult> OnGetPlayerStatisticsResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetPlayerStatisticVersionsRequest> OnGetPlayerStatisticVersionsRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetPlayerStatisticVersionsResult> OnGetPlayerStatisticVersionsResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetPlayerTagsRequest> OnGetPlayerTagsRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetPlayerTagsResult> OnGetPlayerTagsResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetPlayerTradesRequest> OnGetPlayerTradesRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetPlayerTradesResponse> OnGetPlayerTradesResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetPlayFabIDsFromBattleNetAccountIdsRequest> OnGetPlayFabIDsFromBattleNetAccountIdsRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetPlayFabIDsFromBattleNetAccountIdsResult> OnGetPlayFabIDsFromBattleNetAccountIdsResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetPlayFabIDsFromFacebookIDsRequest> OnGetPlayFabIDsFromFacebookIDsRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetPlayFabIDsFromFacebookIDsResult> OnGetPlayFabIDsFromFacebookIDsResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetPlayFabIDsFromFacebookInstantGamesIdsRequest> OnGetPlayFabIDsFromFacebookInstantGamesIdsRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetPlayFabIDsFromFacebookInstantGamesIdsResult> OnGetPlayFabIDsFromFacebookInstantGamesIdsResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetPlayFabIDsFromGameCenterIDsRequest> OnGetPlayFabIDsFromGameCenterIDsRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetPlayFabIDsFromGameCenterIDsResult> OnGetPlayFabIDsFromGameCenterIDsResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetPlayFabIDsFromGenericIDsRequest> OnGetPlayFabIDsFromGenericIDsRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetPlayFabIDsFromGenericIDsResult> OnGetPlayFabIDsFromGenericIDsResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetPlayFabIDsFromGoogleIDsRequest> OnGetPlayFabIDsFromGoogleIDsRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetPlayFabIDsFromGoogleIDsResult> OnGetPlayFabIDsFromGoogleIDsResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetPlayFabIDsFromGooglePlayGamesPlayerIDsRequest> OnGetPlayFabIDsFromGooglePlayGamesPlayerIDsRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetPlayFabIDsFromGooglePlayGamesPlayerIDsResult> OnGetPlayFabIDsFromGooglePlayGamesPlayerIDsResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetPlayFabIDsFromKongregateIDsRequest> OnGetPlayFabIDsFromKongregateIDsRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetPlayFabIDsFromKongregateIDsResult> OnGetPlayFabIDsFromKongregateIDsResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetPlayFabIDsFromNintendoServiceAccountIdsRequest> OnGetPlayFabIDsFromNintendoServiceAccountIdsRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetPlayFabIDsFromNintendoServiceAccountIdsResult> OnGetPlayFabIDsFromNintendoServiceAccountIdsResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetPlayFabIDsFromNintendoSwitchDeviceIdsRequest> OnGetPlayFabIDsFromNintendoSwitchDeviceIdsRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetPlayFabIDsFromNintendoSwitchDeviceIdsResult> OnGetPlayFabIDsFromNintendoSwitchDeviceIdsResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetPlayFabIDsFromOpenIdsRequest> OnGetPlayFabIDsFromOpenIdSubjectIdentifiersRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetPlayFabIDsFromOpenIdsResult> OnGetPlayFabIDsFromOpenIdSubjectIdentifiersResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetPlayFabIDsFromPSNAccountIDsRequest> OnGetPlayFabIDsFromPSNAccountIDsRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetPlayFabIDsFromPSNAccountIDsResult> OnGetPlayFabIDsFromPSNAccountIDsResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetPlayFabIDsFromPSNOnlineIDsRequest> OnGetPlayFabIDsFromPSNOnlineIDsRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetPlayFabIDsFromPSNOnlineIDsResult> OnGetPlayFabIDsFromPSNOnlineIDsResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetPlayFabIDsFromSteamIDsRequest> OnGetPlayFabIDsFromSteamIDsRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetPlayFabIDsFromSteamIDsResult> OnGetPlayFabIDsFromSteamIDsResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetPlayFabIDsFromSteamNamesRequest> OnGetPlayFabIDsFromSteamNamesRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetPlayFabIDsFromSteamNamesResult> OnGetPlayFabIDsFromSteamNamesResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetPlayFabIDsFromTwitchIDsRequest> OnGetPlayFabIDsFromTwitchIDsRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetPlayFabIDsFromTwitchIDsResult> OnGetPlayFabIDsFromTwitchIDsResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetPlayFabIDsFromXboxLiveIDsRequest> OnGetPlayFabIDsFromXboxLiveIDsRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetPlayFabIDsFromXboxLiveIDsResult> OnGetPlayFabIDsFromXboxLiveIDsResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetPublisherDataRequest> OnGetPublisherDataRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetPublisherDataResult> OnGetPublisherDataResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetPurchaseRequest> OnGetPurchaseRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetPurchaseResult> OnGetPurchaseResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetSharedGroupDataRequest> OnGetSharedGroupDataRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetSharedGroupDataResult> OnGetSharedGroupDataResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetStoreItemsRequest> OnGetStoreItemsRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetStoreItemsResult> OnGetStoreItemsResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetTimeRequest> OnGetTimeRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetTimeResult> OnGetTimeResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetTitleDataRequest> OnGetTitleDataRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetTitleDataResult> OnGetTitleDataResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetTitleNewsRequest> OnGetTitleNewsRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetTitleNewsResult> OnGetTitleNewsResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetTitlePublicKeyRequest> OnGetTitlePublicKeyRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetTitlePublicKeyResult> OnGetTitlePublicKeyResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetTradeStatusRequest> OnGetTradeStatusRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetTradeStatusResponse> OnGetTradeStatusResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetUserDataRequest> OnGetUserDataRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetUserDataResult> OnGetUserDataResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetUserInventoryRequest> OnGetUserInventoryRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetUserInventoryResult> OnGetUserInventoryResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetUserDataRequest> OnGetUserPublisherDataRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetUserDataResult> OnGetUserPublisherDataResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetUserDataRequest> OnGetUserPublisherReadOnlyDataRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetUserDataResult> OnGetUserPublisherReadOnlyDataResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetUserDataRequest> OnGetUserReadOnlyDataRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GetUserDataResult> OnGetUserReadOnlyDataResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabErrorEvent OnGlobalErrorEvent
	{
		 add { } //Length: 160
		 remove { } //Length: 160
	}

	public event PlayFabRequestEvent<GrantCharacterToUserRequest> OnGrantCharacterToUserRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<GrantCharacterToUserResult> OnGrantCharacterToUserResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<AcceptGroupApplicationRequest> OnGroupsAcceptGroupApplicationRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<EmptyResponse> OnGroupsAcceptGroupApplicationResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<AcceptGroupInvitationRequest> OnGroupsAcceptGroupInvitationRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<EmptyResponse> OnGroupsAcceptGroupInvitationResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<AddMembersRequest> OnGroupsAddMembersRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<EmptyResponse> OnGroupsAddMembersResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<ApplyToGroupRequest> OnGroupsApplyToGroupRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<ApplyToGroupResponse> OnGroupsApplyToGroupResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<BlockEntityRequest> OnGroupsBlockEntityRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<EmptyResponse> OnGroupsBlockEntityResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<ChangeMemberRoleRequest> OnGroupsChangeMemberRoleRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<EmptyResponse> OnGroupsChangeMemberRoleResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<CreateGroupRequest> OnGroupsCreateGroupRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<CreateGroupResponse> OnGroupsCreateGroupResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<CreateGroupRoleRequest> OnGroupsCreateRoleRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<CreateGroupRoleResponse> OnGroupsCreateRoleResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<DeleteGroupRequest> OnGroupsDeleteGroupRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<EmptyResponse> OnGroupsDeleteGroupResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<DeleteRoleRequest> OnGroupsDeleteRoleRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<EmptyResponse> OnGroupsDeleteRoleResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetGroupRequest> OnGroupsGetGroupRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetGroupResponse> OnGroupsGetGroupResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<InviteToGroupRequest> OnGroupsInviteToGroupRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<InviteToGroupResponse> OnGroupsInviteToGroupResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<IsMemberRequest> OnGroupsIsMemberRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<IsMemberResponse> OnGroupsIsMemberResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<ListGroupApplicationsRequest> OnGroupsListGroupApplicationsRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<ListGroupApplicationsResponse> OnGroupsListGroupApplicationsResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<ListGroupBlocksRequest> OnGroupsListGroupBlocksRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<ListGroupBlocksResponse> OnGroupsListGroupBlocksResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<ListGroupInvitationsRequest> OnGroupsListGroupInvitationsRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<ListGroupInvitationsResponse> OnGroupsListGroupInvitationsResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<ListGroupMembersRequest> OnGroupsListGroupMembersRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<ListGroupMembersResponse> OnGroupsListGroupMembersResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<ListMembershipOpportunitiesRequest> OnGroupsListMembershipOpportunitiesRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<ListMembershipOpportunitiesResponse> OnGroupsListMembershipOpportunitiesResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<ListMembershipRequest> OnGroupsListMembershipRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<ListMembershipResponse> OnGroupsListMembershipResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<RemoveGroupApplicationRequest> OnGroupsRemoveGroupApplicationRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<EmptyResponse> OnGroupsRemoveGroupApplicationResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<RemoveGroupInvitationRequest> OnGroupsRemoveGroupInvitationRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<EmptyResponse> OnGroupsRemoveGroupInvitationResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<RemoveMembersRequest> OnGroupsRemoveMembersRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<EmptyResponse> OnGroupsRemoveMembersResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<UnblockEntityRequest> OnGroupsUnblockEntityRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<EmptyResponse> OnGroupsUnblockEntityResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<UpdateGroupRequest> OnGroupsUpdateGroupRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<UpdateGroupResponse> OnGroupsUpdateGroupResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<UpdateGroupRoleRequest> OnGroupsUpdateRoleRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<UpdateGroupRoleResponse> OnGroupsUpdateRoleResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<InsightsEmptyRequest> OnInsightsGetDetailsRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<InsightsGetDetailsResponse> OnInsightsGetDetailsResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<InsightsEmptyRequest> OnInsightsGetLimitsRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<InsightsGetLimitsResponse> OnInsightsGetLimitsResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<InsightsGetOperationStatusRequest> OnInsightsGetOperationStatusRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<InsightsGetOperationStatusResponse> OnInsightsGetOperationStatusResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<InsightsGetPendingOperationsRequest> OnInsightsGetPendingOperationsRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<InsightsGetPendingOperationsResponse> OnInsightsGetPendingOperationsResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<InsightsSetPerformanceRequest> OnInsightsSetPerformanceRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<InsightsOperationResponse> OnInsightsSetPerformanceResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<InsightsSetStorageRetentionRequest> OnInsightsSetStorageRetentionRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<InsightsOperationResponse> OnInsightsSetStorageRetentionResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<LinkAndroidDeviceIDRequest> OnLinkAndroidDeviceIDRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<LinkAndroidDeviceIDResult> OnLinkAndroidDeviceIDResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<LinkAppleRequest> OnLinkAppleRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<EmptyResult> OnLinkAppleResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<LinkBattleNetAccountRequest> OnLinkBattleNetAccountRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<EmptyResponse> OnLinkBattleNetAccountResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<LinkCustomIDRequest> OnLinkCustomIDRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<LinkCustomIDResult> OnLinkCustomIDResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<LinkFacebookAccountRequest> OnLinkFacebookAccountRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<LinkFacebookAccountResult> OnLinkFacebookAccountResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<LinkFacebookInstantGamesIdRequest> OnLinkFacebookInstantGamesIdRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<LinkFacebookInstantGamesIdResult> OnLinkFacebookInstantGamesIdResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<LinkGameCenterAccountRequest> OnLinkGameCenterAccountRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<LinkGameCenterAccountResult> OnLinkGameCenterAccountResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<LinkGoogleAccountRequest> OnLinkGoogleAccountRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<LinkGoogleAccountResult> OnLinkGoogleAccountResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<LinkGooglePlayGamesServicesAccountRequest> OnLinkGooglePlayGamesServicesAccountRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<LinkGooglePlayGamesServicesAccountResult> OnLinkGooglePlayGamesServicesAccountResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<LinkIOSDeviceIDRequest> OnLinkIOSDeviceIDRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<LinkIOSDeviceIDResult> OnLinkIOSDeviceIDResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<LinkKongregateAccountRequest> OnLinkKongregateRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<LinkKongregateAccountResult> OnLinkKongregateResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<LinkNintendoServiceAccountRequest> OnLinkNintendoServiceAccountRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<EmptyResult> OnLinkNintendoServiceAccountResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<LinkNintendoSwitchDeviceIdRequest> OnLinkNintendoSwitchDeviceIdRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<LinkNintendoSwitchDeviceIdResult> OnLinkNintendoSwitchDeviceIdResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<LinkOpenIdConnectRequest> OnLinkOpenIdConnectRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<EmptyResult> OnLinkOpenIdConnectResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<LinkPSNAccountRequest> OnLinkPSNAccountRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<LinkPSNAccountResult> OnLinkPSNAccountResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<LinkSteamAccountRequest> OnLinkSteamAccountRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<LinkSteamAccountResult> OnLinkSteamAccountResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<LinkTwitchAccountRequest> OnLinkTwitchRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<LinkTwitchAccountResult> OnLinkTwitchResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<LinkXboxAccountRequest> OnLinkXboxAccountRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<LinkXboxAccountResult> OnLinkXboxAccountResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<ListPlayerCustomPropertiesRequest> OnListPlayerCustomPropertiesRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<ListPlayerCustomPropertiesResult> OnListPlayerCustomPropertiesResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetLanguageListRequest> OnLocalizationGetLanguageListRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetLanguageListResponse> OnLocalizationGetLanguageListResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<LoginResult> OnLoginResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<LoginWithAndroidDeviceIDRequest> OnLoginWithAndroidDeviceIDRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<LoginWithAppleRequest> OnLoginWithAppleRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<LoginWithBattleNetRequest> OnLoginWithBattleNetRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<LoginWithCustomIDRequest> OnLoginWithCustomIDRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<LoginWithEmailAddressRequest> OnLoginWithEmailAddressRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<LoginWithFacebookInstantGamesIdRequest> OnLoginWithFacebookInstantGamesIdRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<LoginWithFacebookRequest> OnLoginWithFacebookRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<LoginWithGameCenterRequest> OnLoginWithGameCenterRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<LoginWithGoogleAccountRequest> OnLoginWithGoogleAccountRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<LoginWithGooglePlayGamesServicesRequest> OnLoginWithGooglePlayGamesServicesRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<LoginWithIOSDeviceIDRequest> OnLoginWithIOSDeviceIDRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<LoginWithKongregateRequest> OnLoginWithKongregateRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<LoginWithNintendoServiceAccountRequest> OnLoginWithNintendoServiceAccountRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<LoginWithNintendoSwitchDeviceIdRequest> OnLoginWithNintendoSwitchDeviceIdRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<LoginWithOpenIdConnectRequest> OnLoginWithOpenIdConnectRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<LoginWithPlayFabRequest> OnLoginWithPlayFabRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<LoginWithPSNRequest> OnLoginWithPSNRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<LoginWithSteamRequest> OnLoginWithSteamRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<LoginWithTwitchRequest> OnLoginWithTwitchRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<LoginWithXboxRequest> OnLoginWithXboxRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<CancelAllMatchmakingTicketsForPlayerRequest> OnMultiplayerCancelAllMatchmakingTicketsForPlayerRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<CancelAllMatchmakingTicketsForPlayerResult> OnMultiplayerCancelAllMatchmakingTicketsForPlayerResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<CancelAllServerBackfillTicketsForPlayerRequest> OnMultiplayerCancelAllServerBackfillTicketsForPlayerRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<CancelAllServerBackfillTicketsForPlayerResult> OnMultiplayerCancelAllServerBackfillTicketsForPlayerResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<CancelMatchmakingTicketRequest> OnMultiplayerCancelMatchmakingTicketRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<CancelMatchmakingTicketResult> OnMultiplayerCancelMatchmakingTicketResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<CancelServerBackfillTicketRequest> OnMultiplayerCancelServerBackfillTicketRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<CancelServerBackfillTicketResult> OnMultiplayerCancelServerBackfillTicketResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<CreateBuildAliasRequest> OnMultiplayerCreateBuildAliasRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<BuildAliasDetailsResponse> OnMultiplayerCreateBuildAliasResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<CreateBuildWithCustomContainerRequest> OnMultiplayerCreateBuildWithCustomContainerRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<CreateBuildWithCustomContainerResponse> OnMultiplayerCreateBuildWithCustomContainerResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<CreateBuildWithManagedContainerRequest> OnMultiplayerCreateBuildWithManagedContainerRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<CreateBuildWithManagedContainerResponse> OnMultiplayerCreateBuildWithManagedContainerResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<CreateBuildWithProcessBasedServerRequest> OnMultiplayerCreateBuildWithProcessBasedServerRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<CreateBuildWithProcessBasedServerResponse> OnMultiplayerCreateBuildWithProcessBasedServerResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<CreateLobbyRequest> OnMultiplayerCreateLobbyRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<CreateLobbyResult> OnMultiplayerCreateLobbyResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<CreateMatchmakingTicketRequest> OnMultiplayerCreateMatchmakingTicketRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<CreateMatchmakingTicketResult> OnMultiplayerCreateMatchmakingTicketResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<CreateRemoteUserRequest> OnMultiplayerCreateRemoteUserRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<CreateRemoteUserResponse> OnMultiplayerCreateRemoteUserResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<CreateServerBackfillTicketRequest> OnMultiplayerCreateServerBackfillTicketRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<CreateServerBackfillTicketResult> OnMultiplayerCreateServerBackfillTicketResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<CreateServerMatchmakingTicketRequest> OnMultiplayerCreateServerMatchmakingTicketRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<CreateMatchmakingTicketResult> OnMultiplayerCreateServerMatchmakingTicketResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<CreateTitleMultiplayerServersQuotaChangeRequest> OnMultiplayerCreateTitleMultiplayerServersQuotaChangeRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<CreateTitleMultiplayerServersQuotaChangeResponse> OnMultiplayerCreateTitleMultiplayerServersQuotaChangeResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<DeleteAssetRequest> OnMultiplayerDeleteAssetRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<EmptyResponse> OnMultiplayerDeleteAssetResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<DeleteBuildAliasRequest> OnMultiplayerDeleteBuildAliasRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<EmptyResponse> OnMultiplayerDeleteBuildAliasResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<DeleteBuildRegionRequest> OnMultiplayerDeleteBuildRegionRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<EmptyResponse> OnMultiplayerDeleteBuildRegionResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<DeleteBuildRequest> OnMultiplayerDeleteBuildRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<EmptyResponse> OnMultiplayerDeleteBuildResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<DeleteCertificateRequest> OnMultiplayerDeleteCertificateRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<EmptyResponse> OnMultiplayerDeleteCertificateResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<DeleteContainerImageRequest> OnMultiplayerDeleteContainerImageRepositoryRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<EmptyResponse> OnMultiplayerDeleteContainerImageRepositoryResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<DeleteLobbyRequest> OnMultiplayerDeleteLobbyRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<LobbyEmptyResult> OnMultiplayerDeleteLobbyResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<DeleteRemoteUserRequest> OnMultiplayerDeleteRemoteUserRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<EmptyResponse> OnMultiplayerDeleteRemoteUserResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<DeleteSecretRequest> OnMultiplayerDeleteSecretRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<EmptyResponse> OnMultiplayerDeleteSecretResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<EnableMultiplayerServersForTitleRequest> OnMultiplayerEnableMultiplayerServersForTitleRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<EnableMultiplayerServersForTitleResponse> OnMultiplayerEnableMultiplayerServersForTitleResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<FindFriendLobbiesRequest> OnMultiplayerFindFriendLobbiesRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<FindFriendLobbiesResult> OnMultiplayerFindFriendLobbiesResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<FindLobbiesRequest> OnMultiplayerFindLobbiesRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<FindLobbiesResult> OnMultiplayerFindLobbiesResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetAssetDownloadUrlRequest> OnMultiplayerGetAssetDownloadUrlRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetAssetDownloadUrlResponse> OnMultiplayerGetAssetDownloadUrlResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetAssetUploadUrlRequest> OnMultiplayerGetAssetUploadUrlRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetAssetUploadUrlResponse> OnMultiplayerGetAssetUploadUrlResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetBuildAliasRequest> OnMultiplayerGetBuildAliasRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<BuildAliasDetailsResponse> OnMultiplayerGetBuildAliasResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetBuildRequest> OnMultiplayerGetBuildRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetBuildResponse> OnMultiplayerGetBuildResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetContainerRegistryCredentialsRequest> OnMultiplayerGetContainerRegistryCredentialsRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetContainerRegistryCredentialsResponse> OnMultiplayerGetContainerRegistryCredentialsResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetLobbyRequest> OnMultiplayerGetLobbyRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetLobbyResult> OnMultiplayerGetLobbyResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetMatchmakingQueueRequest> OnMultiplayerGetMatchmakingQueueRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetMatchmakingQueueResult> OnMultiplayerGetMatchmakingQueueResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetMatchmakingTicketRequest> OnMultiplayerGetMatchmakingTicketRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetMatchmakingTicketResult> OnMultiplayerGetMatchmakingTicketResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetMatchRequest> OnMultiplayerGetMatchRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetMatchResult> OnMultiplayerGetMatchResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetMultiplayerServerDetailsRequest> OnMultiplayerGetMultiplayerServerDetailsRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetMultiplayerServerDetailsResponse> OnMultiplayerGetMultiplayerServerDetailsResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetMultiplayerServerLogsRequest> OnMultiplayerGetMultiplayerServerLogsRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetMultiplayerServerLogsResponse> OnMultiplayerGetMultiplayerServerLogsResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetMultiplayerSessionLogsBySessionIdRequest> OnMultiplayerGetMultiplayerSessionLogsBySessionIdRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetMultiplayerServerLogsResponse> OnMultiplayerGetMultiplayerSessionLogsBySessionIdResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetQueueStatisticsRequest> OnMultiplayerGetQueueStatisticsRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetQueueStatisticsResult> OnMultiplayerGetQueueStatisticsResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetRemoteLoginEndpointRequest> OnMultiplayerGetRemoteLoginEndpointRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetRemoteLoginEndpointResponse> OnMultiplayerGetRemoteLoginEndpointResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetServerBackfillTicketRequest> OnMultiplayerGetServerBackfillTicketRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetServerBackfillTicketResult> OnMultiplayerGetServerBackfillTicketResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetTitleEnabledForMultiplayerServersStatusRequest> OnMultiplayerGetTitleEnabledForMultiplayerServersStatusRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetTitleEnabledForMultiplayerServersStatusResponse> OnMultiplayerGetTitleEnabledForMultiplayerServersStatusResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetTitleMultiplayerServersQuotaChangeRequest> OnMultiplayerGetTitleMultiplayerServersQuotaChangeRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetTitleMultiplayerServersQuotaChangeResponse> OnMultiplayerGetTitleMultiplayerServersQuotaChangeResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetTitleMultiplayerServersQuotasRequest> OnMultiplayerGetTitleMultiplayerServersQuotasRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetTitleMultiplayerServersQuotasResponse> OnMultiplayerGetTitleMultiplayerServersQuotasResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<InviteToLobbyRequest> OnMultiplayerInviteToLobbyRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<LobbyEmptyResult> OnMultiplayerInviteToLobbyResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<JoinArrangedLobbyRequest> OnMultiplayerJoinArrangedLobbyRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<JoinLobbyResult> OnMultiplayerJoinArrangedLobbyResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<JoinLobbyAsServerRequest> OnMultiplayerJoinLobbyAsServerRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<JoinLobbyAsServerResult> OnMultiplayerJoinLobbyAsServerResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<JoinLobbyRequest> OnMultiplayerJoinLobbyRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<JoinLobbyResult> OnMultiplayerJoinLobbyResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<JoinMatchmakingTicketRequest> OnMultiplayerJoinMatchmakingTicketRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<JoinMatchmakingTicketResult> OnMultiplayerJoinMatchmakingTicketResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<LeaveLobbyAsServerRequest> OnMultiplayerLeaveLobbyAsServerRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<LobbyEmptyResult> OnMultiplayerLeaveLobbyAsServerResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<LeaveLobbyRequest> OnMultiplayerLeaveLobbyRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<LobbyEmptyResult> OnMultiplayerLeaveLobbyResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<ListMultiplayerServersRequest> OnMultiplayerListArchivedMultiplayerServersRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<ListMultiplayerServersResponse> OnMultiplayerListArchivedMultiplayerServersResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<ListAssetSummariesRequest> OnMultiplayerListAssetSummariesRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<ListAssetSummariesResponse> OnMultiplayerListAssetSummariesResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<ListBuildAliasesRequest> OnMultiplayerListBuildAliasesRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<ListBuildAliasesResponse> OnMultiplayerListBuildAliasesResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<ListBuildSummariesRequest> OnMultiplayerListBuildSummariesV2RequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<ListBuildSummariesResponse> OnMultiplayerListBuildSummariesV2ResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<ListCertificateSummariesRequest> OnMultiplayerListCertificateSummariesRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<ListCertificateSummariesResponse> OnMultiplayerListCertificateSummariesResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<ListContainerImagesRequest> OnMultiplayerListContainerImagesRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<ListContainerImagesResponse> OnMultiplayerListContainerImagesResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<ListContainerImageTagsRequest> OnMultiplayerListContainerImageTagsRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<ListContainerImageTagsResponse> OnMultiplayerListContainerImageTagsResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<ListMatchmakingQueuesRequest> OnMultiplayerListMatchmakingQueuesRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<ListMatchmakingQueuesResult> OnMultiplayerListMatchmakingQueuesResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<ListMatchmakingTicketsForPlayerRequest> OnMultiplayerListMatchmakingTicketsForPlayerRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<ListMatchmakingTicketsForPlayerResult> OnMultiplayerListMatchmakingTicketsForPlayerResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<ListMultiplayerServersRequest> OnMultiplayerListMultiplayerServersRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<ListMultiplayerServersResponse> OnMultiplayerListMultiplayerServersResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<ListPartyQosServersRequest> OnMultiplayerListPartyQosServersRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<ListPartyQosServersResponse> OnMultiplayerListPartyQosServersResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<ListQosServersForTitleRequest> OnMultiplayerListQosServersForTitleRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<ListQosServersForTitleResponse> OnMultiplayerListQosServersForTitleResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<ListSecretSummariesRequest> OnMultiplayerListSecretSummariesRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<ListSecretSummariesResponse> OnMultiplayerListSecretSummariesResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<ListServerBackfillTicketsForPlayerRequest> OnMultiplayerListServerBackfillTicketsForPlayerRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<ListServerBackfillTicketsForPlayerResult> OnMultiplayerListServerBackfillTicketsForPlayerResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<ListTitleMultiplayerServersQuotaChangesRequest> OnMultiplayerListTitleMultiplayerServersQuotaChangesRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<ListTitleMultiplayerServersQuotaChangesResponse> OnMultiplayerListTitleMultiplayerServersQuotaChangesResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<ListVirtualMachineSummariesRequest> OnMultiplayerListVirtualMachineSummariesRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<ListVirtualMachineSummariesResponse> OnMultiplayerListVirtualMachineSummariesResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<RemoveMatchmakingQueueRequest> OnMultiplayerRemoveMatchmakingQueueRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<RemoveMatchmakingQueueResult> OnMultiplayerRemoveMatchmakingQueueResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<RemoveMemberFromLobbyRequest> OnMultiplayerRemoveMemberRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<LobbyEmptyResult> OnMultiplayerRemoveMemberResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<RequestMultiplayerServerRequest> OnMultiplayerRequestMultiplayerServerRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<RequestMultiplayerServerResponse> OnMultiplayerRequestMultiplayerServerResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<RequestPartyServiceRequest> OnMultiplayerRequestPartyServiceRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<RequestPartyServiceResponse> OnMultiplayerRequestPartyServiceResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<RolloverContainerRegistryCredentialsRequest> OnMultiplayerRolloverContainerRegistryCredentialsRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<RolloverContainerRegistryCredentialsResponse> OnMultiplayerRolloverContainerRegistryCredentialsResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<SetMatchmakingQueueRequest> OnMultiplayerSetMatchmakingQueueRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<SetMatchmakingQueueResult> OnMultiplayerSetMatchmakingQueueResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<ShutdownMultiplayerServerRequest> OnMultiplayerShutdownMultiplayerServerRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<EmptyResponse> OnMultiplayerShutdownMultiplayerServerResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<SubscribeToLobbyResourceRequest> OnMultiplayerSubscribeToLobbyResourceRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<SubscribeToLobbyResourceResult> OnMultiplayerSubscribeToLobbyResourceResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<SubscribeToMatchResourceRequest> OnMultiplayerSubscribeToMatchmakingResourceRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<SubscribeToMatchResourceResult> OnMultiplayerSubscribeToMatchmakingResourceResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<UnsubscribeFromLobbyResourceRequest> OnMultiplayerUnsubscribeFromLobbyResourceRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<LobbyEmptyResult> OnMultiplayerUnsubscribeFromLobbyResourceResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<UnsubscribeFromMatchResourceRequest> OnMultiplayerUnsubscribeFromMatchmakingResourceRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<UnsubscribeFromMatchResourceResult> OnMultiplayerUnsubscribeFromMatchmakingResourceResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<UntagContainerImageRequest> OnMultiplayerUntagContainerImageRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<EmptyResponse> OnMultiplayerUntagContainerImageResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<UpdateBuildAliasRequest> OnMultiplayerUpdateBuildAliasRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<BuildAliasDetailsResponse> OnMultiplayerUpdateBuildAliasResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<UpdateBuildNameRequest> OnMultiplayerUpdateBuildNameRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<EmptyResponse> OnMultiplayerUpdateBuildNameResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<UpdateBuildRegionRequest> OnMultiplayerUpdateBuildRegionRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<EmptyResponse> OnMultiplayerUpdateBuildRegionResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<UpdateBuildRegionsRequest> OnMultiplayerUpdateBuildRegionsRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<EmptyResponse> OnMultiplayerUpdateBuildRegionsResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<UpdateLobbyAsServerRequest> OnMultiplayerUpdateLobbyAsServerRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<LobbyEmptyResult> OnMultiplayerUpdateLobbyAsServerResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<UpdateLobbyRequest> OnMultiplayerUpdateLobbyRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<LobbyEmptyResult> OnMultiplayerUpdateLobbyResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<UploadCertificateRequest> OnMultiplayerUploadCertificateRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<EmptyResponse> OnMultiplayerUploadCertificateResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<UploadSecretRequest> OnMultiplayerUploadSecretRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<EmptyResponse> OnMultiplayerUploadSecretResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<OpenTradeRequest> OnOpenTradeRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<OpenTradeResponse> OnOpenTradeResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<PayForPurchaseRequest> OnPayForPurchaseRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<PayForPurchaseResult> OnPayForPurchaseResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<GetGlobalPolicyRequest> OnProfilesGetGlobalPolicyRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetGlobalPolicyResponse> OnProfilesGetGlobalPolicyResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetEntityProfileRequest> OnProfilesGetProfileRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetEntityProfileResponse> OnProfilesGetProfileResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetEntityProfilesRequest> OnProfilesGetProfilesRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetEntityProfilesResponse> OnProfilesGetProfilesResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetTitlePlayersFromMasterPlayerAccountIdsRequest> OnProfilesGetTitlePlayersFromMasterPlayerAccountIdsRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetTitlePlayersFromMasterPlayerAccountIdsResponse> OnProfilesGetTitlePlayersFromMasterPlayerAccountIdsResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetTitlePlayersFromXboxLiveIDsRequest> OnProfilesGetTitlePlayersFromXboxLiveIDsRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetTitlePlayersFromProviderIDsResponse> OnProfilesGetTitlePlayersFromXboxLiveIDsResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<SetDisplayNameRequest> OnProfilesSetDisplayNameRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<SetDisplayNameResponse> OnProfilesSetDisplayNameResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<SetGlobalPolicyRequest> OnProfilesSetGlobalPolicyRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<SetGlobalPolicyResponse> OnProfilesSetGlobalPolicyResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<SetProfileLanguageRequest> OnProfilesSetProfileLanguageRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<SetProfileLanguageResponse> OnProfilesSetProfileLanguageResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<SetEntityProfilePolicyRequest> OnProfilesSetProfilePolicyRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<SetEntityProfilePolicyResponse> OnProfilesSetProfilePolicyResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<CreateLeaderboardDefinitionRequest> OnProgressionCreateLeaderboardDefinitionRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<EmptyResponse> OnProgressionCreateLeaderboardDefinitionResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<CreateStatisticDefinitionRequest> OnProgressionCreateStatisticDefinitionRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<EmptyResponse> OnProgressionCreateStatisticDefinitionResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<DeleteLeaderboardDefinitionRequest> OnProgressionDeleteLeaderboardDefinitionRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<EmptyResponse> OnProgressionDeleteLeaderboardDefinitionResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<DeleteLeaderboardEntriesRequest> OnProgressionDeleteLeaderboardEntriesRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<EmptyResponse> OnProgressionDeleteLeaderboardEntriesResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<DeleteStatisticDefinitionRequest> OnProgressionDeleteStatisticDefinitionRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<EmptyResponse> OnProgressionDeleteStatisticDefinitionResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<DeleteStatisticsRequest> OnProgressionDeleteStatisticsRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<DeleteStatisticsResponse> OnProgressionDeleteStatisticsResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetFriendLeaderboardForEntityRequest> OnProgressionGetFriendLeaderboardForEntityRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetEntityLeaderboardResponse> OnProgressionGetFriendLeaderboardForEntityResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetLeaderboardAroundEntityRequest> OnProgressionGetLeaderboardAroundEntityRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetEntityLeaderboardResponse> OnProgressionGetLeaderboardAroundEntityResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetLeaderboardDefinitionRequest> OnProgressionGetLeaderboardDefinitionRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetLeaderboardDefinitionResponse> OnProgressionGetLeaderboardDefinitionResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetLeaderboardForEntitiesRequest> OnProgressionGetLeaderboardForEntitiesRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetEntityLeaderboardResponse> OnProgressionGetLeaderboardForEntitiesResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetEntityLeaderboardRequest> OnProgressionGetLeaderboardRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetEntityLeaderboardResponse> OnProgressionGetLeaderboardResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetStatisticDefinitionRequest> OnProgressionGetStatisticDefinitionRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetStatisticDefinitionResponse> OnProgressionGetStatisticDefinitionResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetStatisticsForEntitiesRequest> OnProgressionGetStatisticsForEntitiesRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetStatisticsForEntitiesResponse> OnProgressionGetStatisticsForEntitiesResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<GetStatisticsRequest> OnProgressionGetStatisticsRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<GetStatisticsResponse> OnProgressionGetStatisticsResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<IncrementLeaderboardVersionRequest> OnProgressionIncrementLeaderboardVersionRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<IncrementLeaderboardVersionResponse> OnProgressionIncrementLeaderboardVersionResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<IncrementStatisticVersionRequest> OnProgressionIncrementStatisticVersionRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<IncrementStatisticVersionResponse> OnProgressionIncrementStatisticVersionResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<ListLeaderboardDefinitionsRequest> OnProgressionListLeaderboardDefinitionsRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<ListLeaderboardDefinitionsResponse> OnProgressionListLeaderboardDefinitionsResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<ListStatisticDefinitionsRequest> OnProgressionListStatisticDefinitionsRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<ListStatisticDefinitionsResponse> OnProgressionListStatisticDefinitionsResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<UnlinkAggregationSourceFromStatisticRequest> OnProgressionUnlinkAggregationSourceFromStatisticRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<EmptyResponse> OnProgressionUnlinkAggregationSourceFromStatisticResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<UnlinkLeaderboardFromStatisticRequest> OnProgressionUnlinkLeaderboardFromStatisticRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<EmptyResponse> OnProgressionUnlinkLeaderboardFromStatisticResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<UpdateLeaderboardDefinitionRequest> OnProgressionUpdateLeaderboardDefinitionRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<EmptyResponse> OnProgressionUpdateLeaderboardDefinitionResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<UpdateLeaderboardEntriesRequest> OnProgressionUpdateLeaderboardEntriesRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<EmptyResponse> OnProgressionUpdateLeaderboardEntriesResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<UpdateStatisticDefinitionRequest> OnProgressionUpdateStatisticDefinitionRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<EmptyResponse> OnProgressionUpdateStatisticDefinitionResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<UpdateStatisticsRequest> OnProgressionUpdateStatisticsRequestEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabResultEvent<UpdateStatisticsResponse> OnProgressionUpdateStatisticsResultEvent
	{
		 add { } //Length: 180
		 remove { } //Length: 180
	}

	public event PlayFabRequestEvent<PurchaseItemRequest> OnPurchaseItemRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<PurchaseItemResult> OnPurchaseItemResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<RedeemCouponRequest> OnRedeemCouponRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<RedeemCouponResult> OnRedeemCouponResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<RefreshPSNAuthTokenRequest> OnRefreshPSNAuthTokenRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<EmptyResponse> OnRefreshPSNAuthTokenResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<RegisterForIOSPushNotificationRequest> OnRegisterForIOSPushNotificationRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<RegisterForIOSPushNotificationResult> OnRegisterForIOSPushNotificationResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<RegisterPlayFabUserRequest> OnRegisterPlayFabUserRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<RegisterPlayFabUserResult> OnRegisterPlayFabUserResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<RemoveContactEmailRequest> OnRemoveContactEmailRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<RemoveContactEmailResult> OnRemoveContactEmailResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<RemoveFriendRequest> OnRemoveFriendRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<RemoveFriendResult> OnRemoveFriendResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<RemoveGenericIDRequest> OnRemoveGenericIDRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<RemoveGenericIDResult> OnRemoveGenericIDResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<RemoveSharedGroupMembersRequest> OnRemoveSharedGroupMembersRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<RemoveSharedGroupMembersResult> OnRemoveSharedGroupMembersResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<ReportAdActivityRequest> OnReportAdActivityRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<ReportAdActivityResult> OnReportAdActivityResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<DeviceInfoRequest> OnReportDeviceInfoRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<EmptyResponse> OnReportDeviceInfoResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<ReportPlayerClientRequest> OnReportPlayerRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<ReportPlayerClientResult> OnReportPlayerResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<RestoreIOSPurchasesRequest> OnRestoreIOSPurchasesRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<RestoreIOSPurchasesResult> OnRestoreIOSPurchasesResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<RewardAdActivityRequest> OnRewardAdActivityRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<RewardAdActivityResult> OnRewardAdActivityResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<SendAccountRecoveryEmailRequest> OnSendAccountRecoveryEmailRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<SendAccountRecoveryEmailResult> OnSendAccountRecoveryEmailResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<SetFriendTagsRequest> OnSetFriendTagsRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<SetFriendTagsResult> OnSetFriendTagsResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<SetPlayerSecretRequest> OnSetPlayerSecretRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<SetPlayerSecretResult> OnSetPlayerSecretResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<StartPurchaseRequest> OnStartPurchaseRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<StartPurchaseResult> OnStartPurchaseResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<SubtractUserVirtualCurrencyRequest> OnSubtractUserVirtualCurrencyRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<ModifyUserVirtualCurrencyResult> OnSubtractUserVirtualCurrencyResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<UnlinkAndroidDeviceIDRequest> OnUnlinkAndroidDeviceIDRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<UnlinkAndroidDeviceIDResult> OnUnlinkAndroidDeviceIDResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<UnlinkAppleRequest> OnUnlinkAppleRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<EmptyResponse> OnUnlinkAppleResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<UnlinkBattleNetAccountRequest> OnUnlinkBattleNetAccountRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<EmptyResponse> OnUnlinkBattleNetAccountResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<UnlinkCustomIDRequest> OnUnlinkCustomIDRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<UnlinkCustomIDResult> OnUnlinkCustomIDResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<UnlinkFacebookAccountRequest> OnUnlinkFacebookAccountRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<UnlinkFacebookAccountResult> OnUnlinkFacebookAccountResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<UnlinkFacebookInstantGamesIdRequest> OnUnlinkFacebookInstantGamesIdRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<UnlinkFacebookInstantGamesIdResult> OnUnlinkFacebookInstantGamesIdResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<UnlinkGameCenterAccountRequest> OnUnlinkGameCenterAccountRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<UnlinkGameCenterAccountResult> OnUnlinkGameCenterAccountResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<UnlinkGoogleAccountRequest> OnUnlinkGoogleAccountRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<UnlinkGoogleAccountResult> OnUnlinkGoogleAccountResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<UnlinkGooglePlayGamesServicesAccountRequest> OnUnlinkGooglePlayGamesServicesAccountRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<UnlinkGooglePlayGamesServicesAccountResult> OnUnlinkGooglePlayGamesServicesAccountResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<UnlinkIOSDeviceIDRequest> OnUnlinkIOSDeviceIDRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<UnlinkIOSDeviceIDResult> OnUnlinkIOSDeviceIDResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<UnlinkKongregateAccountRequest> OnUnlinkKongregateRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<UnlinkKongregateAccountResult> OnUnlinkKongregateResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<UnlinkNintendoServiceAccountRequest> OnUnlinkNintendoServiceAccountRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<EmptyResponse> OnUnlinkNintendoServiceAccountResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<UnlinkNintendoSwitchDeviceIdRequest> OnUnlinkNintendoSwitchDeviceIdRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<UnlinkNintendoSwitchDeviceIdResult> OnUnlinkNintendoSwitchDeviceIdResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<UnlinkOpenIdConnectRequest> OnUnlinkOpenIdConnectRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<EmptyResponse> OnUnlinkOpenIdConnectResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<UnlinkPSNAccountRequest> OnUnlinkPSNAccountRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<UnlinkPSNAccountResult> OnUnlinkPSNAccountResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<UnlinkSteamAccountRequest> OnUnlinkSteamAccountRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<UnlinkSteamAccountResult> OnUnlinkSteamAccountResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<UnlinkTwitchAccountRequest> OnUnlinkTwitchRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<UnlinkTwitchAccountResult> OnUnlinkTwitchResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<UnlinkXboxAccountRequest> OnUnlinkXboxAccountRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<UnlinkXboxAccountResult> OnUnlinkXboxAccountResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<UnlockContainerInstanceRequest> OnUnlockContainerInstanceRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<UnlockContainerItemResult> OnUnlockContainerInstanceResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<UnlockContainerItemRequest> OnUnlockContainerItemRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<UnlockContainerItemResult> OnUnlockContainerItemResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<UpdateAvatarUrlRequest> OnUpdateAvatarUrlRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<EmptyResponse> OnUpdateAvatarUrlResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<UpdateCharacterDataRequest> OnUpdateCharacterDataRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<UpdateCharacterDataResult> OnUpdateCharacterDataResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<UpdateCharacterStatisticsRequest> OnUpdateCharacterStatisticsRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<UpdateCharacterStatisticsResult> OnUpdateCharacterStatisticsResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<UpdatePlayerCustomPropertiesRequest> OnUpdatePlayerCustomPropertiesRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<UpdatePlayerCustomPropertiesResult> OnUpdatePlayerCustomPropertiesResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<UpdatePlayerStatisticsRequest> OnUpdatePlayerStatisticsRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<UpdatePlayerStatisticsResult> OnUpdatePlayerStatisticsResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<UpdateSharedGroupDataRequest> OnUpdateSharedGroupDataRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<UpdateSharedGroupDataResult> OnUpdateSharedGroupDataResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<UpdateUserDataRequest> OnUpdateUserDataRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<UpdateUserDataResult> OnUpdateUserDataResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<UpdateUserDataRequest> OnUpdateUserPublisherDataRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<UpdateUserDataResult> OnUpdateUserPublisherDataResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<UpdateUserTitleDisplayNameRequest> OnUpdateUserTitleDisplayNameRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<UpdateUserTitleDisplayNameResult> OnUpdateUserTitleDisplayNameResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<ValidateAmazonReceiptRequest> OnValidateAmazonIAPReceiptRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<ValidateAmazonReceiptResult> OnValidateAmazonIAPReceiptResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<ValidateGooglePlayPurchaseRequest> OnValidateGooglePlayPurchaseRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<ValidateGooglePlayPurchaseResult> OnValidateGooglePlayPurchaseResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<ValidateIOSReceiptRequest> OnValidateIOSReceiptRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<ValidateIOSReceiptResult> OnValidateIOSReceiptResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<ValidateWindowsReceiptRequest> OnValidateWindowsStoreReceiptRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<ValidateWindowsReceiptResult> OnValidateWindowsStoreReceiptResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<WriteClientCharacterEventRequest> OnWriteCharacterEventRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<WriteEventResponse> OnWriteCharacterEventResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<WriteClientPlayerEventRequest> OnWritePlayerEventRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<WriteEventResponse> OnWritePlayerEventResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabRequestEvent<WriteTitleEventRequest> OnWriteTitleEventRequestEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public event PlayFabResultEvent<WriteEventResponse> OnWriteTitleEventResultEvent
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	private PlayFabEvents() { }

	public void add_OnAcceptTradeRequestEvent(PlayFabRequestEvent<AcceptTradeRequest> value) { }

	public void add_OnAcceptTradeResultEvent(PlayFabResultEvent<AcceptTradeResponse> value) { }

	public void add_OnAddFriendRequestEvent(PlayFabRequestEvent<AddFriendRequest> value) { }

	public void add_OnAddFriendResultEvent(PlayFabResultEvent<AddFriendResult> value) { }

	public void add_OnAddGenericIDRequestEvent(PlayFabRequestEvent<AddGenericIDRequest> value) { }

	public void add_OnAddGenericIDResultEvent(PlayFabResultEvent<AddGenericIDResult> value) { }

	public void add_OnAddonConfigurePSNEventStreamsRequestEvent(PlayFabRequestEvent<ConfigurePSNEventStreamsRequest> value) { }

	public void add_OnAddonConfigurePSNEventStreamsResultEvent(PlayFabResultEvent<ConfigurePSNEventStreamsResponse> value) { }

	public void add_OnAddonCreateOrUpdateAppleRequestEvent(PlayFabRequestEvent<CreateOrUpdateAppleRequest> value) { }

	public void add_OnAddonCreateOrUpdateAppleResultEvent(PlayFabResultEvent<CreateOrUpdateAppleResponse> value) { }

	public void add_OnAddonCreateOrUpdateFacebookInstantGamesRequestEvent(PlayFabRequestEvent<CreateOrUpdateFacebookInstantGamesRequest> value) { }

	public void add_OnAddonCreateOrUpdateFacebookInstantGamesResultEvent(PlayFabResultEvent<CreateOrUpdateFacebookInstantGamesResponse> value) { }

	public void add_OnAddonCreateOrUpdateFacebookRequestEvent(PlayFabRequestEvent<CreateOrUpdateFacebookRequest> value) { }

	public void add_OnAddonCreateOrUpdateFacebookResultEvent(PlayFabResultEvent<CreateOrUpdateFacebookResponse> value) { }

	public void add_OnAddonCreateOrUpdateGoogleRequestEvent(PlayFabRequestEvent<CreateOrUpdateGoogleRequest> value) { }

	public void add_OnAddonCreateOrUpdateGoogleResultEvent(PlayFabResultEvent<CreateOrUpdateGoogleResponse> value) { }

	public void add_OnAddonCreateOrUpdateKongregateRequestEvent(PlayFabRequestEvent<CreateOrUpdateKongregateRequest> value) { }

	public void add_OnAddonCreateOrUpdateKongregateResultEvent(PlayFabResultEvent<CreateOrUpdateKongregateResponse> value) { }

	public void add_OnAddonCreateOrUpdateNintendoRequestEvent(PlayFabRequestEvent<CreateOrUpdateNintendoRequest> value) { }

	public void add_OnAddonCreateOrUpdateNintendoResultEvent(PlayFabResultEvent<CreateOrUpdateNintendoResponse> value) { }

	public void add_OnAddonCreateOrUpdatePSNRequestEvent(PlayFabRequestEvent<CreateOrUpdatePSNRequest> value) { }

	public void add_OnAddonCreateOrUpdatePSNResultEvent(PlayFabResultEvent<CreateOrUpdatePSNResponse> value) { }

	public void add_OnAddonCreateOrUpdateSteamRequestEvent(PlayFabRequestEvent<CreateOrUpdateSteamRequest> value) { }

	public void add_OnAddonCreateOrUpdateSteamResultEvent(PlayFabResultEvent<CreateOrUpdateSteamResponse> value) { }

	public void add_OnAddonCreateOrUpdateToxModRequestEvent(PlayFabRequestEvent<CreateOrUpdateToxModRequest> value) { }

	public void add_OnAddonCreateOrUpdateToxModResultEvent(PlayFabResultEvent<CreateOrUpdateToxModResponse> value) { }

	public void add_OnAddonCreateOrUpdateTwitchRequestEvent(PlayFabRequestEvent<CreateOrUpdateTwitchRequest> value) { }

	public void add_OnAddonCreateOrUpdateTwitchResultEvent(PlayFabResultEvent<CreateOrUpdateTwitchResponse> value) { }

	public void add_OnAddonDeleteAppleRequestEvent(PlayFabRequestEvent<DeleteAppleRequest> value) { }

	public void add_OnAddonDeleteAppleResultEvent(PlayFabResultEvent<DeleteAppleResponse> value) { }

	public void add_OnAddonDeleteFacebookInstantGamesRequestEvent(PlayFabRequestEvent<DeleteFacebookInstantGamesRequest> value) { }

	public void add_OnAddonDeleteFacebookInstantGamesResultEvent(PlayFabResultEvent<DeleteFacebookInstantGamesResponse> value) { }

	public void add_OnAddonDeleteFacebookRequestEvent(PlayFabRequestEvent<DeleteFacebookRequest> value) { }

	public void add_OnAddonDeleteFacebookResultEvent(PlayFabResultEvent<DeleteFacebookResponse> value) { }

	public void add_OnAddonDeleteGoogleRequestEvent(PlayFabRequestEvent<DeleteGoogleRequest> value) { }

	public void add_OnAddonDeleteGoogleResultEvent(PlayFabResultEvent<DeleteGoogleResponse> value) { }

	public void add_OnAddonDeleteKongregateRequestEvent(PlayFabRequestEvent<DeleteKongregateRequest> value) { }

	public void add_OnAddonDeleteKongregateResultEvent(PlayFabResultEvent<DeleteKongregateResponse> value) { }

	public void add_OnAddonDeleteNintendoRequestEvent(PlayFabRequestEvent<DeleteNintendoRequest> value) { }

	public void add_OnAddonDeleteNintendoResultEvent(PlayFabResultEvent<DeleteNintendoResponse> value) { }

	public void add_OnAddonDeletePSNRequestEvent(PlayFabRequestEvent<DeletePSNRequest> value) { }

	public void add_OnAddonDeletePSNResultEvent(PlayFabResultEvent<DeletePSNResponse> value) { }

	public void add_OnAddonDeleteSteamRequestEvent(PlayFabRequestEvent<DeleteSteamRequest> value) { }

	public void add_OnAddonDeleteSteamResultEvent(PlayFabResultEvent<DeleteSteamResponse> value) { }

	public void add_OnAddonDeleteToxModRequestEvent(PlayFabRequestEvent<DeleteToxModRequest> value) { }

	public void add_OnAddonDeleteToxModResultEvent(PlayFabResultEvent<DeleteToxModResponse> value) { }

	public void add_OnAddonDeleteTwitchRequestEvent(PlayFabRequestEvent<DeleteTwitchRequest> value) { }

	public void add_OnAddonDeleteTwitchResultEvent(PlayFabResultEvent<DeleteTwitchResponse> value) { }

	public void add_OnAddonGetAppleRequestEvent(PlayFabRequestEvent<GetAppleRequest> value) { }

	public void add_OnAddonGetAppleResultEvent(PlayFabResultEvent<GetAppleResponse> value) { }

	public void add_OnAddonGetFacebookInstantGamesRequestEvent(PlayFabRequestEvent<GetFacebookInstantGamesRequest> value) { }

	public void add_OnAddonGetFacebookInstantGamesResultEvent(PlayFabResultEvent<GetFacebookInstantGamesResponse> value) { }

	public void add_OnAddonGetFacebookRequestEvent(PlayFabRequestEvent<GetFacebookRequest> value) { }

	public void add_OnAddonGetFacebookResultEvent(PlayFabResultEvent<GetFacebookResponse> value) { }

	public void add_OnAddonGetGoogleRequestEvent(PlayFabRequestEvent<GetGoogleRequest> value) { }

	public void add_OnAddonGetGoogleResultEvent(PlayFabResultEvent<GetGoogleResponse> value) { }

	public void add_OnAddonGetKongregateRequestEvent(PlayFabRequestEvent<GetKongregateRequest> value) { }

	public void add_OnAddonGetKongregateResultEvent(PlayFabResultEvent<GetKongregateResponse> value) { }

	public void add_OnAddonGetNintendoRequestEvent(PlayFabRequestEvent<GetNintendoRequest> value) { }

	public void add_OnAddonGetNintendoResultEvent(PlayFabResultEvent<GetNintendoResponse> value) { }

	public void add_OnAddonGetPSNRequestEvent(PlayFabRequestEvent<GetPSNRequest> value) { }

	public void add_OnAddonGetPSNResultEvent(PlayFabResultEvent<GetPSNResponse> value) { }

	public void add_OnAddonGetSteamRequestEvent(PlayFabRequestEvent<GetSteamRequest> value) { }

	public void add_OnAddonGetSteamResultEvent(PlayFabResultEvent<GetSteamResponse> value) { }

	public void add_OnAddonGetToxModRequestEvent(PlayFabRequestEvent<GetToxModRequest> value) { }

	public void add_OnAddonGetToxModResultEvent(PlayFabResultEvent<GetToxModResponse> value) { }

	public void add_OnAddonGetTwitchRequestEvent(PlayFabRequestEvent<GetTwitchRequest> value) { }

	public void add_OnAddonGetTwitchResultEvent(PlayFabResultEvent<GetTwitchResponse> value) { }

	public void add_OnAddOrUpdateContactEmailRequestEvent(PlayFabRequestEvent<AddOrUpdateContactEmailRequest> value) { }

	public void add_OnAddOrUpdateContactEmailResultEvent(PlayFabResultEvent<AddOrUpdateContactEmailResult> value) { }

	public void add_OnAddSharedGroupMembersRequestEvent(PlayFabRequestEvent<AddSharedGroupMembersRequest> value) { }

	public void add_OnAddSharedGroupMembersResultEvent(PlayFabResultEvent<AddSharedGroupMembersResult> value) { }

	public void add_OnAddUsernamePasswordRequestEvent(PlayFabRequestEvent<AddUsernamePasswordRequest> value) { }

	public void add_OnAddUsernamePasswordResultEvent(PlayFabResultEvent<AddUsernamePasswordResult> value) { }

	public void add_OnAddUserVirtualCurrencyRequestEvent(PlayFabRequestEvent<AddUserVirtualCurrencyRequest> value) { }

	public void add_OnAddUserVirtualCurrencyResultEvent(PlayFabResultEvent<ModifyUserVirtualCurrencyResult> value) { }

	public void add_OnAndroidDevicePushNotificationRegistrationRequestEvent(PlayFabRequestEvent<AndroidDevicePushNotificationRegistrationRequest> value) { }

	public void add_OnAndroidDevicePushNotificationRegistrationResultEvent(PlayFabResultEvent<AndroidDevicePushNotificationRegistrationResult> value) { }

	public void add_OnAttributeInstallRequestEvent(PlayFabRequestEvent<AttributeInstallRequest> value) { }

	public void add_OnAttributeInstallResultEvent(PlayFabResultEvent<AttributeInstallResult> value) { }

	public void add_OnAuthenticationAuthenticateGameServerWithCustomIdRequestEvent(PlayFabRequestEvent<AuthenticateCustomIdRequest> value) { }

	public void add_OnAuthenticationAuthenticateGameServerWithCustomIdResultEvent(PlayFabResultEvent<AuthenticateCustomIdResult> value) { }

	public void add_OnAuthenticationDeleteRequestEvent(PlayFabRequestEvent<DeleteRequest> value) { }

	public void add_OnAuthenticationDeleteResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void add_OnAuthenticationGetEntityTokenRequestEvent(PlayFabRequestEvent<GetEntityTokenRequest> value) { }

	public void add_OnAuthenticationGetEntityTokenResultEvent(PlayFabResultEvent<GetEntityTokenResponse> value) { }

	public void add_OnAuthenticationValidateEntityTokenRequestEvent(PlayFabRequestEvent<ValidateEntityTokenRequest> value) { }

	public void add_OnAuthenticationValidateEntityTokenResultEvent(PlayFabResultEvent<ValidateEntityTokenResponse> value) { }

	public void add_OnCancelTradeRequestEvent(PlayFabRequestEvent<CancelTradeRequest> value) { }

	public void add_OnCancelTradeResultEvent(PlayFabResultEvent<CancelTradeResponse> value) { }

	public void add_OnCloudScriptExecuteEntityCloudScriptRequestEvent(PlayFabRequestEvent<ExecuteEntityCloudScriptRequest> value) { }

	public void add_OnCloudScriptExecuteEntityCloudScriptResultEvent(PlayFabResultEvent<ExecuteCloudScriptResult> value) { }

	public void add_OnCloudScriptExecuteFunctionRequestEvent(PlayFabRequestEvent<ExecuteFunctionRequest> value) { }

	public void add_OnCloudScriptExecuteFunctionResultEvent(PlayFabResultEvent<ExecuteFunctionResult> value) { }

	public void add_OnCloudScriptGetFunctionRequestEvent(PlayFabRequestEvent<GetFunctionRequest> value) { }

	public void add_OnCloudScriptGetFunctionResultEvent(PlayFabResultEvent<GetFunctionResult> value) { }

	public void add_OnCloudScriptListEventHubFunctionsRequestEvent(PlayFabRequestEvent<ListFunctionsRequest> value) { }

	public void add_OnCloudScriptListEventHubFunctionsResultEvent(PlayFabResultEvent<ListEventHubFunctionsResult> value) { }

	public void add_OnCloudScriptListFunctionsRequestEvent(PlayFabRequestEvent<ListFunctionsRequest> value) { }

	public void add_OnCloudScriptListFunctionsResultEvent(PlayFabResultEvent<ListFunctionsResult> value) { }

	public void add_OnCloudScriptListHttpFunctionsRequestEvent(PlayFabRequestEvent<ListFunctionsRequest> value) { }

	public void add_OnCloudScriptListHttpFunctionsResultEvent(PlayFabResultEvent<ListHttpFunctionsResult> value) { }

	public void add_OnCloudScriptListQueuedFunctionsRequestEvent(PlayFabRequestEvent<ListFunctionsRequest> value) { }

	public void add_OnCloudScriptListQueuedFunctionsResultEvent(PlayFabResultEvent<ListQueuedFunctionsResult> value) { }

	public void add_OnCloudScriptPostFunctionResultForEntityTriggeredActionRequestEvent(PlayFabRequestEvent<PostFunctionResultForEntityTriggeredActionRequest> value) { }

	public void add_OnCloudScriptPostFunctionResultForEntityTriggeredActionResultEvent(PlayFabResultEvent<EmptyResult> value) { }

	public void add_OnCloudScriptPostFunctionResultForFunctionExecutionRequestEvent(PlayFabRequestEvent<PostFunctionResultForFunctionExecutionRequest> value) { }

	public void add_OnCloudScriptPostFunctionResultForFunctionExecutionResultEvent(PlayFabResultEvent<EmptyResult> value) { }

	public void add_OnCloudScriptPostFunctionResultForPlayerTriggeredActionRequestEvent(PlayFabRequestEvent<PostFunctionResultForPlayerTriggeredActionRequest> value) { }

	public void add_OnCloudScriptPostFunctionResultForPlayerTriggeredActionResultEvent(PlayFabResultEvent<EmptyResult> value) { }

	public void add_OnCloudScriptPostFunctionResultForScheduledTaskRequestEvent(PlayFabRequestEvent<PostFunctionResultForScheduledTaskRequest> value) { }

	public void add_OnCloudScriptPostFunctionResultForScheduledTaskResultEvent(PlayFabResultEvent<EmptyResult> value) { }

	public void add_OnCloudScriptRegisterEventHubFunctionRequestEvent(PlayFabRequestEvent<RegisterEventHubFunctionRequest> value) { }

	public void add_OnCloudScriptRegisterEventHubFunctionResultEvent(PlayFabResultEvent<EmptyResult> value) { }

	public void add_OnCloudScriptRegisterHttpFunctionRequestEvent(PlayFabRequestEvent<RegisterHttpFunctionRequest> value) { }

	public void add_OnCloudScriptRegisterHttpFunctionResultEvent(PlayFabResultEvent<EmptyResult> value) { }

	public void add_OnCloudScriptRegisterQueuedFunctionRequestEvent(PlayFabRequestEvent<RegisterQueuedFunctionRequest> value) { }

	public void add_OnCloudScriptRegisterQueuedFunctionResultEvent(PlayFabResultEvent<EmptyResult> value) { }

	public void add_OnCloudScriptUnregisterFunctionRequestEvent(PlayFabRequestEvent<UnregisterFunctionRequest> value) { }

	public void add_OnCloudScriptUnregisterFunctionResultEvent(PlayFabResultEvent<EmptyResult> value) { }

	public void add_OnConfirmPurchaseRequestEvent(PlayFabRequestEvent<ConfirmPurchaseRequest> value) { }

	public void add_OnConfirmPurchaseResultEvent(PlayFabResultEvent<ConfirmPurchaseResult> value) { }

	public void add_OnConsumeItemRequestEvent(PlayFabRequestEvent<ConsumeItemRequest> value) { }

	public void add_OnConsumeItemResultEvent(PlayFabResultEvent<ConsumeItemResult> value) { }

	public void add_OnConsumeMicrosoftStoreEntitlementsRequestEvent(PlayFabRequestEvent<ConsumeMicrosoftStoreEntitlementsRequest> value) { }

	public void add_OnConsumeMicrosoftStoreEntitlementsResultEvent(PlayFabResultEvent<ConsumeMicrosoftStoreEntitlementsResponse> value) { }

	public void add_OnConsumePS5EntitlementsRequestEvent(PlayFabRequestEvent<ConsumePS5EntitlementsRequest> value) { }

	public void add_OnConsumePS5EntitlementsResultEvent(PlayFabResultEvent<ConsumePS5EntitlementsResult> value) { }

	public void add_OnConsumePSNEntitlementsRequestEvent(PlayFabRequestEvent<ConsumePSNEntitlementsRequest> value) { }

	public void add_OnConsumePSNEntitlementsResultEvent(PlayFabResultEvent<ConsumePSNEntitlementsResult> value) { }

	public void add_OnConsumeXboxEntitlementsRequestEvent(PlayFabRequestEvent<ConsumeXboxEntitlementsRequest> value) { }

	public void add_OnConsumeXboxEntitlementsResultEvent(PlayFabResultEvent<ConsumeXboxEntitlementsResult> value) { }

	public void add_OnCreateSharedGroupRequestEvent(PlayFabRequestEvent<CreateSharedGroupRequest> value) { }

	public void add_OnCreateSharedGroupResultEvent(PlayFabResultEvent<CreateSharedGroupResult> value) { }

	public void add_OnDataAbortFileUploadsRequestEvent(PlayFabRequestEvent<AbortFileUploadsRequest> value) { }

	public void add_OnDataAbortFileUploadsResultEvent(PlayFabResultEvent<AbortFileUploadsResponse> value) { }

	public void add_OnDataDeleteFilesRequestEvent(PlayFabRequestEvent<DeleteFilesRequest> value) { }

	public void add_OnDataDeleteFilesResultEvent(PlayFabResultEvent<DeleteFilesResponse> value) { }

	public void add_OnDataFinalizeFileUploadsRequestEvent(PlayFabRequestEvent<FinalizeFileUploadsRequest> value) { }

	public void add_OnDataFinalizeFileUploadsResultEvent(PlayFabResultEvent<FinalizeFileUploadsResponse> value) { }

	public void add_OnDataGetFilesRequestEvent(PlayFabRequestEvent<GetFilesRequest> value) { }

	public void add_OnDataGetFilesResultEvent(PlayFabResultEvent<GetFilesResponse> value) { }

	public void add_OnDataGetObjectsRequestEvent(PlayFabRequestEvent<GetObjectsRequest> value) { }

	public void add_OnDataGetObjectsResultEvent(PlayFabResultEvent<GetObjectsResponse> value) { }

	public void add_OnDataInitiateFileUploadsRequestEvent(PlayFabRequestEvent<InitiateFileUploadsRequest> value) { }

	public void add_OnDataInitiateFileUploadsResultEvent(PlayFabResultEvent<InitiateFileUploadsResponse> value) { }

	public void add_OnDataSetObjectsRequestEvent(PlayFabRequestEvent<SetObjectsRequest> value) { }

	public void add_OnDataSetObjectsResultEvent(PlayFabResultEvent<SetObjectsResponse> value) { }

	public void add_OnDeletePlayerCustomPropertiesRequestEvent(PlayFabRequestEvent<DeletePlayerCustomPropertiesRequest> value) { }

	public void add_OnDeletePlayerCustomPropertiesResultEvent(PlayFabResultEvent<DeletePlayerCustomPropertiesResult> value) { }

	public void add_OnEconomyAddInventoryItemsRequestEvent(PlayFabRequestEvent<AddInventoryItemsRequest> value) { }

	public void add_OnEconomyAddInventoryItemsResultEvent(PlayFabResultEvent<AddInventoryItemsResponse> value) { }

	public void add_OnEconomyCreateDraftItemRequestEvent(PlayFabRequestEvent<CreateDraftItemRequest> value) { }

	public void add_OnEconomyCreateDraftItemResultEvent(PlayFabResultEvent<CreateDraftItemResponse> value) { }

	public void add_OnEconomyCreateUploadUrlsRequestEvent(PlayFabRequestEvent<CreateUploadUrlsRequest> value) { }

	public void add_OnEconomyCreateUploadUrlsResultEvent(PlayFabResultEvent<CreateUploadUrlsResponse> value) { }

	public void add_OnEconomyDeleteEntityItemReviewsRequestEvent(PlayFabRequestEvent<DeleteEntityItemReviewsRequest> value) { }

	public void add_OnEconomyDeleteEntityItemReviewsResultEvent(PlayFabResultEvent<DeleteEntityItemReviewsResponse> value) { }

	public void add_OnEconomyDeleteInventoryCollectionRequestEvent(PlayFabRequestEvent<DeleteInventoryCollectionRequest> value) { }

	public void add_OnEconomyDeleteInventoryCollectionResultEvent(PlayFabResultEvent<DeleteInventoryCollectionResponse> value) { }

	public void add_OnEconomyDeleteInventoryItemsRequestEvent(PlayFabRequestEvent<DeleteInventoryItemsRequest> value) { }

	public void add_OnEconomyDeleteInventoryItemsResultEvent(PlayFabResultEvent<DeleteInventoryItemsResponse> value) { }

	public void add_OnEconomyDeleteItemRequestEvent(PlayFabRequestEvent<DeleteItemRequest> value) { }

	public void add_OnEconomyDeleteItemResultEvent(PlayFabResultEvent<DeleteItemResponse> value) { }

	public void add_OnEconomyExecuteInventoryOperationsRequestEvent(PlayFabRequestEvent<ExecuteInventoryOperationsRequest> value) { }

	public void add_OnEconomyExecuteInventoryOperationsResultEvent(PlayFabResultEvent<ExecuteInventoryOperationsResponse> value) { }

	public void add_OnEconomyExecuteTransferOperationsRequestEvent(PlayFabRequestEvent<ExecuteTransferOperationsRequest> value) { }

	public void add_OnEconomyExecuteTransferOperationsResultEvent(PlayFabResultEvent<ExecuteTransferOperationsResponse> value) { }

	public void add_OnEconomyGetCatalogConfigRequestEvent(PlayFabRequestEvent<GetCatalogConfigRequest> value) { }

	public void add_OnEconomyGetCatalogConfigResultEvent(PlayFabResultEvent<GetCatalogConfigResponse> value) { }

	public void add_OnEconomyGetDraftItemRequestEvent(PlayFabRequestEvent<GetDraftItemRequest> value) { }

	public void add_OnEconomyGetDraftItemResultEvent(PlayFabResultEvent<GetDraftItemResponse> value) { }

	public void add_OnEconomyGetDraftItemsRequestEvent(PlayFabRequestEvent<GetDraftItemsRequest> value) { }

	public void add_OnEconomyGetDraftItemsResultEvent(PlayFabResultEvent<GetDraftItemsResponse> value) { }

	public void add_OnEconomyGetEntityDraftItemsRequestEvent(PlayFabRequestEvent<GetEntityDraftItemsRequest> value) { }

	public void add_OnEconomyGetEntityDraftItemsResultEvent(PlayFabResultEvent<GetEntityDraftItemsResponse> value) { }

	public void add_OnEconomyGetEntityItemReviewRequestEvent(PlayFabRequestEvent<GetEntityItemReviewRequest> value) { }

	public void add_OnEconomyGetEntityItemReviewResultEvent(PlayFabResultEvent<GetEntityItemReviewResponse> value) { }

	public void add_OnEconomyGetInventoryCollectionIdsRequestEvent(PlayFabRequestEvent<GetInventoryCollectionIdsRequest> value) { }

	public void add_OnEconomyGetInventoryCollectionIdsResultEvent(PlayFabResultEvent<GetInventoryCollectionIdsResponse> value) { }

	public void add_OnEconomyGetInventoryItemsRequestEvent(PlayFabRequestEvent<GetInventoryItemsRequest> value) { }

	public void add_OnEconomyGetInventoryItemsResultEvent(PlayFabResultEvent<GetInventoryItemsResponse> value) { }

	public void add_OnEconomyGetInventoryOperationStatusRequestEvent(PlayFabRequestEvent<GetInventoryOperationStatusRequest> value) { }

	public void add_OnEconomyGetInventoryOperationStatusResultEvent(PlayFabResultEvent<GetInventoryOperationStatusResponse> value) { }

	public void add_OnEconomyGetItemContainersRequestEvent(PlayFabRequestEvent<GetItemContainersRequest> value) { }

	public void add_OnEconomyGetItemContainersResultEvent(PlayFabResultEvent<GetItemContainersResponse> value) { }

	public void add_OnEconomyGetItemModerationStateRequestEvent(PlayFabRequestEvent<GetItemModerationStateRequest> value) { }

	public void add_OnEconomyGetItemModerationStateResultEvent(PlayFabResultEvent<GetItemModerationStateResponse> value) { }

	public void add_OnEconomyGetItemPublishStatusRequestEvent(PlayFabRequestEvent<GetItemPublishStatusRequest> value) { }

	public void add_OnEconomyGetItemPublishStatusResultEvent(PlayFabResultEvent<GetItemPublishStatusResponse> value) { }

	public void add_OnEconomyGetItemRequestEvent(PlayFabRequestEvent<GetItemRequest> value) { }

	public void add_OnEconomyGetItemResultEvent(PlayFabResultEvent<GetItemResponse> value) { }

	public void add_OnEconomyGetItemReviewsRequestEvent(PlayFabRequestEvent<GetItemReviewsRequest> value) { }

	public void add_OnEconomyGetItemReviewsResultEvent(PlayFabResultEvent<GetItemReviewsResponse> value) { }

	public void add_OnEconomyGetItemReviewSummaryRequestEvent(PlayFabRequestEvent<GetItemReviewSummaryRequest> value) { }

	public void add_OnEconomyGetItemReviewSummaryResultEvent(PlayFabResultEvent<GetItemReviewSummaryResponse> value) { }

	public void add_OnEconomyGetItemsRequestEvent(PlayFabRequestEvent<GetItemsRequest> value) { }

	public void add_OnEconomyGetItemsResultEvent(PlayFabResultEvent<GetItemsResponse> value) { }

	public void add_OnEconomyGetTransactionHistoryRequestEvent(PlayFabRequestEvent<GetTransactionHistoryRequest> value) { }

	public void add_OnEconomyGetTransactionHistoryResultEvent(PlayFabResultEvent<GetTransactionHistoryResponse> value) { }

	public void add_OnEconomyPublishDraftItemRequestEvent(PlayFabRequestEvent<PublishDraftItemRequest> value) { }

	public void add_OnEconomyPublishDraftItemResultEvent(PlayFabResultEvent<PublishDraftItemResponse> value) { }

	public void add_OnEconomyPurchaseInventoryItemsRequestEvent(PlayFabRequestEvent<PurchaseInventoryItemsRequest> value) { }

	public void add_OnEconomyPurchaseInventoryItemsResultEvent(PlayFabResultEvent<PurchaseInventoryItemsResponse> value) { }

	public void add_OnEconomyRedeemAppleAppStoreInventoryItemsRequestEvent(PlayFabRequestEvent<RedeemAppleAppStoreInventoryItemsRequest> value) { }

	public void add_OnEconomyRedeemAppleAppStoreInventoryItemsResultEvent(PlayFabResultEvent<RedeemAppleAppStoreInventoryItemsResponse> value) { }

	public void add_OnEconomyRedeemAppleAppStoreWithJwsInventoryItemsRequestEvent(PlayFabRequestEvent<RedeemAppleAppStoreWithJwsInventoryItemsRequest> value) { }

	public void add_OnEconomyRedeemAppleAppStoreWithJwsInventoryItemsResultEvent(PlayFabResultEvent<RedeemAppleAppStoreWithJwsInventoryItemsResponse> value) { }

	public void add_OnEconomyRedeemGooglePlayInventoryItemsRequestEvent(PlayFabRequestEvent<RedeemGooglePlayInventoryItemsRequest> value) { }

	public void add_OnEconomyRedeemGooglePlayInventoryItemsResultEvent(PlayFabResultEvent<RedeemGooglePlayInventoryItemsResponse> value) { }

	public void add_OnEconomyRedeemMicrosoftStoreInventoryItemsRequestEvent(PlayFabRequestEvent<RedeemMicrosoftStoreInventoryItemsRequest> value) { }

	public void add_OnEconomyRedeemMicrosoftStoreInventoryItemsResultEvent(PlayFabResultEvent<RedeemMicrosoftStoreInventoryItemsResponse> value) { }

	public void add_OnEconomyRedeemNintendoEShopInventoryItemsRequestEvent(PlayFabRequestEvent<RedeemNintendoEShopInventoryItemsRequest> value) { }

	public void add_OnEconomyRedeemNintendoEShopInventoryItemsResultEvent(PlayFabResultEvent<RedeemNintendoEShopInventoryItemsResponse> value) { }

	public void add_OnEconomyRedeemPlayStationStoreInventoryItemsRequestEvent(PlayFabRequestEvent<RedeemPlayStationStoreInventoryItemsRequest> value) { }

	public void add_OnEconomyRedeemPlayStationStoreInventoryItemsResultEvent(PlayFabResultEvent<RedeemPlayStationStoreInventoryItemsResponse> value) { }

	public void add_OnEconomyRedeemSteamInventoryItemsRequestEvent(PlayFabRequestEvent<RedeemSteamInventoryItemsRequest> value) { }

	public void add_OnEconomyRedeemSteamInventoryItemsResultEvent(PlayFabResultEvent<RedeemSteamInventoryItemsResponse> value) { }

	public void add_OnEconomyReportItemRequestEvent(PlayFabRequestEvent<ReportItemRequest> value) { }

	public void add_OnEconomyReportItemResultEvent(PlayFabResultEvent<ReportItemResponse> value) { }

	public void add_OnEconomyReportItemReviewRequestEvent(PlayFabRequestEvent<ReportItemReviewRequest> value) { }

	public void add_OnEconomyReportItemReviewResultEvent(PlayFabResultEvent<ReportItemReviewResponse> value) { }

	public void add_OnEconomyReviewItemRequestEvent(PlayFabRequestEvent<ReviewItemRequest> value) { }

	public void add_OnEconomyReviewItemResultEvent(PlayFabResultEvent<ReviewItemResponse> value) { }

	public void add_OnEconomySearchItemsRequestEvent(PlayFabRequestEvent<SearchItemsRequest> value) { }

	public void add_OnEconomySearchItemsResultEvent(PlayFabResultEvent<SearchItemsResponse> value) { }

	public void add_OnEconomySetItemModerationStateRequestEvent(PlayFabRequestEvent<SetItemModerationStateRequest> value) { }

	public void add_OnEconomySetItemModerationStateResultEvent(PlayFabResultEvent<SetItemModerationStateResponse> value) { }

	public void add_OnEconomySubmitItemReviewVoteRequestEvent(PlayFabRequestEvent<SubmitItemReviewVoteRequest> value) { }

	public void add_OnEconomySubmitItemReviewVoteResultEvent(PlayFabResultEvent<SubmitItemReviewVoteResponse> value) { }

	public void add_OnEconomySubtractInventoryItemsRequestEvent(PlayFabRequestEvent<SubtractInventoryItemsRequest> value) { }

	public void add_OnEconomySubtractInventoryItemsResultEvent(PlayFabResultEvent<SubtractInventoryItemsResponse> value) { }

	public void add_OnEconomyTakedownItemReviewsRequestEvent(PlayFabRequestEvent<TakedownItemReviewsRequest> value) { }

	public void add_OnEconomyTakedownItemReviewsResultEvent(PlayFabResultEvent<TakedownItemReviewsResponse> value) { }

	public void add_OnEconomyTransferInventoryItemsRequestEvent(PlayFabRequestEvent<TransferInventoryItemsRequest> value) { }

	public void add_OnEconomyTransferInventoryItemsResultEvent(PlayFabResultEvent<TransferInventoryItemsResponse> value) { }

	public void add_OnEconomyUpdateCatalogConfigRequestEvent(PlayFabRequestEvent<UpdateCatalogConfigRequest> value) { }

	public void add_OnEconomyUpdateCatalogConfigResultEvent(PlayFabResultEvent<UpdateCatalogConfigResponse> value) { }

	public void add_OnEconomyUpdateDraftItemRequestEvent(PlayFabRequestEvent<UpdateDraftItemRequest> value) { }

	public void add_OnEconomyUpdateDraftItemResultEvent(PlayFabResultEvent<UpdateDraftItemResponse> value) { }

	public void add_OnEconomyUpdateInventoryItemsRequestEvent(PlayFabRequestEvent<UpdateInventoryItemsRequest> value) { }

	public void add_OnEconomyUpdateInventoryItemsResultEvent(PlayFabResultEvent<UpdateInventoryItemsResponse> value) { }

	public void add_OnEventsCreateTelemetryKeyRequestEvent(PlayFabRequestEvent<CreateTelemetryKeyRequest> value) { }

	public void add_OnEventsCreateTelemetryKeyResultEvent(PlayFabResultEvent<CreateTelemetryKeyResponse> value) { }

	public void add_OnEventsDeleteDataConnectionRequestEvent(PlayFabRequestEvent<DeleteDataConnectionRequest> value) { }

	public void add_OnEventsDeleteDataConnectionResultEvent(PlayFabResultEvent<DeleteDataConnectionResponse> value) { }

	public void add_OnEventsDeleteTelemetryKeyRequestEvent(PlayFabRequestEvent<DeleteTelemetryKeyRequest> value) { }

	public void add_OnEventsDeleteTelemetryKeyResultEvent(PlayFabResultEvent<DeleteTelemetryKeyResponse> value) { }

	public void add_OnEventsGetDataConnectionRequestEvent(PlayFabRequestEvent<GetDataConnectionRequest> value) { }

	public void add_OnEventsGetDataConnectionResultEvent(PlayFabResultEvent<GetDataConnectionResponse> value) { }

	public void add_OnEventsGetTelemetryKeyRequestEvent(PlayFabRequestEvent<GetTelemetryKeyRequest> value) { }

	public void add_OnEventsGetTelemetryKeyResultEvent(PlayFabResultEvent<GetTelemetryKeyResponse> value) { }

	public void add_OnEventsListDataConnectionsRequestEvent(PlayFabRequestEvent<ListDataConnectionsRequest> value) { }

	public void add_OnEventsListDataConnectionsResultEvent(PlayFabResultEvent<ListDataConnectionsResponse> value) { }

	public void add_OnEventsListTelemetryKeysRequestEvent(PlayFabRequestEvent<ListTelemetryKeysRequest> value) { }

	public void add_OnEventsListTelemetryKeysResultEvent(PlayFabResultEvent<ListTelemetryKeysResponse> value) { }

	public void add_OnEventsSetDataConnectionActiveRequestEvent(PlayFabRequestEvent<SetDataConnectionActiveRequest> value) { }

	public void add_OnEventsSetDataConnectionActiveResultEvent(PlayFabResultEvent<SetDataConnectionActiveResponse> value) { }

	public void add_OnEventsSetDataConnectionRequestEvent(PlayFabRequestEvent<SetDataConnectionRequest> value) { }

	public void add_OnEventsSetDataConnectionResultEvent(PlayFabResultEvent<SetDataConnectionResponse> value) { }

	public void add_OnEventsSetTelemetryKeyActiveRequestEvent(PlayFabRequestEvent<SetTelemetryKeyActiveRequest> value) { }

	public void add_OnEventsSetTelemetryKeyActiveResultEvent(PlayFabResultEvent<SetTelemetryKeyActiveResponse> value) { }

	public void add_OnEventsWriteEventsRequestEvent(PlayFabRequestEvent<WriteEventsRequest> value) { }

	public void add_OnEventsWriteEventsResultEvent(PlayFabResultEvent<WriteEventsResponse> value) { }

	public void add_OnEventsWriteTelemetryEventsRequestEvent(PlayFabRequestEvent<WriteEventsRequest> value) { }

	public void add_OnEventsWriteTelemetryEventsResultEvent(PlayFabResultEvent<WriteEventsResponse> value) { }

	public void add_OnExecuteCloudScriptRequestEvent(PlayFabRequestEvent<ExecuteCloudScriptRequest> value) { }

	public void add_OnExecuteCloudScriptResultEvent(PlayFabResultEvent<ExecuteCloudScriptResult> value) { }

	public void add_OnExperimentationCreateExclusionGroupRequestEvent(PlayFabRequestEvent<CreateExclusionGroupRequest> value) { }

	public void add_OnExperimentationCreateExclusionGroupResultEvent(PlayFabResultEvent<CreateExclusionGroupResult> value) { }

	public void add_OnExperimentationCreateExperimentRequestEvent(PlayFabRequestEvent<CreateExperimentRequest> value) { }

	public void add_OnExperimentationCreateExperimentResultEvent(PlayFabResultEvent<CreateExperimentResult> value) { }

	public void add_OnExperimentationDeleteExclusionGroupRequestEvent(PlayFabRequestEvent<DeleteExclusionGroupRequest> value) { }

	public void add_OnExperimentationDeleteExclusionGroupResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void add_OnExperimentationDeleteExperimentRequestEvent(PlayFabRequestEvent<DeleteExperimentRequest> value) { }

	public void add_OnExperimentationDeleteExperimentResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void add_OnExperimentationGetExclusionGroupsRequestEvent(PlayFabRequestEvent<GetExclusionGroupsRequest> value) { }

	public void add_OnExperimentationGetExclusionGroupsResultEvent(PlayFabResultEvent<GetExclusionGroupsResult> value) { }

	public void add_OnExperimentationGetExclusionGroupTrafficRequestEvent(PlayFabRequestEvent<GetExclusionGroupTrafficRequest> value) { }

	public void add_OnExperimentationGetExclusionGroupTrafficResultEvent(PlayFabResultEvent<GetExclusionGroupTrafficResult> value) { }

	public void add_OnExperimentationGetExperimentsRequestEvent(PlayFabRequestEvent<GetExperimentsRequest> value) { }

	public void add_OnExperimentationGetExperimentsResultEvent(PlayFabResultEvent<GetExperimentsResult> value) { }

	public void add_OnExperimentationGetLatestScorecardRequestEvent(PlayFabRequestEvent<GetLatestScorecardRequest> value) { }

	public void add_OnExperimentationGetLatestScorecardResultEvent(PlayFabResultEvent<GetLatestScorecardResult> value) { }

	public void add_OnExperimentationGetTreatmentAssignmentRequestEvent(PlayFabRequestEvent<GetTreatmentAssignmentRequest> value) { }

	public void add_OnExperimentationGetTreatmentAssignmentResultEvent(PlayFabResultEvent<GetTreatmentAssignmentResult> value) { }

	public void add_OnExperimentationStartExperimentRequestEvent(PlayFabRequestEvent<StartExperimentRequest> value) { }

	public void add_OnExperimentationStartExperimentResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void add_OnExperimentationStopExperimentRequestEvent(PlayFabRequestEvent<StopExperimentRequest> value) { }

	public void add_OnExperimentationStopExperimentResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void add_OnExperimentationUpdateExclusionGroupRequestEvent(PlayFabRequestEvent<UpdateExclusionGroupRequest> value) { }

	public void add_OnExperimentationUpdateExclusionGroupResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void add_OnExperimentationUpdateExperimentRequestEvent(PlayFabRequestEvent<UpdateExperimentRequest> value) { }

	public void add_OnExperimentationUpdateExperimentResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void add_OnGetAccountInfoRequestEvent(PlayFabRequestEvent<GetAccountInfoRequest> value) { }

	public void add_OnGetAccountInfoResultEvent(PlayFabResultEvent<GetAccountInfoResult> value) { }

	public void add_OnGetAdPlacementsRequestEvent(PlayFabRequestEvent<GetAdPlacementsRequest> value) { }

	public void add_OnGetAdPlacementsResultEvent(PlayFabResultEvent<GetAdPlacementsResult> value) { }

	public void add_OnGetAllUsersCharactersRequestEvent(PlayFabRequestEvent<ListUsersCharactersRequest> value) { }

	public void add_OnGetAllUsersCharactersResultEvent(PlayFabResultEvent<ListUsersCharactersResult> value) { }

	public void add_OnGetCatalogItemsRequestEvent(PlayFabRequestEvent<GetCatalogItemsRequest> value) { }

	public void add_OnGetCatalogItemsResultEvent(PlayFabResultEvent<GetCatalogItemsResult> value) { }

	public void add_OnGetCharacterDataRequestEvent(PlayFabRequestEvent<GetCharacterDataRequest> value) { }

	public void add_OnGetCharacterDataResultEvent(PlayFabResultEvent<GetCharacterDataResult> value) { }

	public void add_OnGetCharacterInventoryRequestEvent(PlayFabRequestEvent<GetCharacterInventoryRequest> value) { }

	public void add_OnGetCharacterInventoryResultEvent(PlayFabResultEvent<GetCharacterInventoryResult> value) { }

	public void add_OnGetCharacterLeaderboardRequestEvent(PlayFabRequestEvent<GetCharacterLeaderboardRequest> value) { }

	public void add_OnGetCharacterLeaderboardResultEvent(PlayFabResultEvent<GetCharacterLeaderboardResult> value) { }

	public void add_OnGetCharacterReadOnlyDataRequestEvent(PlayFabRequestEvent<GetCharacterDataRequest> value) { }

	public void add_OnGetCharacterReadOnlyDataResultEvent(PlayFabResultEvent<GetCharacterDataResult> value) { }

	public void add_OnGetCharacterStatisticsRequestEvent(PlayFabRequestEvent<GetCharacterStatisticsRequest> value) { }

	public void add_OnGetCharacterStatisticsResultEvent(PlayFabResultEvent<GetCharacterStatisticsResult> value) { }

	public void add_OnGetContentDownloadUrlRequestEvent(PlayFabRequestEvent<GetContentDownloadUrlRequest> value) { }

	public void add_OnGetContentDownloadUrlResultEvent(PlayFabResultEvent<GetContentDownloadUrlResult> value) { }

	public void add_OnGetFriendLeaderboardAroundPlayerRequestEvent(PlayFabRequestEvent<GetFriendLeaderboardAroundPlayerRequest> value) { }

	public void add_OnGetFriendLeaderboardAroundPlayerResultEvent(PlayFabResultEvent<GetFriendLeaderboardAroundPlayerResult> value) { }

	public void add_OnGetFriendLeaderboardRequestEvent(PlayFabRequestEvent<GetFriendLeaderboardRequest> value) { }

	public void add_OnGetFriendLeaderboardResultEvent(PlayFabResultEvent<GetLeaderboardResult> value) { }

	public void add_OnGetFriendsListRequestEvent(PlayFabRequestEvent<GetFriendsListRequest> value) { }

	public void add_OnGetFriendsListResultEvent(PlayFabResultEvent<GetFriendsListResult> value) { }

	public void add_OnGetLeaderboardAroundCharacterRequestEvent(PlayFabRequestEvent<GetLeaderboardAroundCharacterRequest> value) { }

	public void add_OnGetLeaderboardAroundCharacterResultEvent(PlayFabResultEvent<GetLeaderboardAroundCharacterResult> value) { }

	public void add_OnGetLeaderboardAroundPlayerRequestEvent(PlayFabRequestEvent<GetLeaderboardAroundPlayerRequest> value) { }

	public void add_OnGetLeaderboardAroundPlayerResultEvent(PlayFabResultEvent<GetLeaderboardAroundPlayerResult> value) { }

	public void add_OnGetLeaderboardForUserCharactersRequestEvent(PlayFabRequestEvent<GetLeaderboardForUsersCharactersRequest> value) { }

	public void add_OnGetLeaderboardForUserCharactersResultEvent(PlayFabResultEvent<GetLeaderboardForUsersCharactersResult> value) { }

	public void add_OnGetLeaderboardRequestEvent(PlayFabRequestEvent<GetLeaderboardRequest> value) { }

	public void add_OnGetLeaderboardResultEvent(PlayFabResultEvent<GetLeaderboardResult> value) { }

	public void add_OnGetPaymentTokenRequestEvent(PlayFabRequestEvent<GetPaymentTokenRequest> value) { }

	public void add_OnGetPaymentTokenResultEvent(PlayFabResultEvent<GetPaymentTokenResult> value) { }

	public void add_OnGetPhotonAuthenticationTokenRequestEvent(PlayFabRequestEvent<GetPhotonAuthenticationTokenRequest> value) { }

	public void add_OnGetPhotonAuthenticationTokenResultEvent(PlayFabResultEvent<GetPhotonAuthenticationTokenResult> value) { }

	public void add_OnGetPlayerCombinedInfoRequestEvent(PlayFabRequestEvent<GetPlayerCombinedInfoRequest> value) { }

	public void add_OnGetPlayerCombinedInfoResultEvent(PlayFabResultEvent<GetPlayerCombinedInfoResult> value) { }

	public void add_OnGetPlayerCustomPropertyRequestEvent(PlayFabRequestEvent<GetPlayerCustomPropertyRequest> value) { }

	public void add_OnGetPlayerCustomPropertyResultEvent(PlayFabResultEvent<GetPlayerCustomPropertyResult> value) { }

	public void add_OnGetPlayerProfileRequestEvent(PlayFabRequestEvent<GetPlayerProfileRequest> value) { }

	public void add_OnGetPlayerProfileResultEvent(PlayFabResultEvent<GetPlayerProfileResult> value) { }

	public void add_OnGetPlayerSegmentsRequestEvent(PlayFabRequestEvent<GetPlayerSegmentsRequest> value) { }

	public void add_OnGetPlayerSegmentsResultEvent(PlayFabResultEvent<GetPlayerSegmentsResult> value) { }

	public void add_OnGetPlayerStatisticsRequestEvent(PlayFabRequestEvent<GetPlayerStatisticsRequest> value) { }

	public void add_OnGetPlayerStatisticsResultEvent(PlayFabResultEvent<GetPlayerStatisticsResult> value) { }

	public void add_OnGetPlayerStatisticVersionsRequestEvent(PlayFabRequestEvent<GetPlayerStatisticVersionsRequest> value) { }

	public void add_OnGetPlayerStatisticVersionsResultEvent(PlayFabResultEvent<GetPlayerStatisticVersionsResult> value) { }

	public void add_OnGetPlayerTagsRequestEvent(PlayFabRequestEvent<GetPlayerTagsRequest> value) { }

	public void add_OnGetPlayerTagsResultEvent(PlayFabResultEvent<GetPlayerTagsResult> value) { }

	public void add_OnGetPlayerTradesRequestEvent(PlayFabRequestEvent<GetPlayerTradesRequest> value) { }

	public void add_OnGetPlayerTradesResultEvent(PlayFabResultEvent<GetPlayerTradesResponse> value) { }

	public void add_OnGetPlayFabIDsFromBattleNetAccountIdsRequestEvent(PlayFabRequestEvent<GetPlayFabIDsFromBattleNetAccountIdsRequest> value) { }

	public void add_OnGetPlayFabIDsFromBattleNetAccountIdsResultEvent(PlayFabResultEvent<GetPlayFabIDsFromBattleNetAccountIdsResult> value) { }

	public void add_OnGetPlayFabIDsFromFacebookIDsRequestEvent(PlayFabRequestEvent<GetPlayFabIDsFromFacebookIDsRequest> value) { }

	public void add_OnGetPlayFabIDsFromFacebookIDsResultEvent(PlayFabResultEvent<GetPlayFabIDsFromFacebookIDsResult> value) { }

	public void add_OnGetPlayFabIDsFromFacebookInstantGamesIdsRequestEvent(PlayFabRequestEvent<GetPlayFabIDsFromFacebookInstantGamesIdsRequest> value) { }

	public void add_OnGetPlayFabIDsFromFacebookInstantGamesIdsResultEvent(PlayFabResultEvent<GetPlayFabIDsFromFacebookInstantGamesIdsResult> value) { }

	public void add_OnGetPlayFabIDsFromGameCenterIDsRequestEvent(PlayFabRequestEvent<GetPlayFabIDsFromGameCenterIDsRequest> value) { }

	public void add_OnGetPlayFabIDsFromGameCenterIDsResultEvent(PlayFabResultEvent<GetPlayFabIDsFromGameCenterIDsResult> value) { }

	public void add_OnGetPlayFabIDsFromGenericIDsRequestEvent(PlayFabRequestEvent<GetPlayFabIDsFromGenericIDsRequest> value) { }

	public void add_OnGetPlayFabIDsFromGenericIDsResultEvent(PlayFabResultEvent<GetPlayFabIDsFromGenericIDsResult> value) { }

	public void add_OnGetPlayFabIDsFromGoogleIDsRequestEvent(PlayFabRequestEvent<GetPlayFabIDsFromGoogleIDsRequest> value) { }

	public void add_OnGetPlayFabIDsFromGoogleIDsResultEvent(PlayFabResultEvent<GetPlayFabIDsFromGoogleIDsResult> value) { }

	public void add_OnGetPlayFabIDsFromGooglePlayGamesPlayerIDsRequestEvent(PlayFabRequestEvent<GetPlayFabIDsFromGooglePlayGamesPlayerIDsRequest> value) { }

	public void add_OnGetPlayFabIDsFromGooglePlayGamesPlayerIDsResultEvent(PlayFabResultEvent<GetPlayFabIDsFromGooglePlayGamesPlayerIDsResult> value) { }

	public void add_OnGetPlayFabIDsFromKongregateIDsRequestEvent(PlayFabRequestEvent<GetPlayFabIDsFromKongregateIDsRequest> value) { }

	public void add_OnGetPlayFabIDsFromKongregateIDsResultEvent(PlayFabResultEvent<GetPlayFabIDsFromKongregateIDsResult> value) { }

	public void add_OnGetPlayFabIDsFromNintendoServiceAccountIdsRequestEvent(PlayFabRequestEvent<GetPlayFabIDsFromNintendoServiceAccountIdsRequest> value) { }

	public void add_OnGetPlayFabIDsFromNintendoServiceAccountIdsResultEvent(PlayFabResultEvent<GetPlayFabIDsFromNintendoServiceAccountIdsResult> value) { }

	public void add_OnGetPlayFabIDsFromNintendoSwitchDeviceIdsRequestEvent(PlayFabRequestEvent<GetPlayFabIDsFromNintendoSwitchDeviceIdsRequest> value) { }

	public void add_OnGetPlayFabIDsFromNintendoSwitchDeviceIdsResultEvent(PlayFabResultEvent<GetPlayFabIDsFromNintendoSwitchDeviceIdsResult> value) { }

	public void add_OnGetPlayFabIDsFromOpenIdSubjectIdentifiersRequestEvent(PlayFabRequestEvent<GetPlayFabIDsFromOpenIdsRequest> value) { }

	public void add_OnGetPlayFabIDsFromOpenIdSubjectIdentifiersResultEvent(PlayFabResultEvent<GetPlayFabIDsFromOpenIdsResult> value) { }

	public void add_OnGetPlayFabIDsFromPSNAccountIDsRequestEvent(PlayFabRequestEvent<GetPlayFabIDsFromPSNAccountIDsRequest> value) { }

	public void add_OnGetPlayFabIDsFromPSNAccountIDsResultEvent(PlayFabResultEvent<GetPlayFabIDsFromPSNAccountIDsResult> value) { }

	public void add_OnGetPlayFabIDsFromPSNOnlineIDsRequestEvent(PlayFabRequestEvent<GetPlayFabIDsFromPSNOnlineIDsRequest> value) { }

	public void add_OnGetPlayFabIDsFromPSNOnlineIDsResultEvent(PlayFabResultEvent<GetPlayFabIDsFromPSNOnlineIDsResult> value) { }

	public void add_OnGetPlayFabIDsFromSteamIDsRequestEvent(PlayFabRequestEvent<GetPlayFabIDsFromSteamIDsRequest> value) { }

	public void add_OnGetPlayFabIDsFromSteamIDsResultEvent(PlayFabResultEvent<GetPlayFabIDsFromSteamIDsResult> value) { }

	public void add_OnGetPlayFabIDsFromSteamNamesRequestEvent(PlayFabRequestEvent<GetPlayFabIDsFromSteamNamesRequest> value) { }

	public void add_OnGetPlayFabIDsFromSteamNamesResultEvent(PlayFabResultEvent<GetPlayFabIDsFromSteamNamesResult> value) { }

	public void add_OnGetPlayFabIDsFromTwitchIDsRequestEvent(PlayFabRequestEvent<GetPlayFabIDsFromTwitchIDsRequest> value) { }

	public void add_OnGetPlayFabIDsFromTwitchIDsResultEvent(PlayFabResultEvent<GetPlayFabIDsFromTwitchIDsResult> value) { }

	public void add_OnGetPlayFabIDsFromXboxLiveIDsRequestEvent(PlayFabRequestEvent<GetPlayFabIDsFromXboxLiveIDsRequest> value) { }

	public void add_OnGetPlayFabIDsFromXboxLiveIDsResultEvent(PlayFabResultEvent<GetPlayFabIDsFromXboxLiveIDsResult> value) { }

	public void add_OnGetPublisherDataRequestEvent(PlayFabRequestEvent<GetPublisherDataRequest> value) { }

	public void add_OnGetPublisherDataResultEvent(PlayFabResultEvent<GetPublisherDataResult> value) { }

	public void add_OnGetPurchaseRequestEvent(PlayFabRequestEvent<GetPurchaseRequest> value) { }

	public void add_OnGetPurchaseResultEvent(PlayFabResultEvent<GetPurchaseResult> value) { }

	public void add_OnGetSharedGroupDataRequestEvent(PlayFabRequestEvent<GetSharedGroupDataRequest> value) { }

	public void add_OnGetSharedGroupDataResultEvent(PlayFabResultEvent<GetSharedGroupDataResult> value) { }

	public void add_OnGetStoreItemsRequestEvent(PlayFabRequestEvent<GetStoreItemsRequest> value) { }

	public void add_OnGetStoreItemsResultEvent(PlayFabResultEvent<GetStoreItemsResult> value) { }

	public void add_OnGetTimeRequestEvent(PlayFabRequestEvent<GetTimeRequest> value) { }

	public void add_OnGetTimeResultEvent(PlayFabResultEvent<GetTimeResult> value) { }

	public void add_OnGetTitleDataRequestEvent(PlayFabRequestEvent<GetTitleDataRequest> value) { }

	public void add_OnGetTitleDataResultEvent(PlayFabResultEvent<GetTitleDataResult> value) { }

	public void add_OnGetTitleNewsRequestEvent(PlayFabRequestEvent<GetTitleNewsRequest> value) { }

	public void add_OnGetTitleNewsResultEvent(PlayFabResultEvent<GetTitleNewsResult> value) { }

	public void add_OnGetTitlePublicKeyRequestEvent(PlayFabRequestEvent<GetTitlePublicKeyRequest> value) { }

	public void add_OnGetTitlePublicKeyResultEvent(PlayFabResultEvent<GetTitlePublicKeyResult> value) { }

	public void add_OnGetTradeStatusRequestEvent(PlayFabRequestEvent<GetTradeStatusRequest> value) { }

	public void add_OnGetTradeStatusResultEvent(PlayFabResultEvent<GetTradeStatusResponse> value) { }

	public void add_OnGetUserDataRequestEvent(PlayFabRequestEvent<GetUserDataRequest> value) { }

	public void add_OnGetUserDataResultEvent(PlayFabResultEvent<GetUserDataResult> value) { }

	public void add_OnGetUserInventoryRequestEvent(PlayFabRequestEvent<GetUserInventoryRequest> value) { }

	public void add_OnGetUserInventoryResultEvent(PlayFabResultEvent<GetUserInventoryResult> value) { }

	public void add_OnGetUserPublisherDataRequestEvent(PlayFabRequestEvent<GetUserDataRequest> value) { }

	public void add_OnGetUserPublisherDataResultEvent(PlayFabResultEvent<GetUserDataResult> value) { }

	public void add_OnGetUserPublisherReadOnlyDataRequestEvent(PlayFabRequestEvent<GetUserDataRequest> value) { }

	public void add_OnGetUserPublisherReadOnlyDataResultEvent(PlayFabResultEvent<GetUserDataResult> value) { }

	public void add_OnGetUserReadOnlyDataRequestEvent(PlayFabRequestEvent<GetUserDataRequest> value) { }

	public void add_OnGetUserReadOnlyDataResultEvent(PlayFabResultEvent<GetUserDataResult> value) { }

	public void add_OnGlobalErrorEvent(PlayFabErrorEvent value) { }

	public void add_OnGrantCharacterToUserRequestEvent(PlayFabRequestEvent<GrantCharacterToUserRequest> value) { }

	public void add_OnGrantCharacterToUserResultEvent(PlayFabResultEvent<GrantCharacterToUserResult> value) { }

	public void add_OnGroupsAcceptGroupApplicationRequestEvent(PlayFabRequestEvent<AcceptGroupApplicationRequest> value) { }

	public void add_OnGroupsAcceptGroupApplicationResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void add_OnGroupsAcceptGroupInvitationRequestEvent(PlayFabRequestEvent<AcceptGroupInvitationRequest> value) { }

	public void add_OnGroupsAcceptGroupInvitationResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void add_OnGroupsAddMembersRequestEvent(PlayFabRequestEvent<AddMembersRequest> value) { }

	public void add_OnGroupsAddMembersResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void add_OnGroupsApplyToGroupRequestEvent(PlayFabRequestEvent<ApplyToGroupRequest> value) { }

	public void add_OnGroupsApplyToGroupResultEvent(PlayFabResultEvent<ApplyToGroupResponse> value) { }

	public void add_OnGroupsBlockEntityRequestEvent(PlayFabRequestEvent<BlockEntityRequest> value) { }

	public void add_OnGroupsBlockEntityResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void add_OnGroupsChangeMemberRoleRequestEvent(PlayFabRequestEvent<ChangeMemberRoleRequest> value) { }

	public void add_OnGroupsChangeMemberRoleResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void add_OnGroupsCreateGroupRequestEvent(PlayFabRequestEvent<CreateGroupRequest> value) { }

	public void add_OnGroupsCreateGroupResultEvent(PlayFabResultEvent<CreateGroupResponse> value) { }

	public void add_OnGroupsCreateRoleRequestEvent(PlayFabRequestEvent<CreateGroupRoleRequest> value) { }

	public void add_OnGroupsCreateRoleResultEvent(PlayFabResultEvent<CreateGroupRoleResponse> value) { }

	public void add_OnGroupsDeleteGroupRequestEvent(PlayFabRequestEvent<DeleteGroupRequest> value) { }

	public void add_OnGroupsDeleteGroupResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void add_OnGroupsDeleteRoleRequestEvent(PlayFabRequestEvent<DeleteRoleRequest> value) { }

	public void add_OnGroupsDeleteRoleResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void add_OnGroupsGetGroupRequestEvent(PlayFabRequestEvent<GetGroupRequest> value) { }

	public void add_OnGroupsGetGroupResultEvent(PlayFabResultEvent<GetGroupResponse> value) { }

	public void add_OnGroupsInviteToGroupRequestEvent(PlayFabRequestEvent<InviteToGroupRequest> value) { }

	public void add_OnGroupsInviteToGroupResultEvent(PlayFabResultEvent<InviteToGroupResponse> value) { }

	public void add_OnGroupsIsMemberRequestEvent(PlayFabRequestEvent<IsMemberRequest> value) { }

	public void add_OnGroupsIsMemberResultEvent(PlayFabResultEvent<IsMemberResponse> value) { }

	public void add_OnGroupsListGroupApplicationsRequestEvent(PlayFabRequestEvent<ListGroupApplicationsRequest> value) { }

	public void add_OnGroupsListGroupApplicationsResultEvent(PlayFabResultEvent<ListGroupApplicationsResponse> value) { }

	public void add_OnGroupsListGroupBlocksRequestEvent(PlayFabRequestEvent<ListGroupBlocksRequest> value) { }

	public void add_OnGroupsListGroupBlocksResultEvent(PlayFabResultEvent<ListGroupBlocksResponse> value) { }

	public void add_OnGroupsListGroupInvitationsRequestEvent(PlayFabRequestEvent<ListGroupInvitationsRequest> value) { }

	public void add_OnGroupsListGroupInvitationsResultEvent(PlayFabResultEvent<ListGroupInvitationsResponse> value) { }

	public void add_OnGroupsListGroupMembersRequestEvent(PlayFabRequestEvent<ListGroupMembersRequest> value) { }

	public void add_OnGroupsListGroupMembersResultEvent(PlayFabResultEvent<ListGroupMembersResponse> value) { }

	public void add_OnGroupsListMembershipOpportunitiesRequestEvent(PlayFabRequestEvent<ListMembershipOpportunitiesRequest> value) { }

	public void add_OnGroupsListMembershipOpportunitiesResultEvent(PlayFabResultEvent<ListMembershipOpportunitiesResponse> value) { }

	public void add_OnGroupsListMembershipRequestEvent(PlayFabRequestEvent<ListMembershipRequest> value) { }

	public void add_OnGroupsListMembershipResultEvent(PlayFabResultEvent<ListMembershipResponse> value) { }

	public void add_OnGroupsRemoveGroupApplicationRequestEvent(PlayFabRequestEvent<RemoveGroupApplicationRequest> value) { }

	public void add_OnGroupsRemoveGroupApplicationResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void add_OnGroupsRemoveGroupInvitationRequestEvent(PlayFabRequestEvent<RemoveGroupInvitationRequest> value) { }

	public void add_OnGroupsRemoveGroupInvitationResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void add_OnGroupsRemoveMembersRequestEvent(PlayFabRequestEvent<RemoveMembersRequest> value) { }

	public void add_OnGroupsRemoveMembersResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void add_OnGroupsUnblockEntityRequestEvent(PlayFabRequestEvent<UnblockEntityRequest> value) { }

	public void add_OnGroupsUnblockEntityResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void add_OnGroupsUpdateGroupRequestEvent(PlayFabRequestEvent<UpdateGroupRequest> value) { }

	public void add_OnGroupsUpdateGroupResultEvent(PlayFabResultEvent<UpdateGroupResponse> value) { }

	public void add_OnGroupsUpdateRoleRequestEvent(PlayFabRequestEvent<UpdateGroupRoleRequest> value) { }

	public void add_OnGroupsUpdateRoleResultEvent(PlayFabResultEvent<UpdateGroupRoleResponse> value) { }

	public void add_OnInsightsGetDetailsRequestEvent(PlayFabRequestEvent<InsightsEmptyRequest> value) { }

	public void add_OnInsightsGetDetailsResultEvent(PlayFabResultEvent<InsightsGetDetailsResponse> value) { }

	public void add_OnInsightsGetLimitsRequestEvent(PlayFabRequestEvent<InsightsEmptyRequest> value) { }

	public void add_OnInsightsGetLimitsResultEvent(PlayFabResultEvent<InsightsGetLimitsResponse> value) { }

	public void add_OnInsightsGetOperationStatusRequestEvent(PlayFabRequestEvent<InsightsGetOperationStatusRequest> value) { }

	public void add_OnInsightsGetOperationStatusResultEvent(PlayFabResultEvent<InsightsGetOperationStatusResponse> value) { }

	public void add_OnInsightsGetPendingOperationsRequestEvent(PlayFabRequestEvent<InsightsGetPendingOperationsRequest> value) { }

	public void add_OnInsightsGetPendingOperationsResultEvent(PlayFabResultEvent<InsightsGetPendingOperationsResponse> value) { }

	public void add_OnInsightsSetPerformanceRequestEvent(PlayFabRequestEvent<InsightsSetPerformanceRequest> value) { }

	public void add_OnInsightsSetPerformanceResultEvent(PlayFabResultEvent<InsightsOperationResponse> value) { }

	public void add_OnInsightsSetStorageRetentionRequestEvent(PlayFabRequestEvent<InsightsSetStorageRetentionRequest> value) { }

	public void add_OnInsightsSetStorageRetentionResultEvent(PlayFabResultEvent<InsightsOperationResponse> value) { }

	public void add_OnLinkAndroidDeviceIDRequestEvent(PlayFabRequestEvent<LinkAndroidDeviceIDRequest> value) { }

	public void add_OnLinkAndroidDeviceIDResultEvent(PlayFabResultEvent<LinkAndroidDeviceIDResult> value) { }

	public void add_OnLinkAppleRequestEvent(PlayFabRequestEvent<LinkAppleRequest> value) { }

	public void add_OnLinkAppleResultEvent(PlayFabResultEvent<EmptyResult> value) { }

	public void add_OnLinkBattleNetAccountRequestEvent(PlayFabRequestEvent<LinkBattleNetAccountRequest> value) { }

	public void add_OnLinkBattleNetAccountResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void add_OnLinkCustomIDRequestEvent(PlayFabRequestEvent<LinkCustomIDRequest> value) { }

	public void add_OnLinkCustomIDResultEvent(PlayFabResultEvent<LinkCustomIDResult> value) { }

	public void add_OnLinkFacebookAccountRequestEvent(PlayFabRequestEvent<LinkFacebookAccountRequest> value) { }

	public void add_OnLinkFacebookAccountResultEvent(PlayFabResultEvent<LinkFacebookAccountResult> value) { }

	public void add_OnLinkFacebookInstantGamesIdRequestEvent(PlayFabRequestEvent<LinkFacebookInstantGamesIdRequest> value) { }

	public void add_OnLinkFacebookInstantGamesIdResultEvent(PlayFabResultEvent<LinkFacebookInstantGamesIdResult> value) { }

	public void add_OnLinkGameCenterAccountRequestEvent(PlayFabRequestEvent<LinkGameCenterAccountRequest> value) { }

	public void add_OnLinkGameCenterAccountResultEvent(PlayFabResultEvent<LinkGameCenterAccountResult> value) { }

	public void add_OnLinkGoogleAccountRequestEvent(PlayFabRequestEvent<LinkGoogleAccountRequest> value) { }

	public void add_OnLinkGoogleAccountResultEvent(PlayFabResultEvent<LinkGoogleAccountResult> value) { }

	public void add_OnLinkGooglePlayGamesServicesAccountRequestEvent(PlayFabRequestEvent<LinkGooglePlayGamesServicesAccountRequest> value) { }

	public void add_OnLinkGooglePlayGamesServicesAccountResultEvent(PlayFabResultEvent<LinkGooglePlayGamesServicesAccountResult> value) { }

	public void add_OnLinkIOSDeviceIDRequestEvent(PlayFabRequestEvent<LinkIOSDeviceIDRequest> value) { }

	public void add_OnLinkIOSDeviceIDResultEvent(PlayFabResultEvent<LinkIOSDeviceIDResult> value) { }

	public void add_OnLinkKongregateRequestEvent(PlayFabRequestEvent<LinkKongregateAccountRequest> value) { }

	public void add_OnLinkKongregateResultEvent(PlayFabResultEvent<LinkKongregateAccountResult> value) { }

	public void add_OnLinkNintendoServiceAccountRequestEvent(PlayFabRequestEvent<LinkNintendoServiceAccountRequest> value) { }

	public void add_OnLinkNintendoServiceAccountResultEvent(PlayFabResultEvent<EmptyResult> value) { }

	public void add_OnLinkNintendoSwitchDeviceIdRequestEvent(PlayFabRequestEvent<LinkNintendoSwitchDeviceIdRequest> value) { }

	public void add_OnLinkNintendoSwitchDeviceIdResultEvent(PlayFabResultEvent<LinkNintendoSwitchDeviceIdResult> value) { }

	public void add_OnLinkOpenIdConnectRequestEvent(PlayFabRequestEvent<LinkOpenIdConnectRequest> value) { }

	public void add_OnLinkOpenIdConnectResultEvent(PlayFabResultEvent<EmptyResult> value) { }

	public void add_OnLinkPSNAccountRequestEvent(PlayFabRequestEvent<LinkPSNAccountRequest> value) { }

	public void add_OnLinkPSNAccountResultEvent(PlayFabResultEvent<LinkPSNAccountResult> value) { }

	public void add_OnLinkSteamAccountRequestEvent(PlayFabRequestEvent<LinkSteamAccountRequest> value) { }

	public void add_OnLinkSteamAccountResultEvent(PlayFabResultEvent<LinkSteamAccountResult> value) { }

	public void add_OnLinkTwitchRequestEvent(PlayFabRequestEvent<LinkTwitchAccountRequest> value) { }

	public void add_OnLinkTwitchResultEvent(PlayFabResultEvent<LinkTwitchAccountResult> value) { }

	public void add_OnLinkXboxAccountRequestEvent(PlayFabRequestEvent<LinkXboxAccountRequest> value) { }

	public void add_OnLinkXboxAccountResultEvent(PlayFabResultEvent<LinkXboxAccountResult> value) { }

	public void add_OnListPlayerCustomPropertiesRequestEvent(PlayFabRequestEvent<ListPlayerCustomPropertiesRequest> value) { }

	public void add_OnListPlayerCustomPropertiesResultEvent(PlayFabResultEvent<ListPlayerCustomPropertiesResult> value) { }

	public void add_OnLocalizationGetLanguageListRequestEvent(PlayFabRequestEvent<GetLanguageListRequest> value) { }

	public void add_OnLocalizationGetLanguageListResultEvent(PlayFabResultEvent<GetLanguageListResponse> value) { }

	public void add_OnLoginResultEvent(PlayFabResultEvent<LoginResult> value) { }

	public void add_OnLoginWithAndroidDeviceIDRequestEvent(PlayFabRequestEvent<LoginWithAndroidDeviceIDRequest> value) { }

	public void add_OnLoginWithAppleRequestEvent(PlayFabRequestEvent<LoginWithAppleRequest> value) { }

	public void add_OnLoginWithBattleNetRequestEvent(PlayFabRequestEvent<LoginWithBattleNetRequest> value) { }

	public void add_OnLoginWithCustomIDRequestEvent(PlayFabRequestEvent<LoginWithCustomIDRequest> value) { }

	public void add_OnLoginWithEmailAddressRequestEvent(PlayFabRequestEvent<LoginWithEmailAddressRequest> value) { }

	public void add_OnLoginWithFacebookInstantGamesIdRequestEvent(PlayFabRequestEvent<LoginWithFacebookInstantGamesIdRequest> value) { }

	public void add_OnLoginWithFacebookRequestEvent(PlayFabRequestEvent<LoginWithFacebookRequest> value) { }

	public void add_OnLoginWithGameCenterRequestEvent(PlayFabRequestEvent<LoginWithGameCenterRequest> value) { }

	public void add_OnLoginWithGoogleAccountRequestEvent(PlayFabRequestEvent<LoginWithGoogleAccountRequest> value) { }

	public void add_OnLoginWithGooglePlayGamesServicesRequestEvent(PlayFabRequestEvent<LoginWithGooglePlayGamesServicesRequest> value) { }

	public void add_OnLoginWithIOSDeviceIDRequestEvent(PlayFabRequestEvent<LoginWithIOSDeviceIDRequest> value) { }

	public void add_OnLoginWithKongregateRequestEvent(PlayFabRequestEvent<LoginWithKongregateRequest> value) { }

	public void add_OnLoginWithNintendoServiceAccountRequestEvent(PlayFabRequestEvent<LoginWithNintendoServiceAccountRequest> value) { }

	public void add_OnLoginWithNintendoSwitchDeviceIdRequestEvent(PlayFabRequestEvent<LoginWithNintendoSwitchDeviceIdRequest> value) { }

	public void add_OnLoginWithOpenIdConnectRequestEvent(PlayFabRequestEvent<LoginWithOpenIdConnectRequest> value) { }

	public void add_OnLoginWithPlayFabRequestEvent(PlayFabRequestEvent<LoginWithPlayFabRequest> value) { }

	public void add_OnLoginWithPSNRequestEvent(PlayFabRequestEvent<LoginWithPSNRequest> value) { }

	public void add_OnLoginWithSteamRequestEvent(PlayFabRequestEvent<LoginWithSteamRequest> value) { }

	public void add_OnLoginWithTwitchRequestEvent(PlayFabRequestEvent<LoginWithTwitchRequest> value) { }

	public void add_OnLoginWithXboxRequestEvent(PlayFabRequestEvent<LoginWithXboxRequest> value) { }

	public void add_OnMultiplayerCancelAllMatchmakingTicketsForPlayerRequestEvent(PlayFabRequestEvent<CancelAllMatchmakingTicketsForPlayerRequest> value) { }

	public void add_OnMultiplayerCancelAllMatchmakingTicketsForPlayerResultEvent(PlayFabResultEvent<CancelAllMatchmakingTicketsForPlayerResult> value) { }

	public void add_OnMultiplayerCancelAllServerBackfillTicketsForPlayerRequestEvent(PlayFabRequestEvent<CancelAllServerBackfillTicketsForPlayerRequest> value) { }

	public void add_OnMultiplayerCancelAllServerBackfillTicketsForPlayerResultEvent(PlayFabResultEvent<CancelAllServerBackfillTicketsForPlayerResult> value) { }

	public void add_OnMultiplayerCancelMatchmakingTicketRequestEvent(PlayFabRequestEvent<CancelMatchmakingTicketRequest> value) { }

	public void add_OnMultiplayerCancelMatchmakingTicketResultEvent(PlayFabResultEvent<CancelMatchmakingTicketResult> value) { }

	public void add_OnMultiplayerCancelServerBackfillTicketRequestEvent(PlayFabRequestEvent<CancelServerBackfillTicketRequest> value) { }

	public void add_OnMultiplayerCancelServerBackfillTicketResultEvent(PlayFabResultEvent<CancelServerBackfillTicketResult> value) { }

	public void add_OnMultiplayerCreateBuildAliasRequestEvent(PlayFabRequestEvent<CreateBuildAliasRequest> value) { }

	public void add_OnMultiplayerCreateBuildAliasResultEvent(PlayFabResultEvent<BuildAliasDetailsResponse> value) { }

	public void add_OnMultiplayerCreateBuildWithCustomContainerRequestEvent(PlayFabRequestEvent<CreateBuildWithCustomContainerRequest> value) { }

	public void add_OnMultiplayerCreateBuildWithCustomContainerResultEvent(PlayFabResultEvent<CreateBuildWithCustomContainerResponse> value) { }

	public void add_OnMultiplayerCreateBuildWithManagedContainerRequestEvent(PlayFabRequestEvent<CreateBuildWithManagedContainerRequest> value) { }

	public void add_OnMultiplayerCreateBuildWithManagedContainerResultEvent(PlayFabResultEvent<CreateBuildWithManagedContainerResponse> value) { }

	public void add_OnMultiplayerCreateBuildWithProcessBasedServerRequestEvent(PlayFabRequestEvent<CreateBuildWithProcessBasedServerRequest> value) { }

	public void add_OnMultiplayerCreateBuildWithProcessBasedServerResultEvent(PlayFabResultEvent<CreateBuildWithProcessBasedServerResponse> value) { }

	public void add_OnMultiplayerCreateLobbyRequestEvent(PlayFabRequestEvent<CreateLobbyRequest> value) { }

	public void add_OnMultiplayerCreateLobbyResultEvent(PlayFabResultEvent<CreateLobbyResult> value) { }

	public void add_OnMultiplayerCreateMatchmakingTicketRequestEvent(PlayFabRequestEvent<CreateMatchmakingTicketRequest> value) { }

	public void add_OnMultiplayerCreateMatchmakingTicketResultEvent(PlayFabResultEvent<CreateMatchmakingTicketResult> value) { }

	public void add_OnMultiplayerCreateRemoteUserRequestEvent(PlayFabRequestEvent<CreateRemoteUserRequest> value) { }

	public void add_OnMultiplayerCreateRemoteUserResultEvent(PlayFabResultEvent<CreateRemoteUserResponse> value) { }

	public void add_OnMultiplayerCreateServerBackfillTicketRequestEvent(PlayFabRequestEvent<CreateServerBackfillTicketRequest> value) { }

	public void add_OnMultiplayerCreateServerBackfillTicketResultEvent(PlayFabResultEvent<CreateServerBackfillTicketResult> value) { }

	public void add_OnMultiplayerCreateServerMatchmakingTicketRequestEvent(PlayFabRequestEvent<CreateServerMatchmakingTicketRequest> value) { }

	public void add_OnMultiplayerCreateServerMatchmakingTicketResultEvent(PlayFabResultEvent<CreateMatchmakingTicketResult> value) { }

	public void add_OnMultiplayerCreateTitleMultiplayerServersQuotaChangeRequestEvent(PlayFabRequestEvent<CreateTitleMultiplayerServersQuotaChangeRequest> value) { }

	public void add_OnMultiplayerCreateTitleMultiplayerServersQuotaChangeResultEvent(PlayFabResultEvent<CreateTitleMultiplayerServersQuotaChangeResponse> value) { }

	public void add_OnMultiplayerDeleteAssetRequestEvent(PlayFabRequestEvent<DeleteAssetRequest> value) { }

	public void add_OnMultiplayerDeleteAssetResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void add_OnMultiplayerDeleteBuildAliasRequestEvent(PlayFabRequestEvent<DeleteBuildAliasRequest> value) { }

	public void add_OnMultiplayerDeleteBuildAliasResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void add_OnMultiplayerDeleteBuildRegionRequestEvent(PlayFabRequestEvent<DeleteBuildRegionRequest> value) { }

	public void add_OnMultiplayerDeleteBuildRegionResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void add_OnMultiplayerDeleteBuildRequestEvent(PlayFabRequestEvent<DeleteBuildRequest> value) { }

	public void add_OnMultiplayerDeleteBuildResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void add_OnMultiplayerDeleteCertificateRequestEvent(PlayFabRequestEvent<DeleteCertificateRequest> value) { }

	public void add_OnMultiplayerDeleteCertificateResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void add_OnMultiplayerDeleteContainerImageRepositoryRequestEvent(PlayFabRequestEvent<DeleteContainerImageRequest> value) { }

	public void add_OnMultiplayerDeleteContainerImageRepositoryResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void add_OnMultiplayerDeleteLobbyRequestEvent(PlayFabRequestEvent<DeleteLobbyRequest> value) { }

	public void add_OnMultiplayerDeleteLobbyResultEvent(PlayFabResultEvent<LobbyEmptyResult> value) { }

	public void add_OnMultiplayerDeleteRemoteUserRequestEvent(PlayFabRequestEvent<DeleteRemoteUserRequest> value) { }

	public void add_OnMultiplayerDeleteRemoteUserResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void add_OnMultiplayerDeleteSecretRequestEvent(PlayFabRequestEvent<DeleteSecretRequest> value) { }

	public void add_OnMultiplayerDeleteSecretResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void add_OnMultiplayerEnableMultiplayerServersForTitleRequestEvent(PlayFabRequestEvent<EnableMultiplayerServersForTitleRequest> value) { }

	public void add_OnMultiplayerEnableMultiplayerServersForTitleResultEvent(PlayFabResultEvent<EnableMultiplayerServersForTitleResponse> value) { }

	public void add_OnMultiplayerFindFriendLobbiesRequestEvent(PlayFabRequestEvent<FindFriendLobbiesRequest> value) { }

	public void add_OnMultiplayerFindFriendLobbiesResultEvent(PlayFabResultEvent<FindFriendLobbiesResult> value) { }

	public void add_OnMultiplayerFindLobbiesRequestEvent(PlayFabRequestEvent<FindLobbiesRequest> value) { }

	public void add_OnMultiplayerFindLobbiesResultEvent(PlayFabResultEvent<FindLobbiesResult> value) { }

	public void add_OnMultiplayerGetAssetDownloadUrlRequestEvent(PlayFabRequestEvent<GetAssetDownloadUrlRequest> value) { }

	public void add_OnMultiplayerGetAssetDownloadUrlResultEvent(PlayFabResultEvent<GetAssetDownloadUrlResponse> value) { }

	public void add_OnMultiplayerGetAssetUploadUrlRequestEvent(PlayFabRequestEvent<GetAssetUploadUrlRequest> value) { }

	public void add_OnMultiplayerGetAssetUploadUrlResultEvent(PlayFabResultEvent<GetAssetUploadUrlResponse> value) { }

	public void add_OnMultiplayerGetBuildAliasRequestEvent(PlayFabRequestEvent<GetBuildAliasRequest> value) { }

	public void add_OnMultiplayerGetBuildAliasResultEvent(PlayFabResultEvent<BuildAliasDetailsResponse> value) { }

	public void add_OnMultiplayerGetBuildRequestEvent(PlayFabRequestEvent<GetBuildRequest> value) { }

	public void add_OnMultiplayerGetBuildResultEvent(PlayFabResultEvent<GetBuildResponse> value) { }

	public void add_OnMultiplayerGetContainerRegistryCredentialsRequestEvent(PlayFabRequestEvent<GetContainerRegistryCredentialsRequest> value) { }

	public void add_OnMultiplayerGetContainerRegistryCredentialsResultEvent(PlayFabResultEvent<GetContainerRegistryCredentialsResponse> value) { }

	public void add_OnMultiplayerGetLobbyRequestEvent(PlayFabRequestEvent<GetLobbyRequest> value) { }

	public void add_OnMultiplayerGetLobbyResultEvent(PlayFabResultEvent<GetLobbyResult> value) { }

	public void add_OnMultiplayerGetMatchmakingQueueRequestEvent(PlayFabRequestEvent<GetMatchmakingQueueRequest> value) { }

	public void add_OnMultiplayerGetMatchmakingQueueResultEvent(PlayFabResultEvent<GetMatchmakingQueueResult> value) { }

	public void add_OnMultiplayerGetMatchmakingTicketRequestEvent(PlayFabRequestEvent<GetMatchmakingTicketRequest> value) { }

	public void add_OnMultiplayerGetMatchmakingTicketResultEvent(PlayFabResultEvent<GetMatchmakingTicketResult> value) { }

	public void add_OnMultiplayerGetMatchRequestEvent(PlayFabRequestEvent<GetMatchRequest> value) { }

	public void add_OnMultiplayerGetMatchResultEvent(PlayFabResultEvent<GetMatchResult> value) { }

	public void add_OnMultiplayerGetMultiplayerServerDetailsRequestEvent(PlayFabRequestEvent<GetMultiplayerServerDetailsRequest> value) { }

	public void add_OnMultiplayerGetMultiplayerServerDetailsResultEvent(PlayFabResultEvent<GetMultiplayerServerDetailsResponse> value) { }

	public void add_OnMultiplayerGetMultiplayerServerLogsRequestEvent(PlayFabRequestEvent<GetMultiplayerServerLogsRequest> value) { }

	public void add_OnMultiplayerGetMultiplayerServerLogsResultEvent(PlayFabResultEvent<GetMultiplayerServerLogsResponse> value) { }

	public void add_OnMultiplayerGetMultiplayerSessionLogsBySessionIdRequestEvent(PlayFabRequestEvent<GetMultiplayerSessionLogsBySessionIdRequest> value) { }

	public void add_OnMultiplayerGetMultiplayerSessionLogsBySessionIdResultEvent(PlayFabResultEvent<GetMultiplayerServerLogsResponse> value) { }

	public void add_OnMultiplayerGetQueueStatisticsRequestEvent(PlayFabRequestEvent<GetQueueStatisticsRequest> value) { }

	public void add_OnMultiplayerGetQueueStatisticsResultEvent(PlayFabResultEvent<GetQueueStatisticsResult> value) { }

	public void add_OnMultiplayerGetRemoteLoginEndpointRequestEvent(PlayFabRequestEvent<GetRemoteLoginEndpointRequest> value) { }

	public void add_OnMultiplayerGetRemoteLoginEndpointResultEvent(PlayFabResultEvent<GetRemoteLoginEndpointResponse> value) { }

	public void add_OnMultiplayerGetServerBackfillTicketRequestEvent(PlayFabRequestEvent<GetServerBackfillTicketRequest> value) { }

	public void add_OnMultiplayerGetServerBackfillTicketResultEvent(PlayFabResultEvent<GetServerBackfillTicketResult> value) { }

	public void add_OnMultiplayerGetTitleEnabledForMultiplayerServersStatusRequestEvent(PlayFabRequestEvent<GetTitleEnabledForMultiplayerServersStatusRequest> value) { }

	public void add_OnMultiplayerGetTitleEnabledForMultiplayerServersStatusResultEvent(PlayFabResultEvent<GetTitleEnabledForMultiplayerServersStatusResponse> value) { }

	public void add_OnMultiplayerGetTitleMultiplayerServersQuotaChangeRequestEvent(PlayFabRequestEvent<GetTitleMultiplayerServersQuotaChangeRequest> value) { }

	public void add_OnMultiplayerGetTitleMultiplayerServersQuotaChangeResultEvent(PlayFabResultEvent<GetTitleMultiplayerServersQuotaChangeResponse> value) { }

	public void add_OnMultiplayerGetTitleMultiplayerServersQuotasRequestEvent(PlayFabRequestEvent<GetTitleMultiplayerServersQuotasRequest> value) { }

	public void add_OnMultiplayerGetTitleMultiplayerServersQuotasResultEvent(PlayFabResultEvent<GetTitleMultiplayerServersQuotasResponse> value) { }

	public void add_OnMultiplayerInviteToLobbyRequestEvent(PlayFabRequestEvent<InviteToLobbyRequest> value) { }

	public void add_OnMultiplayerInviteToLobbyResultEvent(PlayFabResultEvent<LobbyEmptyResult> value) { }

	public void add_OnMultiplayerJoinArrangedLobbyRequestEvent(PlayFabRequestEvent<JoinArrangedLobbyRequest> value) { }

	public void add_OnMultiplayerJoinArrangedLobbyResultEvent(PlayFabResultEvent<JoinLobbyResult> value) { }

	public void add_OnMultiplayerJoinLobbyAsServerRequestEvent(PlayFabRequestEvent<JoinLobbyAsServerRequest> value) { }

	public void add_OnMultiplayerJoinLobbyAsServerResultEvent(PlayFabResultEvent<JoinLobbyAsServerResult> value) { }

	public void add_OnMultiplayerJoinLobbyRequestEvent(PlayFabRequestEvent<JoinLobbyRequest> value) { }

	public void add_OnMultiplayerJoinLobbyResultEvent(PlayFabResultEvent<JoinLobbyResult> value) { }

	public void add_OnMultiplayerJoinMatchmakingTicketRequestEvent(PlayFabRequestEvent<JoinMatchmakingTicketRequest> value) { }

	public void add_OnMultiplayerJoinMatchmakingTicketResultEvent(PlayFabResultEvent<JoinMatchmakingTicketResult> value) { }

	public void add_OnMultiplayerLeaveLobbyAsServerRequestEvent(PlayFabRequestEvent<LeaveLobbyAsServerRequest> value) { }

	public void add_OnMultiplayerLeaveLobbyAsServerResultEvent(PlayFabResultEvent<LobbyEmptyResult> value) { }

	public void add_OnMultiplayerLeaveLobbyRequestEvent(PlayFabRequestEvent<LeaveLobbyRequest> value) { }

	public void add_OnMultiplayerLeaveLobbyResultEvent(PlayFabResultEvent<LobbyEmptyResult> value) { }

	public void add_OnMultiplayerListArchivedMultiplayerServersRequestEvent(PlayFabRequestEvent<ListMultiplayerServersRequest> value) { }

	public void add_OnMultiplayerListArchivedMultiplayerServersResultEvent(PlayFabResultEvent<ListMultiplayerServersResponse> value) { }

	public void add_OnMultiplayerListAssetSummariesRequestEvent(PlayFabRequestEvent<ListAssetSummariesRequest> value) { }

	public void add_OnMultiplayerListAssetSummariesResultEvent(PlayFabResultEvent<ListAssetSummariesResponse> value) { }

	public void add_OnMultiplayerListBuildAliasesRequestEvent(PlayFabRequestEvent<ListBuildAliasesRequest> value) { }

	public void add_OnMultiplayerListBuildAliasesResultEvent(PlayFabResultEvent<ListBuildAliasesResponse> value) { }

	public void add_OnMultiplayerListBuildSummariesV2RequestEvent(PlayFabRequestEvent<ListBuildSummariesRequest> value) { }

	public void add_OnMultiplayerListBuildSummariesV2ResultEvent(PlayFabResultEvent<ListBuildSummariesResponse> value) { }

	public void add_OnMultiplayerListCertificateSummariesRequestEvent(PlayFabRequestEvent<ListCertificateSummariesRequest> value) { }

	public void add_OnMultiplayerListCertificateSummariesResultEvent(PlayFabResultEvent<ListCertificateSummariesResponse> value) { }

	public void add_OnMultiplayerListContainerImagesRequestEvent(PlayFabRequestEvent<ListContainerImagesRequest> value) { }

	public void add_OnMultiplayerListContainerImagesResultEvent(PlayFabResultEvent<ListContainerImagesResponse> value) { }

	public void add_OnMultiplayerListContainerImageTagsRequestEvent(PlayFabRequestEvent<ListContainerImageTagsRequest> value) { }

	public void add_OnMultiplayerListContainerImageTagsResultEvent(PlayFabResultEvent<ListContainerImageTagsResponse> value) { }

	public void add_OnMultiplayerListMatchmakingQueuesRequestEvent(PlayFabRequestEvent<ListMatchmakingQueuesRequest> value) { }

	public void add_OnMultiplayerListMatchmakingQueuesResultEvent(PlayFabResultEvent<ListMatchmakingQueuesResult> value) { }

	public void add_OnMultiplayerListMatchmakingTicketsForPlayerRequestEvent(PlayFabRequestEvent<ListMatchmakingTicketsForPlayerRequest> value) { }

	public void add_OnMultiplayerListMatchmakingTicketsForPlayerResultEvent(PlayFabResultEvent<ListMatchmakingTicketsForPlayerResult> value) { }

	public void add_OnMultiplayerListMultiplayerServersRequestEvent(PlayFabRequestEvent<ListMultiplayerServersRequest> value) { }

	public void add_OnMultiplayerListMultiplayerServersResultEvent(PlayFabResultEvent<ListMultiplayerServersResponse> value) { }

	public void add_OnMultiplayerListPartyQosServersRequestEvent(PlayFabRequestEvent<ListPartyQosServersRequest> value) { }

	public void add_OnMultiplayerListPartyQosServersResultEvent(PlayFabResultEvent<ListPartyQosServersResponse> value) { }

	public void add_OnMultiplayerListQosServersForTitleRequestEvent(PlayFabRequestEvent<ListQosServersForTitleRequest> value) { }

	public void add_OnMultiplayerListQosServersForTitleResultEvent(PlayFabResultEvent<ListQosServersForTitleResponse> value) { }

	public void add_OnMultiplayerListSecretSummariesRequestEvent(PlayFabRequestEvent<ListSecretSummariesRequest> value) { }

	public void add_OnMultiplayerListSecretSummariesResultEvent(PlayFabResultEvent<ListSecretSummariesResponse> value) { }

	public void add_OnMultiplayerListServerBackfillTicketsForPlayerRequestEvent(PlayFabRequestEvent<ListServerBackfillTicketsForPlayerRequest> value) { }

	public void add_OnMultiplayerListServerBackfillTicketsForPlayerResultEvent(PlayFabResultEvent<ListServerBackfillTicketsForPlayerResult> value) { }

	public void add_OnMultiplayerListTitleMultiplayerServersQuotaChangesRequestEvent(PlayFabRequestEvent<ListTitleMultiplayerServersQuotaChangesRequest> value) { }

	public void add_OnMultiplayerListTitleMultiplayerServersQuotaChangesResultEvent(PlayFabResultEvent<ListTitleMultiplayerServersQuotaChangesResponse> value) { }

	public void add_OnMultiplayerListVirtualMachineSummariesRequestEvent(PlayFabRequestEvent<ListVirtualMachineSummariesRequest> value) { }

	public void add_OnMultiplayerListVirtualMachineSummariesResultEvent(PlayFabResultEvent<ListVirtualMachineSummariesResponse> value) { }

	public void add_OnMultiplayerRemoveMatchmakingQueueRequestEvent(PlayFabRequestEvent<RemoveMatchmakingQueueRequest> value) { }

	public void add_OnMultiplayerRemoveMatchmakingQueueResultEvent(PlayFabResultEvent<RemoveMatchmakingQueueResult> value) { }

	public void add_OnMultiplayerRemoveMemberRequestEvent(PlayFabRequestEvent<RemoveMemberFromLobbyRequest> value) { }

	public void add_OnMultiplayerRemoveMemberResultEvent(PlayFabResultEvent<LobbyEmptyResult> value) { }

	public void add_OnMultiplayerRequestMultiplayerServerRequestEvent(PlayFabRequestEvent<RequestMultiplayerServerRequest> value) { }

	public void add_OnMultiplayerRequestMultiplayerServerResultEvent(PlayFabResultEvent<RequestMultiplayerServerResponse> value) { }

	public void add_OnMultiplayerRequestPartyServiceRequestEvent(PlayFabRequestEvent<RequestPartyServiceRequest> value) { }

	public void add_OnMultiplayerRequestPartyServiceResultEvent(PlayFabResultEvent<RequestPartyServiceResponse> value) { }

	public void add_OnMultiplayerRolloverContainerRegistryCredentialsRequestEvent(PlayFabRequestEvent<RolloverContainerRegistryCredentialsRequest> value) { }

	public void add_OnMultiplayerRolloverContainerRegistryCredentialsResultEvent(PlayFabResultEvent<RolloverContainerRegistryCredentialsResponse> value) { }

	public void add_OnMultiplayerSetMatchmakingQueueRequestEvent(PlayFabRequestEvent<SetMatchmakingQueueRequest> value) { }

	public void add_OnMultiplayerSetMatchmakingQueueResultEvent(PlayFabResultEvent<SetMatchmakingQueueResult> value) { }

	public void add_OnMultiplayerShutdownMultiplayerServerRequestEvent(PlayFabRequestEvent<ShutdownMultiplayerServerRequest> value) { }

	public void add_OnMultiplayerShutdownMultiplayerServerResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void add_OnMultiplayerSubscribeToLobbyResourceRequestEvent(PlayFabRequestEvent<SubscribeToLobbyResourceRequest> value) { }

	public void add_OnMultiplayerSubscribeToLobbyResourceResultEvent(PlayFabResultEvent<SubscribeToLobbyResourceResult> value) { }

	public void add_OnMultiplayerSubscribeToMatchmakingResourceRequestEvent(PlayFabRequestEvent<SubscribeToMatchResourceRequest> value) { }

	public void add_OnMultiplayerSubscribeToMatchmakingResourceResultEvent(PlayFabResultEvent<SubscribeToMatchResourceResult> value) { }

	public void add_OnMultiplayerUnsubscribeFromLobbyResourceRequestEvent(PlayFabRequestEvent<UnsubscribeFromLobbyResourceRequest> value) { }

	public void add_OnMultiplayerUnsubscribeFromLobbyResourceResultEvent(PlayFabResultEvent<LobbyEmptyResult> value) { }

	public void add_OnMultiplayerUnsubscribeFromMatchmakingResourceRequestEvent(PlayFabRequestEvent<UnsubscribeFromMatchResourceRequest> value) { }

	public void add_OnMultiplayerUnsubscribeFromMatchmakingResourceResultEvent(PlayFabResultEvent<UnsubscribeFromMatchResourceResult> value) { }

	public void add_OnMultiplayerUntagContainerImageRequestEvent(PlayFabRequestEvent<UntagContainerImageRequest> value) { }

	public void add_OnMultiplayerUntagContainerImageResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void add_OnMultiplayerUpdateBuildAliasRequestEvent(PlayFabRequestEvent<UpdateBuildAliasRequest> value) { }

	public void add_OnMultiplayerUpdateBuildAliasResultEvent(PlayFabResultEvent<BuildAliasDetailsResponse> value) { }

	public void add_OnMultiplayerUpdateBuildNameRequestEvent(PlayFabRequestEvent<UpdateBuildNameRequest> value) { }

	public void add_OnMultiplayerUpdateBuildNameResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void add_OnMultiplayerUpdateBuildRegionRequestEvent(PlayFabRequestEvent<UpdateBuildRegionRequest> value) { }

	public void add_OnMultiplayerUpdateBuildRegionResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void add_OnMultiplayerUpdateBuildRegionsRequestEvent(PlayFabRequestEvent<UpdateBuildRegionsRequest> value) { }

	public void add_OnMultiplayerUpdateBuildRegionsResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void add_OnMultiplayerUpdateLobbyAsServerRequestEvent(PlayFabRequestEvent<UpdateLobbyAsServerRequest> value) { }

	public void add_OnMultiplayerUpdateLobbyAsServerResultEvent(PlayFabResultEvent<LobbyEmptyResult> value) { }

	public void add_OnMultiplayerUpdateLobbyRequestEvent(PlayFabRequestEvent<UpdateLobbyRequest> value) { }

	public void add_OnMultiplayerUpdateLobbyResultEvent(PlayFabResultEvent<LobbyEmptyResult> value) { }

	public void add_OnMultiplayerUploadCertificateRequestEvent(PlayFabRequestEvent<UploadCertificateRequest> value) { }

	public void add_OnMultiplayerUploadCertificateResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void add_OnMultiplayerUploadSecretRequestEvent(PlayFabRequestEvent<UploadSecretRequest> value) { }

	public void add_OnMultiplayerUploadSecretResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void add_OnOpenTradeRequestEvent(PlayFabRequestEvent<OpenTradeRequest> value) { }

	public void add_OnOpenTradeResultEvent(PlayFabResultEvent<OpenTradeResponse> value) { }

	public void add_OnPayForPurchaseRequestEvent(PlayFabRequestEvent<PayForPurchaseRequest> value) { }

	public void add_OnPayForPurchaseResultEvent(PlayFabResultEvent<PayForPurchaseResult> value) { }

	public void add_OnProfilesGetGlobalPolicyRequestEvent(PlayFabRequestEvent<GetGlobalPolicyRequest> value) { }

	public void add_OnProfilesGetGlobalPolicyResultEvent(PlayFabResultEvent<GetGlobalPolicyResponse> value) { }

	public void add_OnProfilesGetProfileRequestEvent(PlayFabRequestEvent<GetEntityProfileRequest> value) { }

	public void add_OnProfilesGetProfileResultEvent(PlayFabResultEvent<GetEntityProfileResponse> value) { }

	public void add_OnProfilesGetProfilesRequestEvent(PlayFabRequestEvent<GetEntityProfilesRequest> value) { }

	public void add_OnProfilesGetProfilesResultEvent(PlayFabResultEvent<GetEntityProfilesResponse> value) { }

	public void add_OnProfilesGetTitlePlayersFromMasterPlayerAccountIdsRequestEvent(PlayFabRequestEvent<GetTitlePlayersFromMasterPlayerAccountIdsRequest> value) { }

	public void add_OnProfilesGetTitlePlayersFromMasterPlayerAccountIdsResultEvent(PlayFabResultEvent<GetTitlePlayersFromMasterPlayerAccountIdsResponse> value) { }

	public void add_OnProfilesGetTitlePlayersFromXboxLiveIDsRequestEvent(PlayFabRequestEvent<GetTitlePlayersFromXboxLiveIDsRequest> value) { }

	public void add_OnProfilesGetTitlePlayersFromXboxLiveIDsResultEvent(PlayFabResultEvent<GetTitlePlayersFromProviderIDsResponse> value) { }

	public void add_OnProfilesSetDisplayNameRequestEvent(PlayFabRequestEvent<SetDisplayNameRequest> value) { }

	public void add_OnProfilesSetDisplayNameResultEvent(PlayFabResultEvent<SetDisplayNameResponse> value) { }

	public void add_OnProfilesSetGlobalPolicyRequestEvent(PlayFabRequestEvent<SetGlobalPolicyRequest> value) { }

	public void add_OnProfilesSetGlobalPolicyResultEvent(PlayFabResultEvent<SetGlobalPolicyResponse> value) { }

	public void add_OnProfilesSetProfileLanguageRequestEvent(PlayFabRequestEvent<SetProfileLanguageRequest> value) { }

	public void add_OnProfilesSetProfileLanguageResultEvent(PlayFabResultEvent<SetProfileLanguageResponse> value) { }

	public void add_OnProfilesSetProfilePolicyRequestEvent(PlayFabRequestEvent<SetEntityProfilePolicyRequest> value) { }

	public void add_OnProfilesSetProfilePolicyResultEvent(PlayFabResultEvent<SetEntityProfilePolicyResponse> value) { }

	public void add_OnProgressionCreateLeaderboardDefinitionRequestEvent(PlayFabRequestEvent<CreateLeaderboardDefinitionRequest> value) { }

	public void add_OnProgressionCreateLeaderboardDefinitionResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void add_OnProgressionCreateStatisticDefinitionRequestEvent(PlayFabRequestEvent<CreateStatisticDefinitionRequest> value) { }

	public void add_OnProgressionCreateStatisticDefinitionResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void add_OnProgressionDeleteLeaderboardDefinitionRequestEvent(PlayFabRequestEvent<DeleteLeaderboardDefinitionRequest> value) { }

	public void add_OnProgressionDeleteLeaderboardDefinitionResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void add_OnProgressionDeleteLeaderboardEntriesRequestEvent(PlayFabRequestEvent<DeleteLeaderboardEntriesRequest> value) { }

	public void add_OnProgressionDeleteLeaderboardEntriesResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void add_OnProgressionDeleteStatisticDefinitionRequestEvent(PlayFabRequestEvent<DeleteStatisticDefinitionRequest> value) { }

	public void add_OnProgressionDeleteStatisticDefinitionResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void add_OnProgressionDeleteStatisticsRequestEvent(PlayFabRequestEvent<DeleteStatisticsRequest> value) { }

	public void add_OnProgressionDeleteStatisticsResultEvent(PlayFabResultEvent<DeleteStatisticsResponse> value) { }

	public void add_OnProgressionGetFriendLeaderboardForEntityRequestEvent(PlayFabRequestEvent<GetFriendLeaderboardForEntityRequest> value) { }

	public void add_OnProgressionGetFriendLeaderboardForEntityResultEvent(PlayFabResultEvent<GetEntityLeaderboardResponse> value) { }

	public void add_OnProgressionGetLeaderboardAroundEntityRequestEvent(PlayFabRequestEvent<GetLeaderboardAroundEntityRequest> value) { }

	public void add_OnProgressionGetLeaderboardAroundEntityResultEvent(PlayFabResultEvent<GetEntityLeaderboardResponse> value) { }

	public void add_OnProgressionGetLeaderboardDefinitionRequestEvent(PlayFabRequestEvent<GetLeaderboardDefinitionRequest> value) { }

	public void add_OnProgressionGetLeaderboardDefinitionResultEvent(PlayFabResultEvent<GetLeaderboardDefinitionResponse> value) { }

	public void add_OnProgressionGetLeaderboardForEntitiesRequestEvent(PlayFabRequestEvent<GetLeaderboardForEntitiesRequest> value) { }

	public void add_OnProgressionGetLeaderboardForEntitiesResultEvent(PlayFabResultEvent<GetEntityLeaderboardResponse> value) { }

	public void add_OnProgressionGetLeaderboardRequestEvent(PlayFabRequestEvent<GetEntityLeaderboardRequest> value) { }

	public void add_OnProgressionGetLeaderboardResultEvent(PlayFabResultEvent<GetEntityLeaderboardResponse> value) { }

	public void add_OnProgressionGetStatisticDefinitionRequestEvent(PlayFabRequestEvent<GetStatisticDefinitionRequest> value) { }

	public void add_OnProgressionGetStatisticDefinitionResultEvent(PlayFabResultEvent<GetStatisticDefinitionResponse> value) { }

	public void add_OnProgressionGetStatisticsForEntitiesRequestEvent(PlayFabRequestEvent<GetStatisticsForEntitiesRequest> value) { }

	public void add_OnProgressionGetStatisticsForEntitiesResultEvent(PlayFabResultEvent<GetStatisticsForEntitiesResponse> value) { }

	public void add_OnProgressionGetStatisticsRequestEvent(PlayFabRequestEvent<GetStatisticsRequest> value) { }

	public void add_OnProgressionGetStatisticsResultEvent(PlayFabResultEvent<GetStatisticsResponse> value) { }

	public void add_OnProgressionIncrementLeaderboardVersionRequestEvent(PlayFabRequestEvent<IncrementLeaderboardVersionRequest> value) { }

	public void add_OnProgressionIncrementLeaderboardVersionResultEvent(PlayFabResultEvent<IncrementLeaderboardVersionResponse> value) { }

	public void add_OnProgressionIncrementStatisticVersionRequestEvent(PlayFabRequestEvent<IncrementStatisticVersionRequest> value) { }

	public void add_OnProgressionIncrementStatisticVersionResultEvent(PlayFabResultEvent<IncrementStatisticVersionResponse> value) { }

	public void add_OnProgressionListLeaderboardDefinitionsRequestEvent(PlayFabRequestEvent<ListLeaderboardDefinitionsRequest> value) { }

	public void add_OnProgressionListLeaderboardDefinitionsResultEvent(PlayFabResultEvent<ListLeaderboardDefinitionsResponse> value) { }

	public void add_OnProgressionListStatisticDefinitionsRequestEvent(PlayFabRequestEvent<ListStatisticDefinitionsRequest> value) { }

	public void add_OnProgressionListStatisticDefinitionsResultEvent(PlayFabResultEvent<ListStatisticDefinitionsResponse> value) { }

	public void add_OnProgressionUnlinkAggregationSourceFromStatisticRequestEvent(PlayFabRequestEvent<UnlinkAggregationSourceFromStatisticRequest> value) { }

	public void add_OnProgressionUnlinkAggregationSourceFromStatisticResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void add_OnProgressionUnlinkLeaderboardFromStatisticRequestEvent(PlayFabRequestEvent<UnlinkLeaderboardFromStatisticRequest> value) { }

	public void add_OnProgressionUnlinkLeaderboardFromStatisticResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void add_OnProgressionUpdateLeaderboardDefinitionRequestEvent(PlayFabRequestEvent<UpdateLeaderboardDefinitionRequest> value) { }

	public void add_OnProgressionUpdateLeaderboardDefinitionResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void add_OnProgressionUpdateLeaderboardEntriesRequestEvent(PlayFabRequestEvent<UpdateLeaderboardEntriesRequest> value) { }

	public void add_OnProgressionUpdateLeaderboardEntriesResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void add_OnProgressionUpdateStatisticDefinitionRequestEvent(PlayFabRequestEvent<UpdateStatisticDefinitionRequest> value) { }

	public void add_OnProgressionUpdateStatisticDefinitionResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void add_OnProgressionUpdateStatisticsRequestEvent(PlayFabRequestEvent<UpdateStatisticsRequest> value) { }

	public void add_OnProgressionUpdateStatisticsResultEvent(PlayFabResultEvent<UpdateStatisticsResponse> value) { }

	public void add_OnPurchaseItemRequestEvent(PlayFabRequestEvent<PurchaseItemRequest> value) { }

	public void add_OnPurchaseItemResultEvent(PlayFabResultEvent<PurchaseItemResult> value) { }

	public void add_OnRedeemCouponRequestEvent(PlayFabRequestEvent<RedeemCouponRequest> value) { }

	public void add_OnRedeemCouponResultEvent(PlayFabResultEvent<RedeemCouponResult> value) { }

	public void add_OnRefreshPSNAuthTokenRequestEvent(PlayFabRequestEvent<RefreshPSNAuthTokenRequest> value) { }

	public void add_OnRefreshPSNAuthTokenResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void add_OnRegisterForIOSPushNotificationRequestEvent(PlayFabRequestEvent<RegisterForIOSPushNotificationRequest> value) { }

	public void add_OnRegisterForIOSPushNotificationResultEvent(PlayFabResultEvent<RegisterForIOSPushNotificationResult> value) { }

	public void add_OnRegisterPlayFabUserRequestEvent(PlayFabRequestEvent<RegisterPlayFabUserRequest> value) { }

	public void add_OnRegisterPlayFabUserResultEvent(PlayFabResultEvent<RegisterPlayFabUserResult> value) { }

	public void add_OnRemoveContactEmailRequestEvent(PlayFabRequestEvent<RemoveContactEmailRequest> value) { }

	public void add_OnRemoveContactEmailResultEvent(PlayFabResultEvent<RemoveContactEmailResult> value) { }

	public void add_OnRemoveFriendRequestEvent(PlayFabRequestEvent<RemoveFriendRequest> value) { }

	public void add_OnRemoveFriendResultEvent(PlayFabResultEvent<RemoveFriendResult> value) { }

	public void add_OnRemoveGenericIDRequestEvent(PlayFabRequestEvent<RemoveGenericIDRequest> value) { }

	public void add_OnRemoveGenericIDResultEvent(PlayFabResultEvent<RemoveGenericIDResult> value) { }

	public void add_OnRemoveSharedGroupMembersRequestEvent(PlayFabRequestEvent<RemoveSharedGroupMembersRequest> value) { }

	public void add_OnRemoveSharedGroupMembersResultEvent(PlayFabResultEvent<RemoveSharedGroupMembersResult> value) { }

	public void add_OnReportAdActivityRequestEvent(PlayFabRequestEvent<ReportAdActivityRequest> value) { }

	public void add_OnReportAdActivityResultEvent(PlayFabResultEvent<ReportAdActivityResult> value) { }

	public void add_OnReportDeviceInfoRequestEvent(PlayFabRequestEvent<DeviceInfoRequest> value) { }

	public void add_OnReportDeviceInfoResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void add_OnReportPlayerRequestEvent(PlayFabRequestEvent<ReportPlayerClientRequest> value) { }

	public void add_OnReportPlayerResultEvent(PlayFabResultEvent<ReportPlayerClientResult> value) { }

	public void add_OnRestoreIOSPurchasesRequestEvent(PlayFabRequestEvent<RestoreIOSPurchasesRequest> value) { }

	public void add_OnRestoreIOSPurchasesResultEvent(PlayFabResultEvent<RestoreIOSPurchasesResult> value) { }

	public void add_OnRewardAdActivityRequestEvent(PlayFabRequestEvent<RewardAdActivityRequest> value) { }

	public void add_OnRewardAdActivityResultEvent(PlayFabResultEvent<RewardAdActivityResult> value) { }

	public void add_OnSendAccountRecoveryEmailRequestEvent(PlayFabRequestEvent<SendAccountRecoveryEmailRequest> value) { }

	public void add_OnSendAccountRecoveryEmailResultEvent(PlayFabResultEvent<SendAccountRecoveryEmailResult> value) { }

	public void add_OnSetFriendTagsRequestEvent(PlayFabRequestEvent<SetFriendTagsRequest> value) { }

	public void add_OnSetFriendTagsResultEvent(PlayFabResultEvent<SetFriendTagsResult> value) { }

	public void add_OnSetPlayerSecretRequestEvent(PlayFabRequestEvent<SetPlayerSecretRequest> value) { }

	public void add_OnSetPlayerSecretResultEvent(PlayFabResultEvent<SetPlayerSecretResult> value) { }

	public void add_OnStartPurchaseRequestEvent(PlayFabRequestEvent<StartPurchaseRequest> value) { }

	public void add_OnStartPurchaseResultEvent(PlayFabResultEvent<StartPurchaseResult> value) { }

	public void add_OnSubtractUserVirtualCurrencyRequestEvent(PlayFabRequestEvent<SubtractUserVirtualCurrencyRequest> value) { }

	public void add_OnSubtractUserVirtualCurrencyResultEvent(PlayFabResultEvent<ModifyUserVirtualCurrencyResult> value) { }

	public void add_OnUnlinkAndroidDeviceIDRequestEvent(PlayFabRequestEvent<UnlinkAndroidDeviceIDRequest> value) { }

	public void add_OnUnlinkAndroidDeviceIDResultEvent(PlayFabResultEvent<UnlinkAndroidDeviceIDResult> value) { }

	public void add_OnUnlinkAppleRequestEvent(PlayFabRequestEvent<UnlinkAppleRequest> value) { }

	public void add_OnUnlinkAppleResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void add_OnUnlinkBattleNetAccountRequestEvent(PlayFabRequestEvent<UnlinkBattleNetAccountRequest> value) { }

	public void add_OnUnlinkBattleNetAccountResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void add_OnUnlinkCustomIDRequestEvent(PlayFabRequestEvent<UnlinkCustomIDRequest> value) { }

	public void add_OnUnlinkCustomIDResultEvent(PlayFabResultEvent<UnlinkCustomIDResult> value) { }

	public void add_OnUnlinkFacebookAccountRequestEvent(PlayFabRequestEvent<UnlinkFacebookAccountRequest> value) { }

	public void add_OnUnlinkFacebookAccountResultEvent(PlayFabResultEvent<UnlinkFacebookAccountResult> value) { }

	public void add_OnUnlinkFacebookInstantGamesIdRequestEvent(PlayFabRequestEvent<UnlinkFacebookInstantGamesIdRequest> value) { }

	public void add_OnUnlinkFacebookInstantGamesIdResultEvent(PlayFabResultEvent<UnlinkFacebookInstantGamesIdResult> value) { }

	public void add_OnUnlinkGameCenterAccountRequestEvent(PlayFabRequestEvent<UnlinkGameCenterAccountRequest> value) { }

	public void add_OnUnlinkGameCenterAccountResultEvent(PlayFabResultEvent<UnlinkGameCenterAccountResult> value) { }

	public void add_OnUnlinkGoogleAccountRequestEvent(PlayFabRequestEvent<UnlinkGoogleAccountRequest> value) { }

	public void add_OnUnlinkGoogleAccountResultEvent(PlayFabResultEvent<UnlinkGoogleAccountResult> value) { }

	public void add_OnUnlinkGooglePlayGamesServicesAccountRequestEvent(PlayFabRequestEvent<UnlinkGooglePlayGamesServicesAccountRequest> value) { }

	public void add_OnUnlinkGooglePlayGamesServicesAccountResultEvent(PlayFabResultEvent<UnlinkGooglePlayGamesServicesAccountResult> value) { }

	public void add_OnUnlinkIOSDeviceIDRequestEvent(PlayFabRequestEvent<UnlinkIOSDeviceIDRequest> value) { }

	public void add_OnUnlinkIOSDeviceIDResultEvent(PlayFabResultEvent<UnlinkIOSDeviceIDResult> value) { }

	public void add_OnUnlinkKongregateRequestEvent(PlayFabRequestEvent<UnlinkKongregateAccountRequest> value) { }

	public void add_OnUnlinkKongregateResultEvent(PlayFabResultEvent<UnlinkKongregateAccountResult> value) { }

	public void add_OnUnlinkNintendoServiceAccountRequestEvent(PlayFabRequestEvent<UnlinkNintendoServiceAccountRequest> value) { }

	public void add_OnUnlinkNintendoServiceAccountResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void add_OnUnlinkNintendoSwitchDeviceIdRequestEvent(PlayFabRequestEvent<UnlinkNintendoSwitchDeviceIdRequest> value) { }

	public void add_OnUnlinkNintendoSwitchDeviceIdResultEvent(PlayFabResultEvent<UnlinkNintendoSwitchDeviceIdResult> value) { }

	public void add_OnUnlinkOpenIdConnectRequestEvent(PlayFabRequestEvent<UnlinkOpenIdConnectRequest> value) { }

	public void add_OnUnlinkOpenIdConnectResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void add_OnUnlinkPSNAccountRequestEvent(PlayFabRequestEvent<UnlinkPSNAccountRequest> value) { }

	public void add_OnUnlinkPSNAccountResultEvent(PlayFabResultEvent<UnlinkPSNAccountResult> value) { }

	public void add_OnUnlinkSteamAccountRequestEvent(PlayFabRequestEvent<UnlinkSteamAccountRequest> value) { }

	public void add_OnUnlinkSteamAccountResultEvent(PlayFabResultEvent<UnlinkSteamAccountResult> value) { }

	public void add_OnUnlinkTwitchRequestEvent(PlayFabRequestEvent<UnlinkTwitchAccountRequest> value) { }

	public void add_OnUnlinkTwitchResultEvent(PlayFabResultEvent<UnlinkTwitchAccountResult> value) { }

	public void add_OnUnlinkXboxAccountRequestEvent(PlayFabRequestEvent<UnlinkXboxAccountRequest> value) { }

	public void add_OnUnlinkXboxAccountResultEvent(PlayFabResultEvent<UnlinkXboxAccountResult> value) { }

	public void add_OnUnlockContainerInstanceRequestEvent(PlayFabRequestEvent<UnlockContainerInstanceRequest> value) { }

	public void add_OnUnlockContainerInstanceResultEvent(PlayFabResultEvent<UnlockContainerItemResult> value) { }

	public void add_OnUnlockContainerItemRequestEvent(PlayFabRequestEvent<UnlockContainerItemRequest> value) { }

	public void add_OnUnlockContainerItemResultEvent(PlayFabResultEvent<UnlockContainerItemResult> value) { }

	public void add_OnUpdateAvatarUrlRequestEvent(PlayFabRequestEvent<UpdateAvatarUrlRequest> value) { }

	public void add_OnUpdateAvatarUrlResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void add_OnUpdateCharacterDataRequestEvent(PlayFabRequestEvent<UpdateCharacterDataRequest> value) { }

	public void add_OnUpdateCharacterDataResultEvent(PlayFabResultEvent<UpdateCharacterDataResult> value) { }

	public void add_OnUpdateCharacterStatisticsRequestEvent(PlayFabRequestEvent<UpdateCharacterStatisticsRequest> value) { }

	public void add_OnUpdateCharacterStatisticsResultEvent(PlayFabResultEvent<UpdateCharacterStatisticsResult> value) { }

	public void add_OnUpdatePlayerCustomPropertiesRequestEvent(PlayFabRequestEvent<UpdatePlayerCustomPropertiesRequest> value) { }

	public void add_OnUpdatePlayerCustomPropertiesResultEvent(PlayFabResultEvent<UpdatePlayerCustomPropertiesResult> value) { }

	public void add_OnUpdatePlayerStatisticsRequestEvent(PlayFabRequestEvent<UpdatePlayerStatisticsRequest> value) { }

	public void add_OnUpdatePlayerStatisticsResultEvent(PlayFabResultEvent<UpdatePlayerStatisticsResult> value) { }

	public void add_OnUpdateSharedGroupDataRequestEvent(PlayFabRequestEvent<UpdateSharedGroupDataRequest> value) { }

	public void add_OnUpdateSharedGroupDataResultEvent(PlayFabResultEvent<UpdateSharedGroupDataResult> value) { }

	public void add_OnUpdateUserDataRequestEvent(PlayFabRequestEvent<UpdateUserDataRequest> value) { }

	public void add_OnUpdateUserDataResultEvent(PlayFabResultEvent<UpdateUserDataResult> value) { }

	public void add_OnUpdateUserPublisherDataRequestEvent(PlayFabRequestEvent<UpdateUserDataRequest> value) { }

	public void add_OnUpdateUserPublisherDataResultEvent(PlayFabResultEvent<UpdateUserDataResult> value) { }

	public void add_OnUpdateUserTitleDisplayNameRequestEvent(PlayFabRequestEvent<UpdateUserTitleDisplayNameRequest> value) { }

	public void add_OnUpdateUserTitleDisplayNameResultEvent(PlayFabResultEvent<UpdateUserTitleDisplayNameResult> value) { }

	public void add_OnValidateAmazonIAPReceiptRequestEvent(PlayFabRequestEvent<ValidateAmazonReceiptRequest> value) { }

	public void add_OnValidateAmazonIAPReceiptResultEvent(PlayFabResultEvent<ValidateAmazonReceiptResult> value) { }

	public void add_OnValidateGooglePlayPurchaseRequestEvent(PlayFabRequestEvent<ValidateGooglePlayPurchaseRequest> value) { }

	public void add_OnValidateGooglePlayPurchaseResultEvent(PlayFabResultEvent<ValidateGooglePlayPurchaseResult> value) { }

	public void add_OnValidateIOSReceiptRequestEvent(PlayFabRequestEvent<ValidateIOSReceiptRequest> value) { }

	public void add_OnValidateIOSReceiptResultEvent(PlayFabResultEvent<ValidateIOSReceiptResult> value) { }

	public void add_OnValidateWindowsStoreReceiptRequestEvent(PlayFabRequestEvent<ValidateWindowsReceiptRequest> value) { }

	public void add_OnValidateWindowsStoreReceiptResultEvent(PlayFabResultEvent<ValidateWindowsReceiptResult> value) { }

	public void add_OnWriteCharacterEventRequestEvent(PlayFabRequestEvent<WriteClientCharacterEventRequest> value) { }

	public void add_OnWriteCharacterEventResultEvent(PlayFabResultEvent<WriteEventResponse> value) { }

	public void add_OnWritePlayerEventRequestEvent(PlayFabRequestEvent<WriteClientPlayerEventRequest> value) { }

	public void add_OnWritePlayerEventResultEvent(PlayFabResultEvent<WriteEventResponse> value) { }

	public void add_OnWriteTitleEventRequestEvent(PlayFabRequestEvent<WriteTitleEventRequest> value) { }

	public void add_OnWriteTitleEventResultEvent(PlayFabResultEvent<WriteEventResponse> value) { }

	public static PlayFabEvents Init() { }

	private void OnProcessingErrorEvent(PlayFabRequestCommon request, PlayFabError error) { }

	private void OnProcessingEvent(ApiProcessingEventArgs e) { }

	public void remove_OnAcceptTradeRequestEvent(PlayFabRequestEvent<AcceptTradeRequest> value) { }

	public void remove_OnAcceptTradeResultEvent(PlayFabResultEvent<AcceptTradeResponse> value) { }

	public void remove_OnAddFriendRequestEvent(PlayFabRequestEvent<AddFriendRequest> value) { }

	public void remove_OnAddFriendResultEvent(PlayFabResultEvent<AddFriendResult> value) { }

	public void remove_OnAddGenericIDRequestEvent(PlayFabRequestEvent<AddGenericIDRequest> value) { }

	public void remove_OnAddGenericIDResultEvent(PlayFabResultEvent<AddGenericIDResult> value) { }

	public void remove_OnAddonConfigurePSNEventStreamsRequestEvent(PlayFabRequestEvent<ConfigurePSNEventStreamsRequest> value) { }

	public void remove_OnAddonConfigurePSNEventStreamsResultEvent(PlayFabResultEvent<ConfigurePSNEventStreamsResponse> value) { }

	public void remove_OnAddonCreateOrUpdateAppleRequestEvent(PlayFabRequestEvent<CreateOrUpdateAppleRequest> value) { }

	public void remove_OnAddonCreateOrUpdateAppleResultEvent(PlayFabResultEvent<CreateOrUpdateAppleResponse> value) { }

	public void remove_OnAddonCreateOrUpdateFacebookInstantGamesRequestEvent(PlayFabRequestEvent<CreateOrUpdateFacebookInstantGamesRequest> value) { }

	public void remove_OnAddonCreateOrUpdateFacebookInstantGamesResultEvent(PlayFabResultEvent<CreateOrUpdateFacebookInstantGamesResponse> value) { }

	public void remove_OnAddonCreateOrUpdateFacebookRequestEvent(PlayFabRequestEvent<CreateOrUpdateFacebookRequest> value) { }

	public void remove_OnAddonCreateOrUpdateFacebookResultEvent(PlayFabResultEvent<CreateOrUpdateFacebookResponse> value) { }

	public void remove_OnAddonCreateOrUpdateGoogleRequestEvent(PlayFabRequestEvent<CreateOrUpdateGoogleRequest> value) { }

	public void remove_OnAddonCreateOrUpdateGoogleResultEvent(PlayFabResultEvent<CreateOrUpdateGoogleResponse> value) { }

	public void remove_OnAddonCreateOrUpdateKongregateRequestEvent(PlayFabRequestEvent<CreateOrUpdateKongregateRequest> value) { }

	public void remove_OnAddonCreateOrUpdateKongregateResultEvent(PlayFabResultEvent<CreateOrUpdateKongregateResponse> value) { }

	public void remove_OnAddonCreateOrUpdateNintendoRequestEvent(PlayFabRequestEvent<CreateOrUpdateNintendoRequest> value) { }

	public void remove_OnAddonCreateOrUpdateNintendoResultEvent(PlayFabResultEvent<CreateOrUpdateNintendoResponse> value) { }

	public void remove_OnAddonCreateOrUpdatePSNRequestEvent(PlayFabRequestEvent<CreateOrUpdatePSNRequest> value) { }

	public void remove_OnAddonCreateOrUpdatePSNResultEvent(PlayFabResultEvent<CreateOrUpdatePSNResponse> value) { }

	public void remove_OnAddonCreateOrUpdateSteamRequestEvent(PlayFabRequestEvent<CreateOrUpdateSteamRequest> value) { }

	public void remove_OnAddonCreateOrUpdateSteamResultEvent(PlayFabResultEvent<CreateOrUpdateSteamResponse> value) { }

	public void remove_OnAddonCreateOrUpdateToxModRequestEvent(PlayFabRequestEvent<CreateOrUpdateToxModRequest> value) { }

	public void remove_OnAddonCreateOrUpdateToxModResultEvent(PlayFabResultEvent<CreateOrUpdateToxModResponse> value) { }

	public void remove_OnAddonCreateOrUpdateTwitchRequestEvent(PlayFabRequestEvent<CreateOrUpdateTwitchRequest> value) { }

	public void remove_OnAddonCreateOrUpdateTwitchResultEvent(PlayFabResultEvent<CreateOrUpdateTwitchResponse> value) { }

	public void remove_OnAddonDeleteAppleRequestEvent(PlayFabRequestEvent<DeleteAppleRequest> value) { }

	public void remove_OnAddonDeleteAppleResultEvent(PlayFabResultEvent<DeleteAppleResponse> value) { }

	public void remove_OnAddonDeleteFacebookInstantGamesRequestEvent(PlayFabRequestEvent<DeleteFacebookInstantGamesRequest> value) { }

	public void remove_OnAddonDeleteFacebookInstantGamesResultEvent(PlayFabResultEvent<DeleteFacebookInstantGamesResponse> value) { }

	public void remove_OnAddonDeleteFacebookRequestEvent(PlayFabRequestEvent<DeleteFacebookRequest> value) { }

	public void remove_OnAddonDeleteFacebookResultEvent(PlayFabResultEvent<DeleteFacebookResponse> value) { }

	public void remove_OnAddonDeleteGoogleRequestEvent(PlayFabRequestEvent<DeleteGoogleRequest> value) { }

	public void remove_OnAddonDeleteGoogleResultEvent(PlayFabResultEvent<DeleteGoogleResponse> value) { }

	public void remove_OnAddonDeleteKongregateRequestEvent(PlayFabRequestEvent<DeleteKongregateRequest> value) { }

	public void remove_OnAddonDeleteKongregateResultEvent(PlayFabResultEvent<DeleteKongregateResponse> value) { }

	public void remove_OnAddonDeleteNintendoRequestEvent(PlayFabRequestEvent<DeleteNintendoRequest> value) { }

	public void remove_OnAddonDeleteNintendoResultEvent(PlayFabResultEvent<DeleteNintendoResponse> value) { }

	public void remove_OnAddonDeletePSNRequestEvent(PlayFabRequestEvent<DeletePSNRequest> value) { }

	public void remove_OnAddonDeletePSNResultEvent(PlayFabResultEvent<DeletePSNResponse> value) { }

	public void remove_OnAddonDeleteSteamRequestEvent(PlayFabRequestEvent<DeleteSteamRequest> value) { }

	public void remove_OnAddonDeleteSteamResultEvent(PlayFabResultEvent<DeleteSteamResponse> value) { }

	public void remove_OnAddonDeleteToxModRequestEvent(PlayFabRequestEvent<DeleteToxModRequest> value) { }

	public void remove_OnAddonDeleteToxModResultEvent(PlayFabResultEvent<DeleteToxModResponse> value) { }

	public void remove_OnAddonDeleteTwitchRequestEvent(PlayFabRequestEvent<DeleteTwitchRequest> value) { }

	public void remove_OnAddonDeleteTwitchResultEvent(PlayFabResultEvent<DeleteTwitchResponse> value) { }

	public void remove_OnAddonGetAppleRequestEvent(PlayFabRequestEvent<GetAppleRequest> value) { }

	public void remove_OnAddonGetAppleResultEvent(PlayFabResultEvent<GetAppleResponse> value) { }

	public void remove_OnAddonGetFacebookInstantGamesRequestEvent(PlayFabRequestEvent<GetFacebookInstantGamesRequest> value) { }

	public void remove_OnAddonGetFacebookInstantGamesResultEvent(PlayFabResultEvent<GetFacebookInstantGamesResponse> value) { }

	public void remove_OnAddonGetFacebookRequestEvent(PlayFabRequestEvent<GetFacebookRequest> value) { }

	public void remove_OnAddonGetFacebookResultEvent(PlayFabResultEvent<GetFacebookResponse> value) { }

	public void remove_OnAddonGetGoogleRequestEvent(PlayFabRequestEvent<GetGoogleRequest> value) { }

	public void remove_OnAddonGetGoogleResultEvent(PlayFabResultEvent<GetGoogleResponse> value) { }

	public void remove_OnAddonGetKongregateRequestEvent(PlayFabRequestEvent<GetKongregateRequest> value) { }

	public void remove_OnAddonGetKongregateResultEvent(PlayFabResultEvent<GetKongregateResponse> value) { }

	public void remove_OnAddonGetNintendoRequestEvent(PlayFabRequestEvent<GetNintendoRequest> value) { }

	public void remove_OnAddonGetNintendoResultEvent(PlayFabResultEvent<GetNintendoResponse> value) { }

	public void remove_OnAddonGetPSNRequestEvent(PlayFabRequestEvent<GetPSNRequest> value) { }

	public void remove_OnAddonGetPSNResultEvent(PlayFabResultEvent<GetPSNResponse> value) { }

	public void remove_OnAddonGetSteamRequestEvent(PlayFabRequestEvent<GetSteamRequest> value) { }

	public void remove_OnAddonGetSteamResultEvent(PlayFabResultEvent<GetSteamResponse> value) { }

	public void remove_OnAddonGetToxModRequestEvent(PlayFabRequestEvent<GetToxModRequest> value) { }

	public void remove_OnAddonGetToxModResultEvent(PlayFabResultEvent<GetToxModResponse> value) { }

	public void remove_OnAddonGetTwitchRequestEvent(PlayFabRequestEvent<GetTwitchRequest> value) { }

	public void remove_OnAddonGetTwitchResultEvent(PlayFabResultEvent<GetTwitchResponse> value) { }

	public void remove_OnAddOrUpdateContactEmailRequestEvent(PlayFabRequestEvent<AddOrUpdateContactEmailRequest> value) { }

	public void remove_OnAddOrUpdateContactEmailResultEvent(PlayFabResultEvent<AddOrUpdateContactEmailResult> value) { }

	public void remove_OnAddSharedGroupMembersRequestEvent(PlayFabRequestEvent<AddSharedGroupMembersRequest> value) { }

	public void remove_OnAddSharedGroupMembersResultEvent(PlayFabResultEvent<AddSharedGroupMembersResult> value) { }

	public void remove_OnAddUsernamePasswordRequestEvent(PlayFabRequestEvent<AddUsernamePasswordRequest> value) { }

	public void remove_OnAddUsernamePasswordResultEvent(PlayFabResultEvent<AddUsernamePasswordResult> value) { }

	public void remove_OnAddUserVirtualCurrencyRequestEvent(PlayFabRequestEvent<AddUserVirtualCurrencyRequest> value) { }

	public void remove_OnAddUserVirtualCurrencyResultEvent(PlayFabResultEvent<ModifyUserVirtualCurrencyResult> value) { }

	public void remove_OnAndroidDevicePushNotificationRegistrationRequestEvent(PlayFabRequestEvent<AndroidDevicePushNotificationRegistrationRequest> value) { }

	public void remove_OnAndroidDevicePushNotificationRegistrationResultEvent(PlayFabResultEvent<AndroidDevicePushNotificationRegistrationResult> value) { }

	public void remove_OnAttributeInstallRequestEvent(PlayFabRequestEvent<AttributeInstallRequest> value) { }

	public void remove_OnAttributeInstallResultEvent(PlayFabResultEvent<AttributeInstallResult> value) { }

	public void remove_OnAuthenticationAuthenticateGameServerWithCustomIdRequestEvent(PlayFabRequestEvent<AuthenticateCustomIdRequest> value) { }

	public void remove_OnAuthenticationAuthenticateGameServerWithCustomIdResultEvent(PlayFabResultEvent<AuthenticateCustomIdResult> value) { }

	public void remove_OnAuthenticationDeleteRequestEvent(PlayFabRequestEvent<DeleteRequest> value) { }

	public void remove_OnAuthenticationDeleteResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void remove_OnAuthenticationGetEntityTokenRequestEvent(PlayFabRequestEvent<GetEntityTokenRequest> value) { }

	public void remove_OnAuthenticationGetEntityTokenResultEvent(PlayFabResultEvent<GetEntityTokenResponse> value) { }

	public void remove_OnAuthenticationValidateEntityTokenRequestEvent(PlayFabRequestEvent<ValidateEntityTokenRequest> value) { }

	public void remove_OnAuthenticationValidateEntityTokenResultEvent(PlayFabResultEvent<ValidateEntityTokenResponse> value) { }

	public void remove_OnCancelTradeRequestEvent(PlayFabRequestEvent<CancelTradeRequest> value) { }

	public void remove_OnCancelTradeResultEvent(PlayFabResultEvent<CancelTradeResponse> value) { }

	public void remove_OnCloudScriptExecuteEntityCloudScriptRequestEvent(PlayFabRequestEvent<ExecuteEntityCloudScriptRequest> value) { }

	public void remove_OnCloudScriptExecuteEntityCloudScriptResultEvent(PlayFabResultEvent<ExecuteCloudScriptResult> value) { }

	public void remove_OnCloudScriptExecuteFunctionRequestEvent(PlayFabRequestEvent<ExecuteFunctionRequest> value) { }

	public void remove_OnCloudScriptExecuteFunctionResultEvent(PlayFabResultEvent<ExecuteFunctionResult> value) { }

	public void remove_OnCloudScriptGetFunctionRequestEvent(PlayFabRequestEvent<GetFunctionRequest> value) { }

	public void remove_OnCloudScriptGetFunctionResultEvent(PlayFabResultEvent<GetFunctionResult> value) { }

	public void remove_OnCloudScriptListEventHubFunctionsRequestEvent(PlayFabRequestEvent<ListFunctionsRequest> value) { }

	public void remove_OnCloudScriptListEventHubFunctionsResultEvent(PlayFabResultEvent<ListEventHubFunctionsResult> value) { }

	public void remove_OnCloudScriptListFunctionsRequestEvent(PlayFabRequestEvent<ListFunctionsRequest> value) { }

	public void remove_OnCloudScriptListFunctionsResultEvent(PlayFabResultEvent<ListFunctionsResult> value) { }

	public void remove_OnCloudScriptListHttpFunctionsRequestEvent(PlayFabRequestEvent<ListFunctionsRequest> value) { }

	public void remove_OnCloudScriptListHttpFunctionsResultEvent(PlayFabResultEvent<ListHttpFunctionsResult> value) { }

	public void remove_OnCloudScriptListQueuedFunctionsRequestEvent(PlayFabRequestEvent<ListFunctionsRequest> value) { }

	public void remove_OnCloudScriptListQueuedFunctionsResultEvent(PlayFabResultEvent<ListQueuedFunctionsResult> value) { }

	public void remove_OnCloudScriptPostFunctionResultForEntityTriggeredActionRequestEvent(PlayFabRequestEvent<PostFunctionResultForEntityTriggeredActionRequest> value) { }

	public void remove_OnCloudScriptPostFunctionResultForEntityTriggeredActionResultEvent(PlayFabResultEvent<EmptyResult> value) { }

	public void remove_OnCloudScriptPostFunctionResultForFunctionExecutionRequestEvent(PlayFabRequestEvent<PostFunctionResultForFunctionExecutionRequest> value) { }

	public void remove_OnCloudScriptPostFunctionResultForFunctionExecutionResultEvent(PlayFabResultEvent<EmptyResult> value) { }

	public void remove_OnCloudScriptPostFunctionResultForPlayerTriggeredActionRequestEvent(PlayFabRequestEvent<PostFunctionResultForPlayerTriggeredActionRequest> value) { }

	public void remove_OnCloudScriptPostFunctionResultForPlayerTriggeredActionResultEvent(PlayFabResultEvent<EmptyResult> value) { }

	public void remove_OnCloudScriptPostFunctionResultForScheduledTaskRequestEvent(PlayFabRequestEvent<PostFunctionResultForScheduledTaskRequest> value) { }

	public void remove_OnCloudScriptPostFunctionResultForScheduledTaskResultEvent(PlayFabResultEvent<EmptyResult> value) { }

	public void remove_OnCloudScriptRegisterEventHubFunctionRequestEvent(PlayFabRequestEvent<RegisterEventHubFunctionRequest> value) { }

	public void remove_OnCloudScriptRegisterEventHubFunctionResultEvent(PlayFabResultEvent<EmptyResult> value) { }

	public void remove_OnCloudScriptRegisterHttpFunctionRequestEvent(PlayFabRequestEvent<RegisterHttpFunctionRequest> value) { }

	public void remove_OnCloudScriptRegisterHttpFunctionResultEvent(PlayFabResultEvent<EmptyResult> value) { }

	public void remove_OnCloudScriptRegisterQueuedFunctionRequestEvent(PlayFabRequestEvent<RegisterQueuedFunctionRequest> value) { }

	public void remove_OnCloudScriptRegisterQueuedFunctionResultEvent(PlayFabResultEvent<EmptyResult> value) { }

	public void remove_OnCloudScriptUnregisterFunctionRequestEvent(PlayFabRequestEvent<UnregisterFunctionRequest> value) { }

	public void remove_OnCloudScriptUnregisterFunctionResultEvent(PlayFabResultEvent<EmptyResult> value) { }

	public void remove_OnConfirmPurchaseRequestEvent(PlayFabRequestEvent<ConfirmPurchaseRequest> value) { }

	public void remove_OnConfirmPurchaseResultEvent(PlayFabResultEvent<ConfirmPurchaseResult> value) { }

	public void remove_OnConsumeItemRequestEvent(PlayFabRequestEvent<ConsumeItemRequest> value) { }

	public void remove_OnConsumeItemResultEvent(PlayFabResultEvent<ConsumeItemResult> value) { }

	public void remove_OnConsumeMicrosoftStoreEntitlementsRequestEvent(PlayFabRequestEvent<ConsumeMicrosoftStoreEntitlementsRequest> value) { }

	public void remove_OnConsumeMicrosoftStoreEntitlementsResultEvent(PlayFabResultEvent<ConsumeMicrosoftStoreEntitlementsResponse> value) { }

	public void remove_OnConsumePS5EntitlementsRequestEvent(PlayFabRequestEvent<ConsumePS5EntitlementsRequest> value) { }

	public void remove_OnConsumePS5EntitlementsResultEvent(PlayFabResultEvent<ConsumePS5EntitlementsResult> value) { }

	public void remove_OnConsumePSNEntitlementsRequestEvent(PlayFabRequestEvent<ConsumePSNEntitlementsRequest> value) { }

	public void remove_OnConsumePSNEntitlementsResultEvent(PlayFabResultEvent<ConsumePSNEntitlementsResult> value) { }

	public void remove_OnConsumeXboxEntitlementsRequestEvent(PlayFabRequestEvent<ConsumeXboxEntitlementsRequest> value) { }

	public void remove_OnConsumeXboxEntitlementsResultEvent(PlayFabResultEvent<ConsumeXboxEntitlementsResult> value) { }

	public void remove_OnCreateSharedGroupRequestEvent(PlayFabRequestEvent<CreateSharedGroupRequest> value) { }

	public void remove_OnCreateSharedGroupResultEvent(PlayFabResultEvent<CreateSharedGroupResult> value) { }

	public void remove_OnDataAbortFileUploadsRequestEvent(PlayFabRequestEvent<AbortFileUploadsRequest> value) { }

	public void remove_OnDataAbortFileUploadsResultEvent(PlayFabResultEvent<AbortFileUploadsResponse> value) { }

	public void remove_OnDataDeleteFilesRequestEvent(PlayFabRequestEvent<DeleteFilesRequest> value) { }

	public void remove_OnDataDeleteFilesResultEvent(PlayFabResultEvent<DeleteFilesResponse> value) { }

	public void remove_OnDataFinalizeFileUploadsRequestEvent(PlayFabRequestEvent<FinalizeFileUploadsRequest> value) { }

	public void remove_OnDataFinalizeFileUploadsResultEvent(PlayFabResultEvent<FinalizeFileUploadsResponse> value) { }

	public void remove_OnDataGetFilesRequestEvent(PlayFabRequestEvent<GetFilesRequest> value) { }

	public void remove_OnDataGetFilesResultEvent(PlayFabResultEvent<GetFilesResponse> value) { }

	public void remove_OnDataGetObjectsRequestEvent(PlayFabRequestEvent<GetObjectsRequest> value) { }

	public void remove_OnDataGetObjectsResultEvent(PlayFabResultEvent<GetObjectsResponse> value) { }

	public void remove_OnDataInitiateFileUploadsRequestEvent(PlayFabRequestEvent<InitiateFileUploadsRequest> value) { }

	public void remove_OnDataInitiateFileUploadsResultEvent(PlayFabResultEvent<InitiateFileUploadsResponse> value) { }

	public void remove_OnDataSetObjectsRequestEvent(PlayFabRequestEvent<SetObjectsRequest> value) { }

	public void remove_OnDataSetObjectsResultEvent(PlayFabResultEvent<SetObjectsResponse> value) { }

	public void remove_OnDeletePlayerCustomPropertiesRequestEvent(PlayFabRequestEvent<DeletePlayerCustomPropertiesRequest> value) { }

	public void remove_OnDeletePlayerCustomPropertiesResultEvent(PlayFabResultEvent<DeletePlayerCustomPropertiesResult> value) { }

	public void remove_OnEconomyAddInventoryItemsRequestEvent(PlayFabRequestEvent<AddInventoryItemsRequest> value) { }

	public void remove_OnEconomyAddInventoryItemsResultEvent(PlayFabResultEvent<AddInventoryItemsResponse> value) { }

	public void remove_OnEconomyCreateDraftItemRequestEvent(PlayFabRequestEvent<CreateDraftItemRequest> value) { }

	public void remove_OnEconomyCreateDraftItemResultEvent(PlayFabResultEvent<CreateDraftItemResponse> value) { }

	public void remove_OnEconomyCreateUploadUrlsRequestEvent(PlayFabRequestEvent<CreateUploadUrlsRequest> value) { }

	public void remove_OnEconomyCreateUploadUrlsResultEvent(PlayFabResultEvent<CreateUploadUrlsResponse> value) { }

	public void remove_OnEconomyDeleteEntityItemReviewsRequestEvent(PlayFabRequestEvent<DeleteEntityItemReviewsRequest> value) { }

	public void remove_OnEconomyDeleteEntityItemReviewsResultEvent(PlayFabResultEvent<DeleteEntityItemReviewsResponse> value) { }

	public void remove_OnEconomyDeleteInventoryCollectionRequestEvent(PlayFabRequestEvent<DeleteInventoryCollectionRequest> value) { }

	public void remove_OnEconomyDeleteInventoryCollectionResultEvent(PlayFabResultEvent<DeleteInventoryCollectionResponse> value) { }

	public void remove_OnEconomyDeleteInventoryItemsRequestEvent(PlayFabRequestEvent<DeleteInventoryItemsRequest> value) { }

	public void remove_OnEconomyDeleteInventoryItemsResultEvent(PlayFabResultEvent<DeleteInventoryItemsResponse> value) { }

	public void remove_OnEconomyDeleteItemRequestEvent(PlayFabRequestEvent<DeleteItemRequest> value) { }

	public void remove_OnEconomyDeleteItemResultEvent(PlayFabResultEvent<DeleteItemResponse> value) { }

	public void remove_OnEconomyExecuteInventoryOperationsRequestEvent(PlayFabRequestEvent<ExecuteInventoryOperationsRequest> value) { }

	public void remove_OnEconomyExecuteInventoryOperationsResultEvent(PlayFabResultEvent<ExecuteInventoryOperationsResponse> value) { }

	public void remove_OnEconomyExecuteTransferOperationsRequestEvent(PlayFabRequestEvent<ExecuteTransferOperationsRequest> value) { }

	public void remove_OnEconomyExecuteTransferOperationsResultEvent(PlayFabResultEvent<ExecuteTransferOperationsResponse> value) { }

	public void remove_OnEconomyGetCatalogConfigRequestEvent(PlayFabRequestEvent<GetCatalogConfigRequest> value) { }

	public void remove_OnEconomyGetCatalogConfigResultEvent(PlayFabResultEvent<GetCatalogConfigResponse> value) { }

	public void remove_OnEconomyGetDraftItemRequestEvent(PlayFabRequestEvent<GetDraftItemRequest> value) { }

	public void remove_OnEconomyGetDraftItemResultEvent(PlayFabResultEvent<GetDraftItemResponse> value) { }

	public void remove_OnEconomyGetDraftItemsRequestEvent(PlayFabRequestEvent<GetDraftItemsRequest> value) { }

	public void remove_OnEconomyGetDraftItemsResultEvent(PlayFabResultEvent<GetDraftItemsResponse> value) { }

	public void remove_OnEconomyGetEntityDraftItemsRequestEvent(PlayFabRequestEvent<GetEntityDraftItemsRequest> value) { }

	public void remove_OnEconomyGetEntityDraftItemsResultEvent(PlayFabResultEvent<GetEntityDraftItemsResponse> value) { }

	public void remove_OnEconomyGetEntityItemReviewRequestEvent(PlayFabRequestEvent<GetEntityItemReviewRequest> value) { }

	public void remove_OnEconomyGetEntityItemReviewResultEvent(PlayFabResultEvent<GetEntityItemReviewResponse> value) { }

	public void remove_OnEconomyGetInventoryCollectionIdsRequestEvent(PlayFabRequestEvent<GetInventoryCollectionIdsRequest> value) { }

	public void remove_OnEconomyGetInventoryCollectionIdsResultEvent(PlayFabResultEvent<GetInventoryCollectionIdsResponse> value) { }

	public void remove_OnEconomyGetInventoryItemsRequestEvent(PlayFabRequestEvent<GetInventoryItemsRequest> value) { }

	public void remove_OnEconomyGetInventoryItemsResultEvent(PlayFabResultEvent<GetInventoryItemsResponse> value) { }

	public void remove_OnEconomyGetInventoryOperationStatusRequestEvent(PlayFabRequestEvent<GetInventoryOperationStatusRequest> value) { }

	public void remove_OnEconomyGetInventoryOperationStatusResultEvent(PlayFabResultEvent<GetInventoryOperationStatusResponse> value) { }

	public void remove_OnEconomyGetItemContainersRequestEvent(PlayFabRequestEvent<GetItemContainersRequest> value) { }

	public void remove_OnEconomyGetItemContainersResultEvent(PlayFabResultEvent<GetItemContainersResponse> value) { }

	public void remove_OnEconomyGetItemModerationStateRequestEvent(PlayFabRequestEvent<GetItemModerationStateRequest> value) { }

	public void remove_OnEconomyGetItemModerationStateResultEvent(PlayFabResultEvent<GetItemModerationStateResponse> value) { }

	public void remove_OnEconomyGetItemPublishStatusRequestEvent(PlayFabRequestEvent<GetItemPublishStatusRequest> value) { }

	public void remove_OnEconomyGetItemPublishStatusResultEvent(PlayFabResultEvent<GetItemPublishStatusResponse> value) { }

	public void remove_OnEconomyGetItemRequestEvent(PlayFabRequestEvent<GetItemRequest> value) { }

	public void remove_OnEconomyGetItemResultEvent(PlayFabResultEvent<GetItemResponse> value) { }

	public void remove_OnEconomyGetItemReviewsRequestEvent(PlayFabRequestEvent<GetItemReviewsRequest> value) { }

	public void remove_OnEconomyGetItemReviewsResultEvent(PlayFabResultEvent<GetItemReviewsResponse> value) { }

	public void remove_OnEconomyGetItemReviewSummaryRequestEvent(PlayFabRequestEvent<GetItemReviewSummaryRequest> value) { }

	public void remove_OnEconomyGetItemReviewSummaryResultEvent(PlayFabResultEvent<GetItemReviewSummaryResponse> value) { }

	public void remove_OnEconomyGetItemsRequestEvent(PlayFabRequestEvent<GetItemsRequest> value) { }

	public void remove_OnEconomyGetItemsResultEvent(PlayFabResultEvent<GetItemsResponse> value) { }

	public void remove_OnEconomyGetTransactionHistoryRequestEvent(PlayFabRequestEvent<GetTransactionHistoryRequest> value) { }

	public void remove_OnEconomyGetTransactionHistoryResultEvent(PlayFabResultEvent<GetTransactionHistoryResponse> value) { }

	public void remove_OnEconomyPublishDraftItemRequestEvent(PlayFabRequestEvent<PublishDraftItemRequest> value) { }

	public void remove_OnEconomyPublishDraftItemResultEvent(PlayFabResultEvent<PublishDraftItemResponse> value) { }

	public void remove_OnEconomyPurchaseInventoryItemsRequestEvent(PlayFabRequestEvent<PurchaseInventoryItemsRequest> value) { }

	public void remove_OnEconomyPurchaseInventoryItemsResultEvent(PlayFabResultEvent<PurchaseInventoryItemsResponse> value) { }

	public void remove_OnEconomyRedeemAppleAppStoreInventoryItemsRequestEvent(PlayFabRequestEvent<RedeemAppleAppStoreInventoryItemsRequest> value) { }

	public void remove_OnEconomyRedeemAppleAppStoreInventoryItemsResultEvent(PlayFabResultEvent<RedeemAppleAppStoreInventoryItemsResponse> value) { }

	public void remove_OnEconomyRedeemAppleAppStoreWithJwsInventoryItemsRequestEvent(PlayFabRequestEvent<RedeemAppleAppStoreWithJwsInventoryItemsRequest> value) { }

	public void remove_OnEconomyRedeemAppleAppStoreWithJwsInventoryItemsResultEvent(PlayFabResultEvent<RedeemAppleAppStoreWithJwsInventoryItemsResponse> value) { }

	public void remove_OnEconomyRedeemGooglePlayInventoryItemsRequestEvent(PlayFabRequestEvent<RedeemGooglePlayInventoryItemsRequest> value) { }

	public void remove_OnEconomyRedeemGooglePlayInventoryItemsResultEvent(PlayFabResultEvent<RedeemGooglePlayInventoryItemsResponse> value) { }

	public void remove_OnEconomyRedeemMicrosoftStoreInventoryItemsRequestEvent(PlayFabRequestEvent<RedeemMicrosoftStoreInventoryItemsRequest> value) { }

	public void remove_OnEconomyRedeemMicrosoftStoreInventoryItemsResultEvent(PlayFabResultEvent<RedeemMicrosoftStoreInventoryItemsResponse> value) { }

	public void remove_OnEconomyRedeemNintendoEShopInventoryItemsRequestEvent(PlayFabRequestEvent<RedeemNintendoEShopInventoryItemsRequest> value) { }

	public void remove_OnEconomyRedeemNintendoEShopInventoryItemsResultEvent(PlayFabResultEvent<RedeemNintendoEShopInventoryItemsResponse> value) { }

	public void remove_OnEconomyRedeemPlayStationStoreInventoryItemsRequestEvent(PlayFabRequestEvent<RedeemPlayStationStoreInventoryItemsRequest> value) { }

	public void remove_OnEconomyRedeemPlayStationStoreInventoryItemsResultEvent(PlayFabResultEvent<RedeemPlayStationStoreInventoryItemsResponse> value) { }

	public void remove_OnEconomyRedeemSteamInventoryItemsRequestEvent(PlayFabRequestEvent<RedeemSteamInventoryItemsRequest> value) { }

	public void remove_OnEconomyRedeemSteamInventoryItemsResultEvent(PlayFabResultEvent<RedeemSteamInventoryItemsResponse> value) { }

	public void remove_OnEconomyReportItemRequestEvent(PlayFabRequestEvent<ReportItemRequest> value) { }

	public void remove_OnEconomyReportItemResultEvent(PlayFabResultEvent<ReportItemResponse> value) { }

	public void remove_OnEconomyReportItemReviewRequestEvent(PlayFabRequestEvent<ReportItemReviewRequest> value) { }

	public void remove_OnEconomyReportItemReviewResultEvent(PlayFabResultEvent<ReportItemReviewResponse> value) { }

	public void remove_OnEconomyReviewItemRequestEvent(PlayFabRequestEvent<ReviewItemRequest> value) { }

	public void remove_OnEconomyReviewItemResultEvent(PlayFabResultEvent<ReviewItemResponse> value) { }

	public void remove_OnEconomySearchItemsRequestEvent(PlayFabRequestEvent<SearchItemsRequest> value) { }

	public void remove_OnEconomySearchItemsResultEvent(PlayFabResultEvent<SearchItemsResponse> value) { }

	public void remove_OnEconomySetItemModerationStateRequestEvent(PlayFabRequestEvent<SetItemModerationStateRequest> value) { }

	public void remove_OnEconomySetItemModerationStateResultEvent(PlayFabResultEvent<SetItemModerationStateResponse> value) { }

	public void remove_OnEconomySubmitItemReviewVoteRequestEvent(PlayFabRequestEvent<SubmitItemReviewVoteRequest> value) { }

	public void remove_OnEconomySubmitItemReviewVoteResultEvent(PlayFabResultEvent<SubmitItemReviewVoteResponse> value) { }

	public void remove_OnEconomySubtractInventoryItemsRequestEvent(PlayFabRequestEvent<SubtractInventoryItemsRequest> value) { }

	public void remove_OnEconomySubtractInventoryItemsResultEvent(PlayFabResultEvent<SubtractInventoryItemsResponse> value) { }

	public void remove_OnEconomyTakedownItemReviewsRequestEvent(PlayFabRequestEvent<TakedownItemReviewsRequest> value) { }

	public void remove_OnEconomyTakedownItemReviewsResultEvent(PlayFabResultEvent<TakedownItemReviewsResponse> value) { }

	public void remove_OnEconomyTransferInventoryItemsRequestEvent(PlayFabRequestEvent<TransferInventoryItemsRequest> value) { }

	public void remove_OnEconomyTransferInventoryItemsResultEvent(PlayFabResultEvent<TransferInventoryItemsResponse> value) { }

	public void remove_OnEconomyUpdateCatalogConfigRequestEvent(PlayFabRequestEvent<UpdateCatalogConfigRequest> value) { }

	public void remove_OnEconomyUpdateCatalogConfigResultEvent(PlayFabResultEvent<UpdateCatalogConfigResponse> value) { }

	public void remove_OnEconomyUpdateDraftItemRequestEvent(PlayFabRequestEvent<UpdateDraftItemRequest> value) { }

	public void remove_OnEconomyUpdateDraftItemResultEvent(PlayFabResultEvent<UpdateDraftItemResponse> value) { }

	public void remove_OnEconomyUpdateInventoryItemsRequestEvent(PlayFabRequestEvent<UpdateInventoryItemsRequest> value) { }

	public void remove_OnEconomyUpdateInventoryItemsResultEvent(PlayFabResultEvent<UpdateInventoryItemsResponse> value) { }

	public void remove_OnEventsCreateTelemetryKeyRequestEvent(PlayFabRequestEvent<CreateTelemetryKeyRequest> value) { }

	public void remove_OnEventsCreateTelemetryKeyResultEvent(PlayFabResultEvent<CreateTelemetryKeyResponse> value) { }

	public void remove_OnEventsDeleteDataConnectionRequestEvent(PlayFabRequestEvent<DeleteDataConnectionRequest> value) { }

	public void remove_OnEventsDeleteDataConnectionResultEvent(PlayFabResultEvent<DeleteDataConnectionResponse> value) { }

	public void remove_OnEventsDeleteTelemetryKeyRequestEvent(PlayFabRequestEvent<DeleteTelemetryKeyRequest> value) { }

	public void remove_OnEventsDeleteTelemetryKeyResultEvent(PlayFabResultEvent<DeleteTelemetryKeyResponse> value) { }

	public void remove_OnEventsGetDataConnectionRequestEvent(PlayFabRequestEvent<GetDataConnectionRequest> value) { }

	public void remove_OnEventsGetDataConnectionResultEvent(PlayFabResultEvent<GetDataConnectionResponse> value) { }

	public void remove_OnEventsGetTelemetryKeyRequestEvent(PlayFabRequestEvent<GetTelemetryKeyRequest> value) { }

	public void remove_OnEventsGetTelemetryKeyResultEvent(PlayFabResultEvent<GetTelemetryKeyResponse> value) { }

	public void remove_OnEventsListDataConnectionsRequestEvent(PlayFabRequestEvent<ListDataConnectionsRequest> value) { }

	public void remove_OnEventsListDataConnectionsResultEvent(PlayFabResultEvent<ListDataConnectionsResponse> value) { }

	public void remove_OnEventsListTelemetryKeysRequestEvent(PlayFabRequestEvent<ListTelemetryKeysRequest> value) { }

	public void remove_OnEventsListTelemetryKeysResultEvent(PlayFabResultEvent<ListTelemetryKeysResponse> value) { }

	public void remove_OnEventsSetDataConnectionActiveRequestEvent(PlayFabRequestEvent<SetDataConnectionActiveRequest> value) { }

	public void remove_OnEventsSetDataConnectionActiveResultEvent(PlayFabResultEvent<SetDataConnectionActiveResponse> value) { }

	public void remove_OnEventsSetDataConnectionRequestEvent(PlayFabRequestEvent<SetDataConnectionRequest> value) { }

	public void remove_OnEventsSetDataConnectionResultEvent(PlayFabResultEvent<SetDataConnectionResponse> value) { }

	public void remove_OnEventsSetTelemetryKeyActiveRequestEvent(PlayFabRequestEvent<SetTelemetryKeyActiveRequest> value) { }

	public void remove_OnEventsSetTelemetryKeyActiveResultEvent(PlayFabResultEvent<SetTelemetryKeyActiveResponse> value) { }

	public void remove_OnEventsWriteEventsRequestEvent(PlayFabRequestEvent<WriteEventsRequest> value) { }

	public void remove_OnEventsWriteEventsResultEvent(PlayFabResultEvent<WriteEventsResponse> value) { }

	public void remove_OnEventsWriteTelemetryEventsRequestEvent(PlayFabRequestEvent<WriteEventsRequest> value) { }

	public void remove_OnEventsWriteTelemetryEventsResultEvent(PlayFabResultEvent<WriteEventsResponse> value) { }

	public void remove_OnExecuteCloudScriptRequestEvent(PlayFabRequestEvent<ExecuteCloudScriptRequest> value) { }

	public void remove_OnExecuteCloudScriptResultEvent(PlayFabResultEvent<ExecuteCloudScriptResult> value) { }

	public void remove_OnExperimentationCreateExclusionGroupRequestEvent(PlayFabRequestEvent<CreateExclusionGroupRequest> value) { }

	public void remove_OnExperimentationCreateExclusionGroupResultEvent(PlayFabResultEvent<CreateExclusionGroupResult> value) { }

	public void remove_OnExperimentationCreateExperimentRequestEvent(PlayFabRequestEvent<CreateExperimentRequest> value) { }

	public void remove_OnExperimentationCreateExperimentResultEvent(PlayFabResultEvent<CreateExperimentResult> value) { }

	public void remove_OnExperimentationDeleteExclusionGroupRequestEvent(PlayFabRequestEvent<DeleteExclusionGroupRequest> value) { }

	public void remove_OnExperimentationDeleteExclusionGroupResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void remove_OnExperimentationDeleteExperimentRequestEvent(PlayFabRequestEvent<DeleteExperimentRequest> value) { }

	public void remove_OnExperimentationDeleteExperimentResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void remove_OnExperimentationGetExclusionGroupsRequestEvent(PlayFabRequestEvent<GetExclusionGroupsRequest> value) { }

	public void remove_OnExperimentationGetExclusionGroupsResultEvent(PlayFabResultEvent<GetExclusionGroupsResult> value) { }

	public void remove_OnExperimentationGetExclusionGroupTrafficRequestEvent(PlayFabRequestEvent<GetExclusionGroupTrafficRequest> value) { }

	public void remove_OnExperimentationGetExclusionGroupTrafficResultEvent(PlayFabResultEvent<GetExclusionGroupTrafficResult> value) { }

	public void remove_OnExperimentationGetExperimentsRequestEvent(PlayFabRequestEvent<GetExperimentsRequest> value) { }

	public void remove_OnExperimentationGetExperimentsResultEvent(PlayFabResultEvent<GetExperimentsResult> value) { }

	public void remove_OnExperimentationGetLatestScorecardRequestEvent(PlayFabRequestEvent<GetLatestScorecardRequest> value) { }

	public void remove_OnExperimentationGetLatestScorecardResultEvent(PlayFabResultEvent<GetLatestScorecardResult> value) { }

	public void remove_OnExperimentationGetTreatmentAssignmentRequestEvent(PlayFabRequestEvent<GetTreatmentAssignmentRequest> value) { }

	public void remove_OnExperimentationGetTreatmentAssignmentResultEvent(PlayFabResultEvent<GetTreatmentAssignmentResult> value) { }

	public void remove_OnExperimentationStartExperimentRequestEvent(PlayFabRequestEvent<StartExperimentRequest> value) { }

	public void remove_OnExperimentationStartExperimentResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void remove_OnExperimentationStopExperimentRequestEvent(PlayFabRequestEvent<StopExperimentRequest> value) { }

	public void remove_OnExperimentationStopExperimentResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void remove_OnExperimentationUpdateExclusionGroupRequestEvent(PlayFabRequestEvent<UpdateExclusionGroupRequest> value) { }

	public void remove_OnExperimentationUpdateExclusionGroupResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void remove_OnExperimentationUpdateExperimentRequestEvent(PlayFabRequestEvent<UpdateExperimentRequest> value) { }

	public void remove_OnExperimentationUpdateExperimentResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void remove_OnGetAccountInfoRequestEvent(PlayFabRequestEvent<GetAccountInfoRequest> value) { }

	public void remove_OnGetAccountInfoResultEvent(PlayFabResultEvent<GetAccountInfoResult> value) { }

	public void remove_OnGetAdPlacementsRequestEvent(PlayFabRequestEvent<GetAdPlacementsRequest> value) { }

	public void remove_OnGetAdPlacementsResultEvent(PlayFabResultEvent<GetAdPlacementsResult> value) { }

	public void remove_OnGetAllUsersCharactersRequestEvent(PlayFabRequestEvent<ListUsersCharactersRequest> value) { }

	public void remove_OnGetAllUsersCharactersResultEvent(PlayFabResultEvent<ListUsersCharactersResult> value) { }

	public void remove_OnGetCatalogItemsRequestEvent(PlayFabRequestEvent<GetCatalogItemsRequest> value) { }

	public void remove_OnGetCatalogItemsResultEvent(PlayFabResultEvent<GetCatalogItemsResult> value) { }

	public void remove_OnGetCharacterDataRequestEvent(PlayFabRequestEvent<GetCharacterDataRequest> value) { }

	public void remove_OnGetCharacterDataResultEvent(PlayFabResultEvent<GetCharacterDataResult> value) { }

	public void remove_OnGetCharacterInventoryRequestEvent(PlayFabRequestEvent<GetCharacterInventoryRequest> value) { }

	public void remove_OnGetCharacterInventoryResultEvent(PlayFabResultEvent<GetCharacterInventoryResult> value) { }

	public void remove_OnGetCharacterLeaderboardRequestEvent(PlayFabRequestEvent<GetCharacterLeaderboardRequest> value) { }

	public void remove_OnGetCharacterLeaderboardResultEvent(PlayFabResultEvent<GetCharacterLeaderboardResult> value) { }

	public void remove_OnGetCharacterReadOnlyDataRequestEvent(PlayFabRequestEvent<GetCharacterDataRequest> value) { }

	public void remove_OnGetCharacterReadOnlyDataResultEvent(PlayFabResultEvent<GetCharacterDataResult> value) { }

	public void remove_OnGetCharacterStatisticsRequestEvent(PlayFabRequestEvent<GetCharacterStatisticsRequest> value) { }

	public void remove_OnGetCharacterStatisticsResultEvent(PlayFabResultEvent<GetCharacterStatisticsResult> value) { }

	public void remove_OnGetContentDownloadUrlRequestEvent(PlayFabRequestEvent<GetContentDownloadUrlRequest> value) { }

	public void remove_OnGetContentDownloadUrlResultEvent(PlayFabResultEvent<GetContentDownloadUrlResult> value) { }

	public void remove_OnGetFriendLeaderboardAroundPlayerRequestEvent(PlayFabRequestEvent<GetFriendLeaderboardAroundPlayerRequest> value) { }

	public void remove_OnGetFriendLeaderboardAroundPlayerResultEvent(PlayFabResultEvent<GetFriendLeaderboardAroundPlayerResult> value) { }

	public void remove_OnGetFriendLeaderboardRequestEvent(PlayFabRequestEvent<GetFriendLeaderboardRequest> value) { }

	public void remove_OnGetFriendLeaderboardResultEvent(PlayFabResultEvent<GetLeaderboardResult> value) { }

	public void remove_OnGetFriendsListRequestEvent(PlayFabRequestEvent<GetFriendsListRequest> value) { }

	public void remove_OnGetFriendsListResultEvent(PlayFabResultEvent<GetFriendsListResult> value) { }

	public void remove_OnGetLeaderboardAroundCharacterRequestEvent(PlayFabRequestEvent<GetLeaderboardAroundCharacterRequest> value) { }

	public void remove_OnGetLeaderboardAroundCharacterResultEvent(PlayFabResultEvent<GetLeaderboardAroundCharacterResult> value) { }

	public void remove_OnGetLeaderboardAroundPlayerRequestEvent(PlayFabRequestEvent<GetLeaderboardAroundPlayerRequest> value) { }

	public void remove_OnGetLeaderboardAroundPlayerResultEvent(PlayFabResultEvent<GetLeaderboardAroundPlayerResult> value) { }

	public void remove_OnGetLeaderboardForUserCharactersRequestEvent(PlayFabRequestEvent<GetLeaderboardForUsersCharactersRequest> value) { }

	public void remove_OnGetLeaderboardForUserCharactersResultEvent(PlayFabResultEvent<GetLeaderboardForUsersCharactersResult> value) { }

	public void remove_OnGetLeaderboardRequestEvent(PlayFabRequestEvent<GetLeaderboardRequest> value) { }

	public void remove_OnGetLeaderboardResultEvent(PlayFabResultEvent<GetLeaderboardResult> value) { }

	public void remove_OnGetPaymentTokenRequestEvent(PlayFabRequestEvent<GetPaymentTokenRequest> value) { }

	public void remove_OnGetPaymentTokenResultEvent(PlayFabResultEvent<GetPaymentTokenResult> value) { }

	public void remove_OnGetPhotonAuthenticationTokenRequestEvent(PlayFabRequestEvent<GetPhotonAuthenticationTokenRequest> value) { }

	public void remove_OnGetPhotonAuthenticationTokenResultEvent(PlayFabResultEvent<GetPhotonAuthenticationTokenResult> value) { }

	public void remove_OnGetPlayerCombinedInfoRequestEvent(PlayFabRequestEvent<GetPlayerCombinedInfoRequest> value) { }

	public void remove_OnGetPlayerCombinedInfoResultEvent(PlayFabResultEvent<GetPlayerCombinedInfoResult> value) { }

	public void remove_OnGetPlayerCustomPropertyRequestEvent(PlayFabRequestEvent<GetPlayerCustomPropertyRequest> value) { }

	public void remove_OnGetPlayerCustomPropertyResultEvent(PlayFabResultEvent<GetPlayerCustomPropertyResult> value) { }

	public void remove_OnGetPlayerProfileRequestEvent(PlayFabRequestEvent<GetPlayerProfileRequest> value) { }

	public void remove_OnGetPlayerProfileResultEvent(PlayFabResultEvent<GetPlayerProfileResult> value) { }

	public void remove_OnGetPlayerSegmentsRequestEvent(PlayFabRequestEvent<GetPlayerSegmentsRequest> value) { }

	public void remove_OnGetPlayerSegmentsResultEvent(PlayFabResultEvent<GetPlayerSegmentsResult> value) { }

	public void remove_OnGetPlayerStatisticsRequestEvent(PlayFabRequestEvent<GetPlayerStatisticsRequest> value) { }

	public void remove_OnGetPlayerStatisticsResultEvent(PlayFabResultEvent<GetPlayerStatisticsResult> value) { }

	public void remove_OnGetPlayerStatisticVersionsRequestEvent(PlayFabRequestEvent<GetPlayerStatisticVersionsRequest> value) { }

	public void remove_OnGetPlayerStatisticVersionsResultEvent(PlayFabResultEvent<GetPlayerStatisticVersionsResult> value) { }

	public void remove_OnGetPlayerTagsRequestEvent(PlayFabRequestEvent<GetPlayerTagsRequest> value) { }

	public void remove_OnGetPlayerTagsResultEvent(PlayFabResultEvent<GetPlayerTagsResult> value) { }

	public void remove_OnGetPlayerTradesRequestEvent(PlayFabRequestEvent<GetPlayerTradesRequest> value) { }

	public void remove_OnGetPlayerTradesResultEvent(PlayFabResultEvent<GetPlayerTradesResponse> value) { }

	public void remove_OnGetPlayFabIDsFromBattleNetAccountIdsRequestEvent(PlayFabRequestEvent<GetPlayFabIDsFromBattleNetAccountIdsRequest> value) { }

	public void remove_OnGetPlayFabIDsFromBattleNetAccountIdsResultEvent(PlayFabResultEvent<GetPlayFabIDsFromBattleNetAccountIdsResult> value) { }

	public void remove_OnGetPlayFabIDsFromFacebookIDsRequestEvent(PlayFabRequestEvent<GetPlayFabIDsFromFacebookIDsRequest> value) { }

	public void remove_OnGetPlayFabIDsFromFacebookIDsResultEvent(PlayFabResultEvent<GetPlayFabIDsFromFacebookIDsResult> value) { }

	public void remove_OnGetPlayFabIDsFromFacebookInstantGamesIdsRequestEvent(PlayFabRequestEvent<GetPlayFabIDsFromFacebookInstantGamesIdsRequest> value) { }

	public void remove_OnGetPlayFabIDsFromFacebookInstantGamesIdsResultEvent(PlayFabResultEvent<GetPlayFabIDsFromFacebookInstantGamesIdsResult> value) { }

	public void remove_OnGetPlayFabIDsFromGameCenterIDsRequestEvent(PlayFabRequestEvent<GetPlayFabIDsFromGameCenterIDsRequest> value) { }

	public void remove_OnGetPlayFabIDsFromGameCenterIDsResultEvent(PlayFabResultEvent<GetPlayFabIDsFromGameCenterIDsResult> value) { }

	public void remove_OnGetPlayFabIDsFromGenericIDsRequestEvent(PlayFabRequestEvent<GetPlayFabIDsFromGenericIDsRequest> value) { }

	public void remove_OnGetPlayFabIDsFromGenericIDsResultEvent(PlayFabResultEvent<GetPlayFabIDsFromGenericIDsResult> value) { }

	public void remove_OnGetPlayFabIDsFromGoogleIDsRequestEvent(PlayFabRequestEvent<GetPlayFabIDsFromGoogleIDsRequest> value) { }

	public void remove_OnGetPlayFabIDsFromGoogleIDsResultEvent(PlayFabResultEvent<GetPlayFabIDsFromGoogleIDsResult> value) { }

	public void remove_OnGetPlayFabIDsFromGooglePlayGamesPlayerIDsRequestEvent(PlayFabRequestEvent<GetPlayFabIDsFromGooglePlayGamesPlayerIDsRequest> value) { }

	public void remove_OnGetPlayFabIDsFromGooglePlayGamesPlayerIDsResultEvent(PlayFabResultEvent<GetPlayFabIDsFromGooglePlayGamesPlayerIDsResult> value) { }

	public void remove_OnGetPlayFabIDsFromKongregateIDsRequestEvent(PlayFabRequestEvent<GetPlayFabIDsFromKongregateIDsRequest> value) { }

	public void remove_OnGetPlayFabIDsFromKongregateIDsResultEvent(PlayFabResultEvent<GetPlayFabIDsFromKongregateIDsResult> value) { }

	public void remove_OnGetPlayFabIDsFromNintendoServiceAccountIdsRequestEvent(PlayFabRequestEvent<GetPlayFabIDsFromNintendoServiceAccountIdsRequest> value) { }

	public void remove_OnGetPlayFabIDsFromNintendoServiceAccountIdsResultEvent(PlayFabResultEvent<GetPlayFabIDsFromNintendoServiceAccountIdsResult> value) { }

	public void remove_OnGetPlayFabIDsFromNintendoSwitchDeviceIdsRequestEvent(PlayFabRequestEvent<GetPlayFabIDsFromNintendoSwitchDeviceIdsRequest> value) { }

	public void remove_OnGetPlayFabIDsFromNintendoSwitchDeviceIdsResultEvent(PlayFabResultEvent<GetPlayFabIDsFromNintendoSwitchDeviceIdsResult> value) { }

	public void remove_OnGetPlayFabIDsFromOpenIdSubjectIdentifiersRequestEvent(PlayFabRequestEvent<GetPlayFabIDsFromOpenIdsRequest> value) { }

	public void remove_OnGetPlayFabIDsFromOpenIdSubjectIdentifiersResultEvent(PlayFabResultEvent<GetPlayFabIDsFromOpenIdsResult> value) { }

	public void remove_OnGetPlayFabIDsFromPSNAccountIDsRequestEvent(PlayFabRequestEvent<GetPlayFabIDsFromPSNAccountIDsRequest> value) { }

	public void remove_OnGetPlayFabIDsFromPSNAccountIDsResultEvent(PlayFabResultEvent<GetPlayFabIDsFromPSNAccountIDsResult> value) { }

	public void remove_OnGetPlayFabIDsFromPSNOnlineIDsRequestEvent(PlayFabRequestEvent<GetPlayFabIDsFromPSNOnlineIDsRequest> value) { }

	public void remove_OnGetPlayFabIDsFromPSNOnlineIDsResultEvent(PlayFabResultEvent<GetPlayFabIDsFromPSNOnlineIDsResult> value) { }

	public void remove_OnGetPlayFabIDsFromSteamIDsRequestEvent(PlayFabRequestEvent<GetPlayFabIDsFromSteamIDsRequest> value) { }

	public void remove_OnGetPlayFabIDsFromSteamIDsResultEvent(PlayFabResultEvent<GetPlayFabIDsFromSteamIDsResult> value) { }

	public void remove_OnGetPlayFabIDsFromSteamNamesRequestEvent(PlayFabRequestEvent<GetPlayFabIDsFromSteamNamesRequest> value) { }

	public void remove_OnGetPlayFabIDsFromSteamNamesResultEvent(PlayFabResultEvent<GetPlayFabIDsFromSteamNamesResult> value) { }

	public void remove_OnGetPlayFabIDsFromTwitchIDsRequestEvent(PlayFabRequestEvent<GetPlayFabIDsFromTwitchIDsRequest> value) { }

	public void remove_OnGetPlayFabIDsFromTwitchIDsResultEvent(PlayFabResultEvent<GetPlayFabIDsFromTwitchIDsResult> value) { }

	public void remove_OnGetPlayFabIDsFromXboxLiveIDsRequestEvent(PlayFabRequestEvent<GetPlayFabIDsFromXboxLiveIDsRequest> value) { }

	public void remove_OnGetPlayFabIDsFromXboxLiveIDsResultEvent(PlayFabResultEvent<GetPlayFabIDsFromXboxLiveIDsResult> value) { }

	public void remove_OnGetPublisherDataRequestEvent(PlayFabRequestEvent<GetPublisherDataRequest> value) { }

	public void remove_OnGetPublisherDataResultEvent(PlayFabResultEvent<GetPublisherDataResult> value) { }

	public void remove_OnGetPurchaseRequestEvent(PlayFabRequestEvent<GetPurchaseRequest> value) { }

	public void remove_OnGetPurchaseResultEvent(PlayFabResultEvent<GetPurchaseResult> value) { }

	public void remove_OnGetSharedGroupDataRequestEvent(PlayFabRequestEvent<GetSharedGroupDataRequest> value) { }

	public void remove_OnGetSharedGroupDataResultEvent(PlayFabResultEvent<GetSharedGroupDataResult> value) { }

	public void remove_OnGetStoreItemsRequestEvent(PlayFabRequestEvent<GetStoreItemsRequest> value) { }

	public void remove_OnGetStoreItemsResultEvent(PlayFabResultEvent<GetStoreItemsResult> value) { }

	public void remove_OnGetTimeRequestEvent(PlayFabRequestEvent<GetTimeRequest> value) { }

	public void remove_OnGetTimeResultEvent(PlayFabResultEvent<GetTimeResult> value) { }

	public void remove_OnGetTitleDataRequestEvent(PlayFabRequestEvent<GetTitleDataRequest> value) { }

	public void remove_OnGetTitleDataResultEvent(PlayFabResultEvent<GetTitleDataResult> value) { }

	public void remove_OnGetTitleNewsRequestEvent(PlayFabRequestEvent<GetTitleNewsRequest> value) { }

	public void remove_OnGetTitleNewsResultEvent(PlayFabResultEvent<GetTitleNewsResult> value) { }

	public void remove_OnGetTitlePublicKeyRequestEvent(PlayFabRequestEvent<GetTitlePublicKeyRequest> value) { }

	public void remove_OnGetTitlePublicKeyResultEvent(PlayFabResultEvent<GetTitlePublicKeyResult> value) { }

	public void remove_OnGetTradeStatusRequestEvent(PlayFabRequestEvent<GetTradeStatusRequest> value) { }

	public void remove_OnGetTradeStatusResultEvent(PlayFabResultEvent<GetTradeStatusResponse> value) { }

	public void remove_OnGetUserDataRequestEvent(PlayFabRequestEvent<GetUserDataRequest> value) { }

	public void remove_OnGetUserDataResultEvent(PlayFabResultEvent<GetUserDataResult> value) { }

	public void remove_OnGetUserInventoryRequestEvent(PlayFabRequestEvent<GetUserInventoryRequest> value) { }

	public void remove_OnGetUserInventoryResultEvent(PlayFabResultEvent<GetUserInventoryResult> value) { }

	public void remove_OnGetUserPublisherDataRequestEvent(PlayFabRequestEvent<GetUserDataRequest> value) { }

	public void remove_OnGetUserPublisherDataResultEvent(PlayFabResultEvent<GetUserDataResult> value) { }

	public void remove_OnGetUserPublisherReadOnlyDataRequestEvent(PlayFabRequestEvent<GetUserDataRequest> value) { }

	public void remove_OnGetUserPublisherReadOnlyDataResultEvent(PlayFabResultEvent<GetUserDataResult> value) { }

	public void remove_OnGetUserReadOnlyDataRequestEvent(PlayFabRequestEvent<GetUserDataRequest> value) { }

	public void remove_OnGetUserReadOnlyDataResultEvent(PlayFabResultEvent<GetUserDataResult> value) { }

	public void remove_OnGlobalErrorEvent(PlayFabErrorEvent value) { }

	public void remove_OnGrantCharacterToUserRequestEvent(PlayFabRequestEvent<GrantCharacterToUserRequest> value) { }

	public void remove_OnGrantCharacterToUserResultEvent(PlayFabResultEvent<GrantCharacterToUserResult> value) { }

	public void remove_OnGroupsAcceptGroupApplicationRequestEvent(PlayFabRequestEvent<AcceptGroupApplicationRequest> value) { }

	public void remove_OnGroupsAcceptGroupApplicationResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void remove_OnGroupsAcceptGroupInvitationRequestEvent(PlayFabRequestEvent<AcceptGroupInvitationRequest> value) { }

	public void remove_OnGroupsAcceptGroupInvitationResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void remove_OnGroupsAddMembersRequestEvent(PlayFabRequestEvent<AddMembersRequest> value) { }

	public void remove_OnGroupsAddMembersResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void remove_OnGroupsApplyToGroupRequestEvent(PlayFabRequestEvent<ApplyToGroupRequest> value) { }

	public void remove_OnGroupsApplyToGroupResultEvent(PlayFabResultEvent<ApplyToGroupResponse> value) { }

	public void remove_OnGroupsBlockEntityRequestEvent(PlayFabRequestEvent<BlockEntityRequest> value) { }

	public void remove_OnGroupsBlockEntityResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void remove_OnGroupsChangeMemberRoleRequestEvent(PlayFabRequestEvent<ChangeMemberRoleRequest> value) { }

	public void remove_OnGroupsChangeMemberRoleResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void remove_OnGroupsCreateGroupRequestEvent(PlayFabRequestEvent<CreateGroupRequest> value) { }

	public void remove_OnGroupsCreateGroupResultEvent(PlayFabResultEvent<CreateGroupResponse> value) { }

	public void remove_OnGroupsCreateRoleRequestEvent(PlayFabRequestEvent<CreateGroupRoleRequest> value) { }

	public void remove_OnGroupsCreateRoleResultEvent(PlayFabResultEvent<CreateGroupRoleResponse> value) { }

	public void remove_OnGroupsDeleteGroupRequestEvent(PlayFabRequestEvent<DeleteGroupRequest> value) { }

	public void remove_OnGroupsDeleteGroupResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void remove_OnGroupsDeleteRoleRequestEvent(PlayFabRequestEvent<DeleteRoleRequest> value) { }

	public void remove_OnGroupsDeleteRoleResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void remove_OnGroupsGetGroupRequestEvent(PlayFabRequestEvent<GetGroupRequest> value) { }

	public void remove_OnGroupsGetGroupResultEvent(PlayFabResultEvent<GetGroupResponse> value) { }

	public void remove_OnGroupsInviteToGroupRequestEvent(PlayFabRequestEvent<InviteToGroupRequest> value) { }

	public void remove_OnGroupsInviteToGroupResultEvent(PlayFabResultEvent<InviteToGroupResponse> value) { }

	public void remove_OnGroupsIsMemberRequestEvent(PlayFabRequestEvent<IsMemberRequest> value) { }

	public void remove_OnGroupsIsMemberResultEvent(PlayFabResultEvent<IsMemberResponse> value) { }

	public void remove_OnGroupsListGroupApplicationsRequestEvent(PlayFabRequestEvent<ListGroupApplicationsRequest> value) { }

	public void remove_OnGroupsListGroupApplicationsResultEvent(PlayFabResultEvent<ListGroupApplicationsResponse> value) { }

	public void remove_OnGroupsListGroupBlocksRequestEvent(PlayFabRequestEvent<ListGroupBlocksRequest> value) { }

	public void remove_OnGroupsListGroupBlocksResultEvent(PlayFabResultEvent<ListGroupBlocksResponse> value) { }

	public void remove_OnGroupsListGroupInvitationsRequestEvent(PlayFabRequestEvent<ListGroupInvitationsRequest> value) { }

	public void remove_OnGroupsListGroupInvitationsResultEvent(PlayFabResultEvent<ListGroupInvitationsResponse> value) { }

	public void remove_OnGroupsListGroupMembersRequestEvent(PlayFabRequestEvent<ListGroupMembersRequest> value) { }

	public void remove_OnGroupsListGroupMembersResultEvent(PlayFabResultEvent<ListGroupMembersResponse> value) { }

	public void remove_OnGroupsListMembershipOpportunitiesRequestEvent(PlayFabRequestEvent<ListMembershipOpportunitiesRequest> value) { }

	public void remove_OnGroupsListMembershipOpportunitiesResultEvent(PlayFabResultEvent<ListMembershipOpportunitiesResponse> value) { }

	public void remove_OnGroupsListMembershipRequestEvent(PlayFabRequestEvent<ListMembershipRequest> value) { }

	public void remove_OnGroupsListMembershipResultEvent(PlayFabResultEvent<ListMembershipResponse> value) { }

	public void remove_OnGroupsRemoveGroupApplicationRequestEvent(PlayFabRequestEvent<RemoveGroupApplicationRequest> value) { }

	public void remove_OnGroupsRemoveGroupApplicationResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void remove_OnGroupsRemoveGroupInvitationRequestEvent(PlayFabRequestEvent<RemoveGroupInvitationRequest> value) { }

	public void remove_OnGroupsRemoveGroupInvitationResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void remove_OnGroupsRemoveMembersRequestEvent(PlayFabRequestEvent<RemoveMembersRequest> value) { }

	public void remove_OnGroupsRemoveMembersResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void remove_OnGroupsUnblockEntityRequestEvent(PlayFabRequestEvent<UnblockEntityRequest> value) { }

	public void remove_OnGroupsUnblockEntityResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void remove_OnGroupsUpdateGroupRequestEvent(PlayFabRequestEvent<UpdateGroupRequest> value) { }

	public void remove_OnGroupsUpdateGroupResultEvent(PlayFabResultEvent<UpdateGroupResponse> value) { }

	public void remove_OnGroupsUpdateRoleRequestEvent(PlayFabRequestEvent<UpdateGroupRoleRequest> value) { }

	public void remove_OnGroupsUpdateRoleResultEvent(PlayFabResultEvent<UpdateGroupRoleResponse> value) { }

	public void remove_OnInsightsGetDetailsRequestEvent(PlayFabRequestEvent<InsightsEmptyRequest> value) { }

	public void remove_OnInsightsGetDetailsResultEvent(PlayFabResultEvent<InsightsGetDetailsResponse> value) { }

	public void remove_OnInsightsGetLimitsRequestEvent(PlayFabRequestEvent<InsightsEmptyRequest> value) { }

	public void remove_OnInsightsGetLimitsResultEvent(PlayFabResultEvent<InsightsGetLimitsResponse> value) { }

	public void remove_OnInsightsGetOperationStatusRequestEvent(PlayFabRequestEvent<InsightsGetOperationStatusRequest> value) { }

	public void remove_OnInsightsGetOperationStatusResultEvent(PlayFabResultEvent<InsightsGetOperationStatusResponse> value) { }

	public void remove_OnInsightsGetPendingOperationsRequestEvent(PlayFabRequestEvent<InsightsGetPendingOperationsRequest> value) { }

	public void remove_OnInsightsGetPendingOperationsResultEvent(PlayFabResultEvent<InsightsGetPendingOperationsResponse> value) { }

	public void remove_OnInsightsSetPerformanceRequestEvent(PlayFabRequestEvent<InsightsSetPerformanceRequest> value) { }

	public void remove_OnInsightsSetPerformanceResultEvent(PlayFabResultEvent<InsightsOperationResponse> value) { }

	public void remove_OnInsightsSetStorageRetentionRequestEvent(PlayFabRequestEvent<InsightsSetStorageRetentionRequest> value) { }

	public void remove_OnInsightsSetStorageRetentionResultEvent(PlayFabResultEvent<InsightsOperationResponse> value) { }

	public void remove_OnLinkAndroidDeviceIDRequestEvent(PlayFabRequestEvent<LinkAndroidDeviceIDRequest> value) { }

	public void remove_OnLinkAndroidDeviceIDResultEvent(PlayFabResultEvent<LinkAndroidDeviceIDResult> value) { }

	public void remove_OnLinkAppleRequestEvent(PlayFabRequestEvent<LinkAppleRequest> value) { }

	public void remove_OnLinkAppleResultEvent(PlayFabResultEvent<EmptyResult> value) { }

	public void remove_OnLinkBattleNetAccountRequestEvent(PlayFabRequestEvent<LinkBattleNetAccountRequest> value) { }

	public void remove_OnLinkBattleNetAccountResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void remove_OnLinkCustomIDRequestEvent(PlayFabRequestEvent<LinkCustomIDRequest> value) { }

	public void remove_OnLinkCustomIDResultEvent(PlayFabResultEvent<LinkCustomIDResult> value) { }

	public void remove_OnLinkFacebookAccountRequestEvent(PlayFabRequestEvent<LinkFacebookAccountRequest> value) { }

	public void remove_OnLinkFacebookAccountResultEvent(PlayFabResultEvent<LinkFacebookAccountResult> value) { }

	public void remove_OnLinkFacebookInstantGamesIdRequestEvent(PlayFabRequestEvent<LinkFacebookInstantGamesIdRequest> value) { }

	public void remove_OnLinkFacebookInstantGamesIdResultEvent(PlayFabResultEvent<LinkFacebookInstantGamesIdResult> value) { }

	public void remove_OnLinkGameCenterAccountRequestEvent(PlayFabRequestEvent<LinkGameCenterAccountRequest> value) { }

	public void remove_OnLinkGameCenterAccountResultEvent(PlayFabResultEvent<LinkGameCenterAccountResult> value) { }

	public void remove_OnLinkGoogleAccountRequestEvent(PlayFabRequestEvent<LinkGoogleAccountRequest> value) { }

	public void remove_OnLinkGoogleAccountResultEvent(PlayFabResultEvent<LinkGoogleAccountResult> value) { }

	public void remove_OnLinkGooglePlayGamesServicesAccountRequestEvent(PlayFabRequestEvent<LinkGooglePlayGamesServicesAccountRequest> value) { }

	public void remove_OnLinkGooglePlayGamesServicesAccountResultEvent(PlayFabResultEvent<LinkGooglePlayGamesServicesAccountResult> value) { }

	public void remove_OnLinkIOSDeviceIDRequestEvent(PlayFabRequestEvent<LinkIOSDeviceIDRequest> value) { }

	public void remove_OnLinkIOSDeviceIDResultEvent(PlayFabResultEvent<LinkIOSDeviceIDResult> value) { }

	public void remove_OnLinkKongregateRequestEvent(PlayFabRequestEvent<LinkKongregateAccountRequest> value) { }

	public void remove_OnLinkKongregateResultEvent(PlayFabResultEvent<LinkKongregateAccountResult> value) { }

	public void remove_OnLinkNintendoServiceAccountRequestEvent(PlayFabRequestEvent<LinkNintendoServiceAccountRequest> value) { }

	public void remove_OnLinkNintendoServiceAccountResultEvent(PlayFabResultEvent<EmptyResult> value) { }

	public void remove_OnLinkNintendoSwitchDeviceIdRequestEvent(PlayFabRequestEvent<LinkNintendoSwitchDeviceIdRequest> value) { }

	public void remove_OnLinkNintendoSwitchDeviceIdResultEvent(PlayFabResultEvent<LinkNintendoSwitchDeviceIdResult> value) { }

	public void remove_OnLinkOpenIdConnectRequestEvent(PlayFabRequestEvent<LinkOpenIdConnectRequest> value) { }

	public void remove_OnLinkOpenIdConnectResultEvent(PlayFabResultEvent<EmptyResult> value) { }

	public void remove_OnLinkPSNAccountRequestEvent(PlayFabRequestEvent<LinkPSNAccountRequest> value) { }

	public void remove_OnLinkPSNAccountResultEvent(PlayFabResultEvent<LinkPSNAccountResult> value) { }

	public void remove_OnLinkSteamAccountRequestEvent(PlayFabRequestEvent<LinkSteamAccountRequest> value) { }

	public void remove_OnLinkSteamAccountResultEvent(PlayFabResultEvent<LinkSteamAccountResult> value) { }

	public void remove_OnLinkTwitchRequestEvent(PlayFabRequestEvent<LinkTwitchAccountRequest> value) { }

	public void remove_OnLinkTwitchResultEvent(PlayFabResultEvent<LinkTwitchAccountResult> value) { }

	public void remove_OnLinkXboxAccountRequestEvent(PlayFabRequestEvent<LinkXboxAccountRequest> value) { }

	public void remove_OnLinkXboxAccountResultEvent(PlayFabResultEvent<LinkXboxAccountResult> value) { }

	public void remove_OnListPlayerCustomPropertiesRequestEvent(PlayFabRequestEvent<ListPlayerCustomPropertiesRequest> value) { }

	public void remove_OnListPlayerCustomPropertiesResultEvent(PlayFabResultEvent<ListPlayerCustomPropertiesResult> value) { }

	public void remove_OnLocalizationGetLanguageListRequestEvent(PlayFabRequestEvent<GetLanguageListRequest> value) { }

	public void remove_OnLocalizationGetLanguageListResultEvent(PlayFabResultEvent<GetLanguageListResponse> value) { }

	public void remove_OnLoginResultEvent(PlayFabResultEvent<LoginResult> value) { }

	public void remove_OnLoginWithAndroidDeviceIDRequestEvent(PlayFabRequestEvent<LoginWithAndroidDeviceIDRequest> value) { }

	public void remove_OnLoginWithAppleRequestEvent(PlayFabRequestEvent<LoginWithAppleRequest> value) { }

	public void remove_OnLoginWithBattleNetRequestEvent(PlayFabRequestEvent<LoginWithBattleNetRequest> value) { }

	public void remove_OnLoginWithCustomIDRequestEvent(PlayFabRequestEvent<LoginWithCustomIDRequest> value) { }

	public void remove_OnLoginWithEmailAddressRequestEvent(PlayFabRequestEvent<LoginWithEmailAddressRequest> value) { }

	public void remove_OnLoginWithFacebookInstantGamesIdRequestEvent(PlayFabRequestEvent<LoginWithFacebookInstantGamesIdRequest> value) { }

	public void remove_OnLoginWithFacebookRequestEvent(PlayFabRequestEvent<LoginWithFacebookRequest> value) { }

	public void remove_OnLoginWithGameCenterRequestEvent(PlayFabRequestEvent<LoginWithGameCenterRequest> value) { }

	public void remove_OnLoginWithGoogleAccountRequestEvent(PlayFabRequestEvent<LoginWithGoogleAccountRequest> value) { }

	public void remove_OnLoginWithGooglePlayGamesServicesRequestEvent(PlayFabRequestEvent<LoginWithGooglePlayGamesServicesRequest> value) { }

	public void remove_OnLoginWithIOSDeviceIDRequestEvent(PlayFabRequestEvent<LoginWithIOSDeviceIDRequest> value) { }

	public void remove_OnLoginWithKongregateRequestEvent(PlayFabRequestEvent<LoginWithKongregateRequest> value) { }

	public void remove_OnLoginWithNintendoServiceAccountRequestEvent(PlayFabRequestEvent<LoginWithNintendoServiceAccountRequest> value) { }

	public void remove_OnLoginWithNintendoSwitchDeviceIdRequestEvent(PlayFabRequestEvent<LoginWithNintendoSwitchDeviceIdRequest> value) { }

	public void remove_OnLoginWithOpenIdConnectRequestEvent(PlayFabRequestEvent<LoginWithOpenIdConnectRequest> value) { }

	public void remove_OnLoginWithPlayFabRequestEvent(PlayFabRequestEvent<LoginWithPlayFabRequest> value) { }

	public void remove_OnLoginWithPSNRequestEvent(PlayFabRequestEvent<LoginWithPSNRequest> value) { }

	public void remove_OnLoginWithSteamRequestEvent(PlayFabRequestEvent<LoginWithSteamRequest> value) { }

	public void remove_OnLoginWithTwitchRequestEvent(PlayFabRequestEvent<LoginWithTwitchRequest> value) { }

	public void remove_OnLoginWithXboxRequestEvent(PlayFabRequestEvent<LoginWithXboxRequest> value) { }

	public void remove_OnMultiplayerCancelAllMatchmakingTicketsForPlayerRequestEvent(PlayFabRequestEvent<CancelAllMatchmakingTicketsForPlayerRequest> value) { }

	public void remove_OnMultiplayerCancelAllMatchmakingTicketsForPlayerResultEvent(PlayFabResultEvent<CancelAllMatchmakingTicketsForPlayerResult> value) { }

	public void remove_OnMultiplayerCancelAllServerBackfillTicketsForPlayerRequestEvent(PlayFabRequestEvent<CancelAllServerBackfillTicketsForPlayerRequest> value) { }

	public void remove_OnMultiplayerCancelAllServerBackfillTicketsForPlayerResultEvent(PlayFabResultEvent<CancelAllServerBackfillTicketsForPlayerResult> value) { }

	public void remove_OnMultiplayerCancelMatchmakingTicketRequestEvent(PlayFabRequestEvent<CancelMatchmakingTicketRequest> value) { }

	public void remove_OnMultiplayerCancelMatchmakingTicketResultEvent(PlayFabResultEvent<CancelMatchmakingTicketResult> value) { }

	public void remove_OnMultiplayerCancelServerBackfillTicketRequestEvent(PlayFabRequestEvent<CancelServerBackfillTicketRequest> value) { }

	public void remove_OnMultiplayerCancelServerBackfillTicketResultEvent(PlayFabResultEvent<CancelServerBackfillTicketResult> value) { }

	public void remove_OnMultiplayerCreateBuildAliasRequestEvent(PlayFabRequestEvent<CreateBuildAliasRequest> value) { }

	public void remove_OnMultiplayerCreateBuildAliasResultEvent(PlayFabResultEvent<BuildAliasDetailsResponse> value) { }

	public void remove_OnMultiplayerCreateBuildWithCustomContainerRequestEvent(PlayFabRequestEvent<CreateBuildWithCustomContainerRequest> value) { }

	public void remove_OnMultiplayerCreateBuildWithCustomContainerResultEvent(PlayFabResultEvent<CreateBuildWithCustomContainerResponse> value) { }

	public void remove_OnMultiplayerCreateBuildWithManagedContainerRequestEvent(PlayFabRequestEvent<CreateBuildWithManagedContainerRequest> value) { }

	public void remove_OnMultiplayerCreateBuildWithManagedContainerResultEvent(PlayFabResultEvent<CreateBuildWithManagedContainerResponse> value) { }

	public void remove_OnMultiplayerCreateBuildWithProcessBasedServerRequestEvent(PlayFabRequestEvent<CreateBuildWithProcessBasedServerRequest> value) { }

	public void remove_OnMultiplayerCreateBuildWithProcessBasedServerResultEvent(PlayFabResultEvent<CreateBuildWithProcessBasedServerResponse> value) { }

	public void remove_OnMultiplayerCreateLobbyRequestEvent(PlayFabRequestEvent<CreateLobbyRequest> value) { }

	public void remove_OnMultiplayerCreateLobbyResultEvent(PlayFabResultEvent<CreateLobbyResult> value) { }

	public void remove_OnMultiplayerCreateMatchmakingTicketRequestEvent(PlayFabRequestEvent<CreateMatchmakingTicketRequest> value) { }

	public void remove_OnMultiplayerCreateMatchmakingTicketResultEvent(PlayFabResultEvent<CreateMatchmakingTicketResult> value) { }

	public void remove_OnMultiplayerCreateRemoteUserRequestEvent(PlayFabRequestEvent<CreateRemoteUserRequest> value) { }

	public void remove_OnMultiplayerCreateRemoteUserResultEvent(PlayFabResultEvent<CreateRemoteUserResponse> value) { }

	public void remove_OnMultiplayerCreateServerBackfillTicketRequestEvent(PlayFabRequestEvent<CreateServerBackfillTicketRequest> value) { }

	public void remove_OnMultiplayerCreateServerBackfillTicketResultEvent(PlayFabResultEvent<CreateServerBackfillTicketResult> value) { }

	public void remove_OnMultiplayerCreateServerMatchmakingTicketRequestEvent(PlayFabRequestEvent<CreateServerMatchmakingTicketRequest> value) { }

	public void remove_OnMultiplayerCreateServerMatchmakingTicketResultEvent(PlayFabResultEvent<CreateMatchmakingTicketResult> value) { }

	public void remove_OnMultiplayerCreateTitleMultiplayerServersQuotaChangeRequestEvent(PlayFabRequestEvent<CreateTitleMultiplayerServersQuotaChangeRequest> value) { }

	public void remove_OnMultiplayerCreateTitleMultiplayerServersQuotaChangeResultEvent(PlayFabResultEvent<CreateTitleMultiplayerServersQuotaChangeResponse> value) { }

	public void remove_OnMultiplayerDeleteAssetRequestEvent(PlayFabRequestEvent<DeleteAssetRequest> value) { }

	public void remove_OnMultiplayerDeleteAssetResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void remove_OnMultiplayerDeleteBuildAliasRequestEvent(PlayFabRequestEvent<DeleteBuildAliasRequest> value) { }

	public void remove_OnMultiplayerDeleteBuildAliasResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void remove_OnMultiplayerDeleteBuildRegionRequestEvent(PlayFabRequestEvent<DeleteBuildRegionRequest> value) { }

	public void remove_OnMultiplayerDeleteBuildRegionResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void remove_OnMultiplayerDeleteBuildRequestEvent(PlayFabRequestEvent<DeleteBuildRequest> value) { }

	public void remove_OnMultiplayerDeleteBuildResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void remove_OnMultiplayerDeleteCertificateRequestEvent(PlayFabRequestEvent<DeleteCertificateRequest> value) { }

	public void remove_OnMultiplayerDeleteCertificateResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void remove_OnMultiplayerDeleteContainerImageRepositoryRequestEvent(PlayFabRequestEvent<DeleteContainerImageRequest> value) { }

	public void remove_OnMultiplayerDeleteContainerImageRepositoryResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void remove_OnMultiplayerDeleteLobbyRequestEvent(PlayFabRequestEvent<DeleteLobbyRequest> value) { }

	public void remove_OnMultiplayerDeleteLobbyResultEvent(PlayFabResultEvent<LobbyEmptyResult> value) { }

	public void remove_OnMultiplayerDeleteRemoteUserRequestEvent(PlayFabRequestEvent<DeleteRemoteUserRequest> value) { }

	public void remove_OnMultiplayerDeleteRemoteUserResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void remove_OnMultiplayerDeleteSecretRequestEvent(PlayFabRequestEvent<DeleteSecretRequest> value) { }

	public void remove_OnMultiplayerDeleteSecretResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void remove_OnMultiplayerEnableMultiplayerServersForTitleRequestEvent(PlayFabRequestEvent<EnableMultiplayerServersForTitleRequest> value) { }

	public void remove_OnMultiplayerEnableMultiplayerServersForTitleResultEvent(PlayFabResultEvent<EnableMultiplayerServersForTitleResponse> value) { }

	public void remove_OnMultiplayerFindFriendLobbiesRequestEvent(PlayFabRequestEvent<FindFriendLobbiesRequest> value) { }

	public void remove_OnMultiplayerFindFriendLobbiesResultEvent(PlayFabResultEvent<FindFriendLobbiesResult> value) { }

	public void remove_OnMultiplayerFindLobbiesRequestEvent(PlayFabRequestEvent<FindLobbiesRequest> value) { }

	public void remove_OnMultiplayerFindLobbiesResultEvent(PlayFabResultEvent<FindLobbiesResult> value) { }

	public void remove_OnMultiplayerGetAssetDownloadUrlRequestEvent(PlayFabRequestEvent<GetAssetDownloadUrlRequest> value) { }

	public void remove_OnMultiplayerGetAssetDownloadUrlResultEvent(PlayFabResultEvent<GetAssetDownloadUrlResponse> value) { }

	public void remove_OnMultiplayerGetAssetUploadUrlRequestEvent(PlayFabRequestEvent<GetAssetUploadUrlRequest> value) { }

	public void remove_OnMultiplayerGetAssetUploadUrlResultEvent(PlayFabResultEvent<GetAssetUploadUrlResponse> value) { }

	public void remove_OnMultiplayerGetBuildAliasRequestEvent(PlayFabRequestEvent<GetBuildAliasRequest> value) { }

	public void remove_OnMultiplayerGetBuildAliasResultEvent(PlayFabResultEvent<BuildAliasDetailsResponse> value) { }

	public void remove_OnMultiplayerGetBuildRequestEvent(PlayFabRequestEvent<GetBuildRequest> value) { }

	public void remove_OnMultiplayerGetBuildResultEvent(PlayFabResultEvent<GetBuildResponse> value) { }

	public void remove_OnMultiplayerGetContainerRegistryCredentialsRequestEvent(PlayFabRequestEvent<GetContainerRegistryCredentialsRequest> value) { }

	public void remove_OnMultiplayerGetContainerRegistryCredentialsResultEvent(PlayFabResultEvent<GetContainerRegistryCredentialsResponse> value) { }

	public void remove_OnMultiplayerGetLobbyRequestEvent(PlayFabRequestEvent<GetLobbyRequest> value) { }

	public void remove_OnMultiplayerGetLobbyResultEvent(PlayFabResultEvent<GetLobbyResult> value) { }

	public void remove_OnMultiplayerGetMatchmakingQueueRequestEvent(PlayFabRequestEvent<GetMatchmakingQueueRequest> value) { }

	public void remove_OnMultiplayerGetMatchmakingQueueResultEvent(PlayFabResultEvent<GetMatchmakingQueueResult> value) { }

	public void remove_OnMultiplayerGetMatchmakingTicketRequestEvent(PlayFabRequestEvent<GetMatchmakingTicketRequest> value) { }

	public void remove_OnMultiplayerGetMatchmakingTicketResultEvent(PlayFabResultEvent<GetMatchmakingTicketResult> value) { }

	public void remove_OnMultiplayerGetMatchRequestEvent(PlayFabRequestEvent<GetMatchRequest> value) { }

	public void remove_OnMultiplayerGetMatchResultEvent(PlayFabResultEvent<GetMatchResult> value) { }

	public void remove_OnMultiplayerGetMultiplayerServerDetailsRequestEvent(PlayFabRequestEvent<GetMultiplayerServerDetailsRequest> value) { }

	public void remove_OnMultiplayerGetMultiplayerServerDetailsResultEvent(PlayFabResultEvent<GetMultiplayerServerDetailsResponse> value) { }

	public void remove_OnMultiplayerGetMultiplayerServerLogsRequestEvent(PlayFabRequestEvent<GetMultiplayerServerLogsRequest> value) { }

	public void remove_OnMultiplayerGetMultiplayerServerLogsResultEvent(PlayFabResultEvent<GetMultiplayerServerLogsResponse> value) { }

	public void remove_OnMultiplayerGetMultiplayerSessionLogsBySessionIdRequestEvent(PlayFabRequestEvent<GetMultiplayerSessionLogsBySessionIdRequest> value) { }

	public void remove_OnMultiplayerGetMultiplayerSessionLogsBySessionIdResultEvent(PlayFabResultEvent<GetMultiplayerServerLogsResponse> value) { }

	public void remove_OnMultiplayerGetQueueStatisticsRequestEvent(PlayFabRequestEvent<GetQueueStatisticsRequest> value) { }

	public void remove_OnMultiplayerGetQueueStatisticsResultEvent(PlayFabResultEvent<GetQueueStatisticsResult> value) { }

	public void remove_OnMultiplayerGetRemoteLoginEndpointRequestEvent(PlayFabRequestEvent<GetRemoteLoginEndpointRequest> value) { }

	public void remove_OnMultiplayerGetRemoteLoginEndpointResultEvent(PlayFabResultEvent<GetRemoteLoginEndpointResponse> value) { }

	public void remove_OnMultiplayerGetServerBackfillTicketRequestEvent(PlayFabRequestEvent<GetServerBackfillTicketRequest> value) { }

	public void remove_OnMultiplayerGetServerBackfillTicketResultEvent(PlayFabResultEvent<GetServerBackfillTicketResult> value) { }

	public void remove_OnMultiplayerGetTitleEnabledForMultiplayerServersStatusRequestEvent(PlayFabRequestEvent<GetTitleEnabledForMultiplayerServersStatusRequest> value) { }

	public void remove_OnMultiplayerGetTitleEnabledForMultiplayerServersStatusResultEvent(PlayFabResultEvent<GetTitleEnabledForMultiplayerServersStatusResponse> value) { }

	public void remove_OnMultiplayerGetTitleMultiplayerServersQuotaChangeRequestEvent(PlayFabRequestEvent<GetTitleMultiplayerServersQuotaChangeRequest> value) { }

	public void remove_OnMultiplayerGetTitleMultiplayerServersQuotaChangeResultEvent(PlayFabResultEvent<GetTitleMultiplayerServersQuotaChangeResponse> value) { }

	public void remove_OnMultiplayerGetTitleMultiplayerServersQuotasRequestEvent(PlayFabRequestEvent<GetTitleMultiplayerServersQuotasRequest> value) { }

	public void remove_OnMultiplayerGetTitleMultiplayerServersQuotasResultEvent(PlayFabResultEvent<GetTitleMultiplayerServersQuotasResponse> value) { }

	public void remove_OnMultiplayerInviteToLobbyRequestEvent(PlayFabRequestEvent<InviteToLobbyRequest> value) { }

	public void remove_OnMultiplayerInviteToLobbyResultEvent(PlayFabResultEvent<LobbyEmptyResult> value) { }

	public void remove_OnMultiplayerJoinArrangedLobbyRequestEvent(PlayFabRequestEvent<JoinArrangedLobbyRequest> value) { }

	public void remove_OnMultiplayerJoinArrangedLobbyResultEvent(PlayFabResultEvent<JoinLobbyResult> value) { }

	public void remove_OnMultiplayerJoinLobbyAsServerRequestEvent(PlayFabRequestEvent<JoinLobbyAsServerRequest> value) { }

	public void remove_OnMultiplayerJoinLobbyAsServerResultEvent(PlayFabResultEvent<JoinLobbyAsServerResult> value) { }

	public void remove_OnMultiplayerJoinLobbyRequestEvent(PlayFabRequestEvent<JoinLobbyRequest> value) { }

	public void remove_OnMultiplayerJoinLobbyResultEvent(PlayFabResultEvent<JoinLobbyResult> value) { }

	public void remove_OnMultiplayerJoinMatchmakingTicketRequestEvent(PlayFabRequestEvent<JoinMatchmakingTicketRequest> value) { }

	public void remove_OnMultiplayerJoinMatchmakingTicketResultEvent(PlayFabResultEvent<JoinMatchmakingTicketResult> value) { }

	public void remove_OnMultiplayerLeaveLobbyAsServerRequestEvent(PlayFabRequestEvent<LeaveLobbyAsServerRequest> value) { }

	public void remove_OnMultiplayerLeaveLobbyAsServerResultEvent(PlayFabResultEvent<LobbyEmptyResult> value) { }

	public void remove_OnMultiplayerLeaveLobbyRequestEvent(PlayFabRequestEvent<LeaveLobbyRequest> value) { }

	public void remove_OnMultiplayerLeaveLobbyResultEvent(PlayFabResultEvent<LobbyEmptyResult> value) { }

	public void remove_OnMultiplayerListArchivedMultiplayerServersRequestEvent(PlayFabRequestEvent<ListMultiplayerServersRequest> value) { }

	public void remove_OnMultiplayerListArchivedMultiplayerServersResultEvent(PlayFabResultEvent<ListMultiplayerServersResponse> value) { }

	public void remove_OnMultiplayerListAssetSummariesRequestEvent(PlayFabRequestEvent<ListAssetSummariesRequest> value) { }

	public void remove_OnMultiplayerListAssetSummariesResultEvent(PlayFabResultEvent<ListAssetSummariesResponse> value) { }

	public void remove_OnMultiplayerListBuildAliasesRequestEvent(PlayFabRequestEvent<ListBuildAliasesRequest> value) { }

	public void remove_OnMultiplayerListBuildAliasesResultEvent(PlayFabResultEvent<ListBuildAliasesResponse> value) { }

	public void remove_OnMultiplayerListBuildSummariesV2RequestEvent(PlayFabRequestEvent<ListBuildSummariesRequest> value) { }

	public void remove_OnMultiplayerListBuildSummariesV2ResultEvent(PlayFabResultEvent<ListBuildSummariesResponse> value) { }

	public void remove_OnMultiplayerListCertificateSummariesRequestEvent(PlayFabRequestEvent<ListCertificateSummariesRequest> value) { }

	public void remove_OnMultiplayerListCertificateSummariesResultEvent(PlayFabResultEvent<ListCertificateSummariesResponse> value) { }

	public void remove_OnMultiplayerListContainerImagesRequestEvent(PlayFabRequestEvent<ListContainerImagesRequest> value) { }

	public void remove_OnMultiplayerListContainerImagesResultEvent(PlayFabResultEvent<ListContainerImagesResponse> value) { }

	public void remove_OnMultiplayerListContainerImageTagsRequestEvent(PlayFabRequestEvent<ListContainerImageTagsRequest> value) { }

	public void remove_OnMultiplayerListContainerImageTagsResultEvent(PlayFabResultEvent<ListContainerImageTagsResponse> value) { }

	public void remove_OnMultiplayerListMatchmakingQueuesRequestEvent(PlayFabRequestEvent<ListMatchmakingQueuesRequest> value) { }

	public void remove_OnMultiplayerListMatchmakingQueuesResultEvent(PlayFabResultEvent<ListMatchmakingQueuesResult> value) { }

	public void remove_OnMultiplayerListMatchmakingTicketsForPlayerRequestEvent(PlayFabRequestEvent<ListMatchmakingTicketsForPlayerRequest> value) { }

	public void remove_OnMultiplayerListMatchmakingTicketsForPlayerResultEvent(PlayFabResultEvent<ListMatchmakingTicketsForPlayerResult> value) { }

	public void remove_OnMultiplayerListMultiplayerServersRequestEvent(PlayFabRequestEvent<ListMultiplayerServersRequest> value) { }

	public void remove_OnMultiplayerListMultiplayerServersResultEvent(PlayFabResultEvent<ListMultiplayerServersResponse> value) { }

	public void remove_OnMultiplayerListPartyQosServersRequestEvent(PlayFabRequestEvent<ListPartyQosServersRequest> value) { }

	public void remove_OnMultiplayerListPartyQosServersResultEvent(PlayFabResultEvent<ListPartyQosServersResponse> value) { }

	public void remove_OnMultiplayerListQosServersForTitleRequestEvent(PlayFabRequestEvent<ListQosServersForTitleRequest> value) { }

	public void remove_OnMultiplayerListQosServersForTitleResultEvent(PlayFabResultEvent<ListQosServersForTitleResponse> value) { }

	public void remove_OnMultiplayerListSecretSummariesRequestEvent(PlayFabRequestEvent<ListSecretSummariesRequest> value) { }

	public void remove_OnMultiplayerListSecretSummariesResultEvent(PlayFabResultEvent<ListSecretSummariesResponse> value) { }

	public void remove_OnMultiplayerListServerBackfillTicketsForPlayerRequestEvent(PlayFabRequestEvent<ListServerBackfillTicketsForPlayerRequest> value) { }

	public void remove_OnMultiplayerListServerBackfillTicketsForPlayerResultEvent(PlayFabResultEvent<ListServerBackfillTicketsForPlayerResult> value) { }

	public void remove_OnMultiplayerListTitleMultiplayerServersQuotaChangesRequestEvent(PlayFabRequestEvent<ListTitleMultiplayerServersQuotaChangesRequest> value) { }

	public void remove_OnMultiplayerListTitleMultiplayerServersQuotaChangesResultEvent(PlayFabResultEvent<ListTitleMultiplayerServersQuotaChangesResponse> value) { }

	public void remove_OnMultiplayerListVirtualMachineSummariesRequestEvent(PlayFabRequestEvent<ListVirtualMachineSummariesRequest> value) { }

	public void remove_OnMultiplayerListVirtualMachineSummariesResultEvent(PlayFabResultEvent<ListVirtualMachineSummariesResponse> value) { }

	public void remove_OnMultiplayerRemoveMatchmakingQueueRequestEvent(PlayFabRequestEvent<RemoveMatchmakingQueueRequest> value) { }

	public void remove_OnMultiplayerRemoveMatchmakingQueueResultEvent(PlayFabResultEvent<RemoveMatchmakingQueueResult> value) { }

	public void remove_OnMultiplayerRemoveMemberRequestEvent(PlayFabRequestEvent<RemoveMemberFromLobbyRequest> value) { }

	public void remove_OnMultiplayerRemoveMemberResultEvent(PlayFabResultEvent<LobbyEmptyResult> value) { }

	public void remove_OnMultiplayerRequestMultiplayerServerRequestEvent(PlayFabRequestEvent<RequestMultiplayerServerRequest> value) { }

	public void remove_OnMultiplayerRequestMultiplayerServerResultEvent(PlayFabResultEvent<RequestMultiplayerServerResponse> value) { }

	public void remove_OnMultiplayerRequestPartyServiceRequestEvent(PlayFabRequestEvent<RequestPartyServiceRequest> value) { }

	public void remove_OnMultiplayerRequestPartyServiceResultEvent(PlayFabResultEvent<RequestPartyServiceResponse> value) { }

	public void remove_OnMultiplayerRolloverContainerRegistryCredentialsRequestEvent(PlayFabRequestEvent<RolloverContainerRegistryCredentialsRequest> value) { }

	public void remove_OnMultiplayerRolloverContainerRegistryCredentialsResultEvent(PlayFabResultEvent<RolloverContainerRegistryCredentialsResponse> value) { }

	public void remove_OnMultiplayerSetMatchmakingQueueRequestEvent(PlayFabRequestEvent<SetMatchmakingQueueRequest> value) { }

	public void remove_OnMultiplayerSetMatchmakingQueueResultEvent(PlayFabResultEvent<SetMatchmakingQueueResult> value) { }

	public void remove_OnMultiplayerShutdownMultiplayerServerRequestEvent(PlayFabRequestEvent<ShutdownMultiplayerServerRequest> value) { }

	public void remove_OnMultiplayerShutdownMultiplayerServerResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void remove_OnMultiplayerSubscribeToLobbyResourceRequestEvent(PlayFabRequestEvent<SubscribeToLobbyResourceRequest> value) { }

	public void remove_OnMultiplayerSubscribeToLobbyResourceResultEvent(PlayFabResultEvent<SubscribeToLobbyResourceResult> value) { }

	public void remove_OnMultiplayerSubscribeToMatchmakingResourceRequestEvent(PlayFabRequestEvent<SubscribeToMatchResourceRequest> value) { }

	public void remove_OnMultiplayerSubscribeToMatchmakingResourceResultEvent(PlayFabResultEvent<SubscribeToMatchResourceResult> value) { }

	public void remove_OnMultiplayerUnsubscribeFromLobbyResourceRequestEvent(PlayFabRequestEvent<UnsubscribeFromLobbyResourceRequest> value) { }

	public void remove_OnMultiplayerUnsubscribeFromLobbyResourceResultEvent(PlayFabResultEvent<LobbyEmptyResult> value) { }

	public void remove_OnMultiplayerUnsubscribeFromMatchmakingResourceRequestEvent(PlayFabRequestEvent<UnsubscribeFromMatchResourceRequest> value) { }

	public void remove_OnMultiplayerUnsubscribeFromMatchmakingResourceResultEvent(PlayFabResultEvent<UnsubscribeFromMatchResourceResult> value) { }

	public void remove_OnMultiplayerUntagContainerImageRequestEvent(PlayFabRequestEvent<UntagContainerImageRequest> value) { }

	public void remove_OnMultiplayerUntagContainerImageResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void remove_OnMultiplayerUpdateBuildAliasRequestEvent(PlayFabRequestEvent<UpdateBuildAliasRequest> value) { }

	public void remove_OnMultiplayerUpdateBuildAliasResultEvent(PlayFabResultEvent<BuildAliasDetailsResponse> value) { }

	public void remove_OnMultiplayerUpdateBuildNameRequestEvent(PlayFabRequestEvent<UpdateBuildNameRequest> value) { }

	public void remove_OnMultiplayerUpdateBuildNameResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void remove_OnMultiplayerUpdateBuildRegionRequestEvent(PlayFabRequestEvent<UpdateBuildRegionRequest> value) { }

	public void remove_OnMultiplayerUpdateBuildRegionResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void remove_OnMultiplayerUpdateBuildRegionsRequestEvent(PlayFabRequestEvent<UpdateBuildRegionsRequest> value) { }

	public void remove_OnMultiplayerUpdateBuildRegionsResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void remove_OnMultiplayerUpdateLobbyAsServerRequestEvent(PlayFabRequestEvent<UpdateLobbyAsServerRequest> value) { }

	public void remove_OnMultiplayerUpdateLobbyAsServerResultEvent(PlayFabResultEvent<LobbyEmptyResult> value) { }

	public void remove_OnMultiplayerUpdateLobbyRequestEvent(PlayFabRequestEvent<UpdateLobbyRequest> value) { }

	public void remove_OnMultiplayerUpdateLobbyResultEvent(PlayFabResultEvent<LobbyEmptyResult> value) { }

	public void remove_OnMultiplayerUploadCertificateRequestEvent(PlayFabRequestEvent<UploadCertificateRequest> value) { }

	public void remove_OnMultiplayerUploadCertificateResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void remove_OnMultiplayerUploadSecretRequestEvent(PlayFabRequestEvent<UploadSecretRequest> value) { }

	public void remove_OnMultiplayerUploadSecretResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void remove_OnOpenTradeRequestEvent(PlayFabRequestEvent<OpenTradeRequest> value) { }

	public void remove_OnOpenTradeResultEvent(PlayFabResultEvent<OpenTradeResponse> value) { }

	public void remove_OnPayForPurchaseRequestEvent(PlayFabRequestEvent<PayForPurchaseRequest> value) { }

	public void remove_OnPayForPurchaseResultEvent(PlayFabResultEvent<PayForPurchaseResult> value) { }

	public void remove_OnProfilesGetGlobalPolicyRequestEvent(PlayFabRequestEvent<GetGlobalPolicyRequest> value) { }

	public void remove_OnProfilesGetGlobalPolicyResultEvent(PlayFabResultEvent<GetGlobalPolicyResponse> value) { }

	public void remove_OnProfilesGetProfileRequestEvent(PlayFabRequestEvent<GetEntityProfileRequest> value) { }

	public void remove_OnProfilesGetProfileResultEvent(PlayFabResultEvent<GetEntityProfileResponse> value) { }

	public void remove_OnProfilesGetProfilesRequestEvent(PlayFabRequestEvent<GetEntityProfilesRequest> value) { }

	public void remove_OnProfilesGetProfilesResultEvent(PlayFabResultEvent<GetEntityProfilesResponse> value) { }

	public void remove_OnProfilesGetTitlePlayersFromMasterPlayerAccountIdsRequestEvent(PlayFabRequestEvent<GetTitlePlayersFromMasterPlayerAccountIdsRequest> value) { }

	public void remove_OnProfilesGetTitlePlayersFromMasterPlayerAccountIdsResultEvent(PlayFabResultEvent<GetTitlePlayersFromMasterPlayerAccountIdsResponse> value) { }

	public void remove_OnProfilesGetTitlePlayersFromXboxLiveIDsRequestEvent(PlayFabRequestEvent<GetTitlePlayersFromXboxLiveIDsRequest> value) { }

	public void remove_OnProfilesGetTitlePlayersFromXboxLiveIDsResultEvent(PlayFabResultEvent<GetTitlePlayersFromProviderIDsResponse> value) { }

	public void remove_OnProfilesSetDisplayNameRequestEvent(PlayFabRequestEvent<SetDisplayNameRequest> value) { }

	public void remove_OnProfilesSetDisplayNameResultEvent(PlayFabResultEvent<SetDisplayNameResponse> value) { }

	public void remove_OnProfilesSetGlobalPolicyRequestEvent(PlayFabRequestEvent<SetGlobalPolicyRequest> value) { }

	public void remove_OnProfilesSetGlobalPolicyResultEvent(PlayFabResultEvent<SetGlobalPolicyResponse> value) { }

	public void remove_OnProfilesSetProfileLanguageRequestEvent(PlayFabRequestEvent<SetProfileLanguageRequest> value) { }

	public void remove_OnProfilesSetProfileLanguageResultEvent(PlayFabResultEvent<SetProfileLanguageResponse> value) { }

	public void remove_OnProfilesSetProfilePolicyRequestEvent(PlayFabRequestEvent<SetEntityProfilePolicyRequest> value) { }

	public void remove_OnProfilesSetProfilePolicyResultEvent(PlayFabResultEvent<SetEntityProfilePolicyResponse> value) { }

	public void remove_OnProgressionCreateLeaderboardDefinitionRequestEvent(PlayFabRequestEvent<CreateLeaderboardDefinitionRequest> value) { }

	public void remove_OnProgressionCreateLeaderboardDefinitionResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void remove_OnProgressionCreateStatisticDefinitionRequestEvent(PlayFabRequestEvent<CreateStatisticDefinitionRequest> value) { }

	public void remove_OnProgressionCreateStatisticDefinitionResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void remove_OnProgressionDeleteLeaderboardDefinitionRequestEvent(PlayFabRequestEvent<DeleteLeaderboardDefinitionRequest> value) { }

	public void remove_OnProgressionDeleteLeaderboardDefinitionResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void remove_OnProgressionDeleteLeaderboardEntriesRequestEvent(PlayFabRequestEvent<DeleteLeaderboardEntriesRequest> value) { }

	public void remove_OnProgressionDeleteLeaderboardEntriesResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void remove_OnProgressionDeleteStatisticDefinitionRequestEvent(PlayFabRequestEvent<DeleteStatisticDefinitionRequest> value) { }

	public void remove_OnProgressionDeleteStatisticDefinitionResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void remove_OnProgressionDeleteStatisticsRequestEvent(PlayFabRequestEvent<DeleteStatisticsRequest> value) { }

	public void remove_OnProgressionDeleteStatisticsResultEvent(PlayFabResultEvent<DeleteStatisticsResponse> value) { }

	public void remove_OnProgressionGetFriendLeaderboardForEntityRequestEvent(PlayFabRequestEvent<GetFriendLeaderboardForEntityRequest> value) { }

	public void remove_OnProgressionGetFriendLeaderboardForEntityResultEvent(PlayFabResultEvent<GetEntityLeaderboardResponse> value) { }

	public void remove_OnProgressionGetLeaderboardAroundEntityRequestEvent(PlayFabRequestEvent<GetLeaderboardAroundEntityRequest> value) { }

	public void remove_OnProgressionGetLeaderboardAroundEntityResultEvent(PlayFabResultEvent<GetEntityLeaderboardResponse> value) { }

	public void remove_OnProgressionGetLeaderboardDefinitionRequestEvent(PlayFabRequestEvent<GetLeaderboardDefinitionRequest> value) { }

	public void remove_OnProgressionGetLeaderboardDefinitionResultEvent(PlayFabResultEvent<GetLeaderboardDefinitionResponse> value) { }

	public void remove_OnProgressionGetLeaderboardForEntitiesRequestEvent(PlayFabRequestEvent<GetLeaderboardForEntitiesRequest> value) { }

	public void remove_OnProgressionGetLeaderboardForEntitiesResultEvent(PlayFabResultEvent<GetEntityLeaderboardResponse> value) { }

	public void remove_OnProgressionGetLeaderboardRequestEvent(PlayFabRequestEvent<GetEntityLeaderboardRequest> value) { }

	public void remove_OnProgressionGetLeaderboardResultEvent(PlayFabResultEvent<GetEntityLeaderboardResponse> value) { }

	public void remove_OnProgressionGetStatisticDefinitionRequestEvent(PlayFabRequestEvent<GetStatisticDefinitionRequest> value) { }

	public void remove_OnProgressionGetStatisticDefinitionResultEvent(PlayFabResultEvent<GetStatisticDefinitionResponse> value) { }

	public void remove_OnProgressionGetStatisticsForEntitiesRequestEvent(PlayFabRequestEvent<GetStatisticsForEntitiesRequest> value) { }

	public void remove_OnProgressionGetStatisticsForEntitiesResultEvent(PlayFabResultEvent<GetStatisticsForEntitiesResponse> value) { }

	public void remove_OnProgressionGetStatisticsRequestEvent(PlayFabRequestEvent<GetStatisticsRequest> value) { }

	public void remove_OnProgressionGetStatisticsResultEvent(PlayFabResultEvent<GetStatisticsResponse> value) { }

	public void remove_OnProgressionIncrementLeaderboardVersionRequestEvent(PlayFabRequestEvent<IncrementLeaderboardVersionRequest> value) { }

	public void remove_OnProgressionIncrementLeaderboardVersionResultEvent(PlayFabResultEvent<IncrementLeaderboardVersionResponse> value) { }

	public void remove_OnProgressionIncrementStatisticVersionRequestEvent(PlayFabRequestEvent<IncrementStatisticVersionRequest> value) { }

	public void remove_OnProgressionIncrementStatisticVersionResultEvent(PlayFabResultEvent<IncrementStatisticVersionResponse> value) { }

	public void remove_OnProgressionListLeaderboardDefinitionsRequestEvent(PlayFabRequestEvent<ListLeaderboardDefinitionsRequest> value) { }

	public void remove_OnProgressionListLeaderboardDefinitionsResultEvent(PlayFabResultEvent<ListLeaderboardDefinitionsResponse> value) { }

	public void remove_OnProgressionListStatisticDefinitionsRequestEvent(PlayFabRequestEvent<ListStatisticDefinitionsRequest> value) { }

	public void remove_OnProgressionListStatisticDefinitionsResultEvent(PlayFabResultEvent<ListStatisticDefinitionsResponse> value) { }

	public void remove_OnProgressionUnlinkAggregationSourceFromStatisticRequestEvent(PlayFabRequestEvent<UnlinkAggregationSourceFromStatisticRequest> value) { }

	public void remove_OnProgressionUnlinkAggregationSourceFromStatisticResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void remove_OnProgressionUnlinkLeaderboardFromStatisticRequestEvent(PlayFabRequestEvent<UnlinkLeaderboardFromStatisticRequest> value) { }

	public void remove_OnProgressionUnlinkLeaderboardFromStatisticResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void remove_OnProgressionUpdateLeaderboardDefinitionRequestEvent(PlayFabRequestEvent<UpdateLeaderboardDefinitionRequest> value) { }

	public void remove_OnProgressionUpdateLeaderboardDefinitionResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void remove_OnProgressionUpdateLeaderboardEntriesRequestEvent(PlayFabRequestEvent<UpdateLeaderboardEntriesRequest> value) { }

	public void remove_OnProgressionUpdateLeaderboardEntriesResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void remove_OnProgressionUpdateStatisticDefinitionRequestEvent(PlayFabRequestEvent<UpdateStatisticDefinitionRequest> value) { }

	public void remove_OnProgressionUpdateStatisticDefinitionResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void remove_OnProgressionUpdateStatisticsRequestEvent(PlayFabRequestEvent<UpdateStatisticsRequest> value) { }

	public void remove_OnProgressionUpdateStatisticsResultEvent(PlayFabResultEvent<UpdateStatisticsResponse> value) { }

	public void remove_OnPurchaseItemRequestEvent(PlayFabRequestEvent<PurchaseItemRequest> value) { }

	public void remove_OnPurchaseItemResultEvent(PlayFabResultEvent<PurchaseItemResult> value) { }

	public void remove_OnRedeemCouponRequestEvent(PlayFabRequestEvent<RedeemCouponRequest> value) { }

	public void remove_OnRedeemCouponResultEvent(PlayFabResultEvent<RedeemCouponResult> value) { }

	public void remove_OnRefreshPSNAuthTokenRequestEvent(PlayFabRequestEvent<RefreshPSNAuthTokenRequest> value) { }

	public void remove_OnRefreshPSNAuthTokenResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void remove_OnRegisterForIOSPushNotificationRequestEvent(PlayFabRequestEvent<RegisterForIOSPushNotificationRequest> value) { }

	public void remove_OnRegisterForIOSPushNotificationResultEvent(PlayFabResultEvent<RegisterForIOSPushNotificationResult> value) { }

	public void remove_OnRegisterPlayFabUserRequestEvent(PlayFabRequestEvent<RegisterPlayFabUserRequest> value) { }

	public void remove_OnRegisterPlayFabUserResultEvent(PlayFabResultEvent<RegisterPlayFabUserResult> value) { }

	public void remove_OnRemoveContactEmailRequestEvent(PlayFabRequestEvent<RemoveContactEmailRequest> value) { }

	public void remove_OnRemoveContactEmailResultEvent(PlayFabResultEvent<RemoveContactEmailResult> value) { }

	public void remove_OnRemoveFriendRequestEvent(PlayFabRequestEvent<RemoveFriendRequest> value) { }

	public void remove_OnRemoveFriendResultEvent(PlayFabResultEvent<RemoveFriendResult> value) { }

	public void remove_OnRemoveGenericIDRequestEvent(PlayFabRequestEvent<RemoveGenericIDRequest> value) { }

	public void remove_OnRemoveGenericIDResultEvent(PlayFabResultEvent<RemoveGenericIDResult> value) { }

	public void remove_OnRemoveSharedGroupMembersRequestEvent(PlayFabRequestEvent<RemoveSharedGroupMembersRequest> value) { }

	public void remove_OnRemoveSharedGroupMembersResultEvent(PlayFabResultEvent<RemoveSharedGroupMembersResult> value) { }

	public void remove_OnReportAdActivityRequestEvent(PlayFabRequestEvent<ReportAdActivityRequest> value) { }

	public void remove_OnReportAdActivityResultEvent(PlayFabResultEvent<ReportAdActivityResult> value) { }

	public void remove_OnReportDeviceInfoRequestEvent(PlayFabRequestEvent<DeviceInfoRequest> value) { }

	public void remove_OnReportDeviceInfoResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void remove_OnReportPlayerRequestEvent(PlayFabRequestEvent<ReportPlayerClientRequest> value) { }

	public void remove_OnReportPlayerResultEvent(PlayFabResultEvent<ReportPlayerClientResult> value) { }

	public void remove_OnRestoreIOSPurchasesRequestEvent(PlayFabRequestEvent<RestoreIOSPurchasesRequest> value) { }

	public void remove_OnRestoreIOSPurchasesResultEvent(PlayFabResultEvent<RestoreIOSPurchasesResult> value) { }

	public void remove_OnRewardAdActivityRequestEvent(PlayFabRequestEvent<RewardAdActivityRequest> value) { }

	public void remove_OnRewardAdActivityResultEvent(PlayFabResultEvent<RewardAdActivityResult> value) { }

	public void remove_OnSendAccountRecoveryEmailRequestEvent(PlayFabRequestEvent<SendAccountRecoveryEmailRequest> value) { }

	public void remove_OnSendAccountRecoveryEmailResultEvent(PlayFabResultEvent<SendAccountRecoveryEmailResult> value) { }

	public void remove_OnSetFriendTagsRequestEvent(PlayFabRequestEvent<SetFriendTagsRequest> value) { }

	public void remove_OnSetFriendTagsResultEvent(PlayFabResultEvent<SetFriendTagsResult> value) { }

	public void remove_OnSetPlayerSecretRequestEvent(PlayFabRequestEvent<SetPlayerSecretRequest> value) { }

	public void remove_OnSetPlayerSecretResultEvent(PlayFabResultEvent<SetPlayerSecretResult> value) { }

	public void remove_OnStartPurchaseRequestEvent(PlayFabRequestEvent<StartPurchaseRequest> value) { }

	public void remove_OnStartPurchaseResultEvent(PlayFabResultEvent<StartPurchaseResult> value) { }

	public void remove_OnSubtractUserVirtualCurrencyRequestEvent(PlayFabRequestEvent<SubtractUserVirtualCurrencyRequest> value) { }

	public void remove_OnSubtractUserVirtualCurrencyResultEvent(PlayFabResultEvent<ModifyUserVirtualCurrencyResult> value) { }

	public void remove_OnUnlinkAndroidDeviceIDRequestEvent(PlayFabRequestEvent<UnlinkAndroidDeviceIDRequest> value) { }

	public void remove_OnUnlinkAndroidDeviceIDResultEvent(PlayFabResultEvent<UnlinkAndroidDeviceIDResult> value) { }

	public void remove_OnUnlinkAppleRequestEvent(PlayFabRequestEvent<UnlinkAppleRequest> value) { }

	public void remove_OnUnlinkAppleResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void remove_OnUnlinkBattleNetAccountRequestEvent(PlayFabRequestEvent<UnlinkBattleNetAccountRequest> value) { }

	public void remove_OnUnlinkBattleNetAccountResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void remove_OnUnlinkCustomIDRequestEvent(PlayFabRequestEvent<UnlinkCustomIDRequest> value) { }

	public void remove_OnUnlinkCustomIDResultEvent(PlayFabResultEvent<UnlinkCustomIDResult> value) { }

	public void remove_OnUnlinkFacebookAccountRequestEvent(PlayFabRequestEvent<UnlinkFacebookAccountRequest> value) { }

	public void remove_OnUnlinkFacebookAccountResultEvent(PlayFabResultEvent<UnlinkFacebookAccountResult> value) { }

	public void remove_OnUnlinkFacebookInstantGamesIdRequestEvent(PlayFabRequestEvent<UnlinkFacebookInstantGamesIdRequest> value) { }

	public void remove_OnUnlinkFacebookInstantGamesIdResultEvent(PlayFabResultEvent<UnlinkFacebookInstantGamesIdResult> value) { }

	public void remove_OnUnlinkGameCenterAccountRequestEvent(PlayFabRequestEvent<UnlinkGameCenterAccountRequest> value) { }

	public void remove_OnUnlinkGameCenterAccountResultEvent(PlayFabResultEvent<UnlinkGameCenterAccountResult> value) { }

	public void remove_OnUnlinkGoogleAccountRequestEvent(PlayFabRequestEvent<UnlinkGoogleAccountRequest> value) { }

	public void remove_OnUnlinkGoogleAccountResultEvent(PlayFabResultEvent<UnlinkGoogleAccountResult> value) { }

	public void remove_OnUnlinkGooglePlayGamesServicesAccountRequestEvent(PlayFabRequestEvent<UnlinkGooglePlayGamesServicesAccountRequest> value) { }

	public void remove_OnUnlinkGooglePlayGamesServicesAccountResultEvent(PlayFabResultEvent<UnlinkGooglePlayGamesServicesAccountResult> value) { }

	public void remove_OnUnlinkIOSDeviceIDRequestEvent(PlayFabRequestEvent<UnlinkIOSDeviceIDRequest> value) { }

	public void remove_OnUnlinkIOSDeviceIDResultEvent(PlayFabResultEvent<UnlinkIOSDeviceIDResult> value) { }

	public void remove_OnUnlinkKongregateRequestEvent(PlayFabRequestEvent<UnlinkKongregateAccountRequest> value) { }

	public void remove_OnUnlinkKongregateResultEvent(PlayFabResultEvent<UnlinkKongregateAccountResult> value) { }

	public void remove_OnUnlinkNintendoServiceAccountRequestEvent(PlayFabRequestEvent<UnlinkNintendoServiceAccountRequest> value) { }

	public void remove_OnUnlinkNintendoServiceAccountResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void remove_OnUnlinkNintendoSwitchDeviceIdRequestEvent(PlayFabRequestEvent<UnlinkNintendoSwitchDeviceIdRequest> value) { }

	public void remove_OnUnlinkNintendoSwitchDeviceIdResultEvent(PlayFabResultEvent<UnlinkNintendoSwitchDeviceIdResult> value) { }

	public void remove_OnUnlinkOpenIdConnectRequestEvent(PlayFabRequestEvent<UnlinkOpenIdConnectRequest> value) { }

	public void remove_OnUnlinkOpenIdConnectResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void remove_OnUnlinkPSNAccountRequestEvent(PlayFabRequestEvent<UnlinkPSNAccountRequest> value) { }

	public void remove_OnUnlinkPSNAccountResultEvent(PlayFabResultEvent<UnlinkPSNAccountResult> value) { }

	public void remove_OnUnlinkSteamAccountRequestEvent(PlayFabRequestEvent<UnlinkSteamAccountRequest> value) { }

	public void remove_OnUnlinkSteamAccountResultEvent(PlayFabResultEvent<UnlinkSteamAccountResult> value) { }

	public void remove_OnUnlinkTwitchRequestEvent(PlayFabRequestEvent<UnlinkTwitchAccountRequest> value) { }

	public void remove_OnUnlinkTwitchResultEvent(PlayFabResultEvent<UnlinkTwitchAccountResult> value) { }

	public void remove_OnUnlinkXboxAccountRequestEvent(PlayFabRequestEvent<UnlinkXboxAccountRequest> value) { }

	public void remove_OnUnlinkXboxAccountResultEvent(PlayFabResultEvent<UnlinkXboxAccountResult> value) { }

	public void remove_OnUnlockContainerInstanceRequestEvent(PlayFabRequestEvent<UnlockContainerInstanceRequest> value) { }

	public void remove_OnUnlockContainerInstanceResultEvent(PlayFabResultEvent<UnlockContainerItemResult> value) { }

	public void remove_OnUnlockContainerItemRequestEvent(PlayFabRequestEvent<UnlockContainerItemRequest> value) { }

	public void remove_OnUnlockContainerItemResultEvent(PlayFabResultEvent<UnlockContainerItemResult> value) { }

	public void remove_OnUpdateAvatarUrlRequestEvent(PlayFabRequestEvent<UpdateAvatarUrlRequest> value) { }

	public void remove_OnUpdateAvatarUrlResultEvent(PlayFabResultEvent<EmptyResponse> value) { }

	public void remove_OnUpdateCharacterDataRequestEvent(PlayFabRequestEvent<UpdateCharacterDataRequest> value) { }

	public void remove_OnUpdateCharacterDataResultEvent(PlayFabResultEvent<UpdateCharacterDataResult> value) { }

	public void remove_OnUpdateCharacterStatisticsRequestEvent(PlayFabRequestEvent<UpdateCharacterStatisticsRequest> value) { }

	public void remove_OnUpdateCharacterStatisticsResultEvent(PlayFabResultEvent<UpdateCharacterStatisticsResult> value) { }

	public void remove_OnUpdatePlayerCustomPropertiesRequestEvent(PlayFabRequestEvent<UpdatePlayerCustomPropertiesRequest> value) { }

	public void remove_OnUpdatePlayerCustomPropertiesResultEvent(PlayFabResultEvent<UpdatePlayerCustomPropertiesResult> value) { }

	public void remove_OnUpdatePlayerStatisticsRequestEvent(PlayFabRequestEvent<UpdatePlayerStatisticsRequest> value) { }

	public void remove_OnUpdatePlayerStatisticsResultEvent(PlayFabResultEvent<UpdatePlayerStatisticsResult> value) { }

	public void remove_OnUpdateSharedGroupDataRequestEvent(PlayFabRequestEvent<UpdateSharedGroupDataRequest> value) { }

	public void remove_OnUpdateSharedGroupDataResultEvent(PlayFabResultEvent<UpdateSharedGroupDataResult> value) { }

	public void remove_OnUpdateUserDataRequestEvent(PlayFabRequestEvent<UpdateUserDataRequest> value) { }

	public void remove_OnUpdateUserDataResultEvent(PlayFabResultEvent<UpdateUserDataResult> value) { }

	public void remove_OnUpdateUserPublisherDataRequestEvent(PlayFabRequestEvent<UpdateUserDataRequest> value) { }

	public void remove_OnUpdateUserPublisherDataResultEvent(PlayFabResultEvent<UpdateUserDataResult> value) { }

	public void remove_OnUpdateUserTitleDisplayNameRequestEvent(PlayFabRequestEvent<UpdateUserTitleDisplayNameRequest> value) { }

	public void remove_OnUpdateUserTitleDisplayNameResultEvent(PlayFabResultEvent<UpdateUserTitleDisplayNameResult> value) { }

	public void remove_OnValidateAmazonIAPReceiptRequestEvent(PlayFabRequestEvent<ValidateAmazonReceiptRequest> value) { }

	public void remove_OnValidateAmazonIAPReceiptResultEvent(PlayFabResultEvent<ValidateAmazonReceiptResult> value) { }

	public void remove_OnValidateGooglePlayPurchaseRequestEvent(PlayFabRequestEvent<ValidateGooglePlayPurchaseRequest> value) { }

	public void remove_OnValidateGooglePlayPurchaseResultEvent(PlayFabResultEvent<ValidateGooglePlayPurchaseResult> value) { }

	public void remove_OnValidateIOSReceiptRequestEvent(PlayFabRequestEvent<ValidateIOSReceiptRequest> value) { }

	public void remove_OnValidateIOSReceiptResultEvent(PlayFabResultEvent<ValidateIOSReceiptResult> value) { }

	public void remove_OnValidateWindowsStoreReceiptRequestEvent(PlayFabRequestEvent<ValidateWindowsReceiptRequest> value) { }

	public void remove_OnValidateWindowsStoreReceiptResultEvent(PlayFabResultEvent<ValidateWindowsReceiptResult> value) { }

	public void remove_OnWriteCharacterEventRequestEvent(PlayFabRequestEvent<WriteClientCharacterEventRequest> value) { }

	public void remove_OnWriteCharacterEventResultEvent(PlayFabResultEvent<WriteEventResponse> value) { }

	public void remove_OnWritePlayerEventRequestEvent(PlayFabRequestEvent<WriteClientPlayerEventRequest> value) { }

	public void remove_OnWritePlayerEventResultEvent(PlayFabResultEvent<WriteEventResponse> value) { }

	public void remove_OnWriteTitleEventRequestEvent(PlayFabRequestEvent<WriteTitleEventRequest> value) { }

	public void remove_OnWriteTitleEventResultEvent(PlayFabResultEvent<WriteEventResponse> value) { }

	public void UnregisterInstance(object instance) { }

}

