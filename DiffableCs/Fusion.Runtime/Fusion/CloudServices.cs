namespace Fusion;

internal class CloudServices : T, Action<IDebugDisplaySettingsData>, T, Action<ILckCamera>, T
{
	[CompilerGenerated]
	private sealed class <<HandleReflexiveInfoMessage>b__98_0>d : T
	{
		public int <>1__state; //Field offset: 0x10
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x30
		public CloudServices <>4__this; //Field offset: 0x38
		private int <timeout>5__1; //Field offset: 0x40
		private TaskAwaiter <>u__1; //Field offset: 0x48

		public <<HandleReflexiveInfoMessage>b__98_0>d() { }

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private sealed class <<MoveSessionToNewRoom>g__RejoinSession|117_1>d : Action<GetPublisherDataResult>
	{
		public int <>1__state; //Field offset: 0x10
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x18
		public GameMode gameMode; //Field offset: 0x30
		public CancellationToken cancellationToken; //Field offset: 0x38
		public string targetSession; //Field offset: 0x40
		public CloudServices <>4__this; //Field offset: 0x48
		private RejoinMetadata <rejoinMetadata>5__1; //Field offset: 0x50
		private short <enterRoomResult>5__2; //Field offset: 0x238
		private int <playerRefCountOverride>5__3; //Field offset: 0x23C
		private ShutdownReason <result>5__4; //Field offset: 0x240
		private short <>s__5; //Field offset: 0x244
		private IEnumerator<PlayerRef> <>s__6; //Field offset: 0x248
		private PlayerRef <ref>5__7; //Field offset: 0x250
		private ShutdownReason <>s__8; //Field offset: 0x254
		private Exception <e>5__9; //Field offset: 0x258
		private TaskAwaiter <>u__1; //Field offset: 0x260
		private TaskAwaiter<short> <>u__2; //Field offset: 0x268
		private TaskAwaiter<ShutdownReason> <>u__3; //Field offset: 0x270

		public <<MoveSessionToNewRoom>g__RejoinSession|117_1>d() { }

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private sealed class <<MoveSessionToNewRoom>g__WaitRejoin|117_0>d : T
	{
		public int <>1__state; //Field offset: 0x10
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x18
		public CancellationToken cancellationToken; //Field offset: 0x30
		public CloudServices <>4__this; //Field offset: 0x38
		private Stopwatch <watch>5__1; //Field offset: 0x40
		private Queue<PlayerRef> <playerRefs>5__2; //Field offset: 0x48
		private PlayerRef <playerRef>5__3; //Field offset: 0x50
		private Nullable<int> <actor>5__4; //Field offset: 0x54
		private TaskAwaiter <>u__1; //Field offset: 0x60

		public <<MoveSessionToNewRoom>g__WaitRejoin|117_0>d() { }

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private sealed class <<Run_ReversePing>b__0>d : Action<GetPurchaseResult>
	{
		public int <>1__state; //Field offset: 0x10
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x30
		public <>c__DisplayClass114_0 <>4__this; //Field offset: 0x38
		private int <i>5__1; //Field offset: 0x40
		private TaskAwaiter <>u__1; //Field offset: 0x48

		public <<Run_ReversePing>b__0>d() { }

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Region, string> <>9__5_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal string <OnRegionListReceived>b__5_0(Region region) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass114_0
	{
		private struct Segment
		{
			public const int SIZE = null; //Field offset: 0x0
			public const int WORD_COUNT = null; //Field offset: 0x0
			internal const int BYTE_OF_NEXT = null; //Field offset: 0x0
			internal const int BYTE_COUNT_OF_NEXT = null; //Field offset: 0x0
			private const uint __STATIC_ASSERT_ENSURE_PERFECT_FIT = null; //Field offset: 0x0
			public Ptr Next; //Field offset: 0x0

		}

		public CloudServices <>4__this; //Field offset: 0x10
		public NetAddress remoteAddr; //Field offset: 0x18

		public <>c__DisplayClass114_0() { }

		[AsyncStateMachine(typeof(<<Run_ReversePing>b__0>d))]
		[DebuggerStepThrough]
		internal Task <Run_ReversePing>b__0(CancellationToken token) { }

		internal bool <Run_ReversePing>g__SendPing|1(NetAddress netAddress) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass116_0
	{
		public CloudServices <>4__this; //Field offset: 0x10
		public string sessionId; //Field offset: 0x18

		public <>c__DisplayClass116_0() { }

		internal Task <TriggerMoveSessionToNewRoom>b__0(CancellationToken token) { }

	}

	[CompilerGenerated]
	private sealed class <ConfirmJoin>d__102 : T
	{
		public int <>1__state; //Field offset: 0x10
		public AsyncTaskMethodBuilder<bool> <>t__builder; //Field offset: 0x18
		public CloudServices <>4__this; //Field offset: 0x30
		private Stopwatch <timer>5__1; //Field offset: 0x38
		private JoinProcessStage <>s__2; //Field offset: 0x40
		private TaskAwaiter <>u__1; //Field offset: 0x48

		public <ConfirmJoin>d__102() { }

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private sealed class <ConnectToCloud>d__72 : Action<GetQueueStatisticsResult>
	{
		public int <>1__state; //Field offset: 0x10
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x18
		public AppSettings appSettings; //Field offset: 0x30
		public AuthenticationValues authentication; //Field offset: 0x38
		public CancellationToken cancellationToken; //Field offset: 0x40
		public CloudServices <>4__this; //Field offset: 0x48
		private TaskAwaiter <>u__1; //Field offset: 0x50

		public <ConnectToCloud>d__72() { }

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private sealed class <DisconnectFromCloud>d__75 : T
	{
		public int <>1__state; //Field offset: 0x10
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x18
		public CloudServices <>4__this; //Field offset: 0x30
		private TaskAwaiter <>u__1; //Field offset: 0x38

		public <DisconnectFromCloud>d__75() { }

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private sealed class <HandleReflexiveInfoMessage>d__98 : Action<GetRemoteLoginEndpointResponse>
	{
		public int <>1__state; //Field offset: 0x10
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x18
		public int sender; //Field offset: 0x38
		public ReflexiveInfo reflexiveInfo; //Field offset: 0x40
		public CloudServices <>4__this; //Field offset: 0x48
		private bool <>s__1; //Field offset: 0x50
		private GameMode <>s__2; //Field offset: 0x54
		private long <uniqueId>5__3; //Field offset: 0x58
		private TaskAwaiter<bool> <>u__1; //Field offset: 0x60
		private TaskAwaiter <>u__2; //Field offset: 0x68

		public <HandleReflexiveInfoMessage>d__98() { }

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private sealed class <HandleStartMessage>d__95 : T
	{
		public int <>1__state; //Field offset: 0x10
		public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x18
		public int sender; //Field offset: 0x38
		public Start start; //Field offset: 0x40
		public CloudServices <>4__this; //Field offset: 0x48
		private bool <>s__1; //Field offset: 0x50
		private bool <result>5__2; //Field offset: 0x51
		private NetworkRunnerInitializeArgs <initArgs>5__3; //Field offset: 0x58
		private bool <>s__4; //Field offset: 0x1E8
		private GameMode <>s__5; //Field offset: 0x1EC
		private CloudServicesMetadata <>s__6; //Field offset: 0x1F0
		private StunResult <>s__7; //Field offset: 0x1F8
		private StunResult <>s__8; //Field offset: 0x200
		private CloudServicesMetadata <>s__9; //Field offset: 0x208
		private StunResult <>s__10; //Field offset: 0x210
		private StunResult <>s__11; //Field offset: 0x218
		private Exception <ex>5__12; //Field offset: 0x220
		private TaskAwaiter<bool> <>u__1; //Field offset: 0x228
		private TaskAwaiter<StunResult> <>u__2; //Field offset: 0x230

		public <HandleStartMessage>d__95() { }

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private sealed class <MoveSessionToNewRoom>d__117 : Action<GetStatisticsForEntitiesResponse>
	{
		public int <>1__state; //Field offset: 0x10
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x30
		public string sessionId; //Field offset: 0x38
		public CloudServices <>4__this; //Field offset: 0x40
		private TaskAwaiter <>u__1; //Field offset: 0x48

		public <MoveSessionToNewRoom>d__117() { }

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private sealed class <QueryReflexiveInfo>d__110 : T
	{
		public int <>1__state; //Field offset: 0x10
		public AsyncTaskMethodBuilder<StunResult> <>t__builder; //Field offset: 0x18
		public CloudServices <>4__this; //Field offset: 0x30
		private NetAddress <boundLocalAddress>5__1; //Field offset: 0x38
		private StunResult <>s__2; //Field offset: 0x50
		private TaskAwaiter<StunResult> <>u__1; //Field offset: 0x58

		public <QueryReflexiveInfo>d__110() { }

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private sealed class <SendJoin>d__88 : Action<IAsyncOperation>
	{
		public int <>1__state; //Field offset: 0x10
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x18
		public CancellationToken externalCancellationToken; //Field offset: 0x30
		public long uniqueId; //Field offset: 0x38
		public int playerRefOverride; //Field offset: 0x40
		public int playerRefCountOverride; //Field offset: 0x44
		public byte[] encryptionKeyOverride; //Field offset: 0x48
		public CloudServices <>4__this; //Field offset: 0x50
		private PeerMode <peerMode>5__1; //Field offset: 0x58
		private PluginGameMode <joinMode>5__2; //Field offset: 0x59
		private JoinMessageType <joinType>5__3; //Field offset: 0x5A
		private Join <joinRequest>5__4; //Field offset: 0x60
		private Join <joinResponse>5__5; //Field offset: 0x68
		private GameMode <>s__6; //Field offset: 0x70
		private Join <>s__7; //Field offset: 0x78
		private TaskAwaiter<Join> <>u__1; //Field offset: 0x80

		public <SendJoin>d__88() { }

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private sealed class <Service_HostMigrationSnapshot>d__105 : T
	{
		public int <>1__state; //Field offset: 0x10
		public AsyncTaskMethodBuilder<bool> <>t__builder; //Field offset: 0x18
		public CloudServices <>4__this; //Field offset: 0x30
		private TaskAwaiter<bool> <>u__1; //Field offset: 0x38

		public <Service_HostMigrationSnapshot>d__105() { }

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private static class ErrorMessages
	{
		public const string StartBeforeJoin = null; //Field offset: 0x0
		public const string RunnerFailInit = null; //Field offset: 0x0
		public const string JoinTimeout = null; //Field offset: 0x0

	}

	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private bool <IsNATPunchthroughEnabled>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private string <CustomSTUNServer>k__BackingField; //Field offset: 0x18
	private readonly CloudServicesMetadata _metadata; //Field offset: 0x20
	private readonly NetworkRunner _runner; //Field offset: 0x28
	private CloudCommunicator _communicator; //Field offset: 0x30
	private readonly Dictionary<string, SessionInfo> _cachedSessionList; //Field offset: 0x38
	private AsyncOperationHandler<Join> _joinAsyncHandler; //Field offset: 0x40
	private byte[] _dummyData; //Field offset: 0x48
	private CancellationTokenSource _dummyTrafficCts; //Field offset: 0x50
	private CancellationTokenSource _dummyTrafficLinkCts; //Field offset: 0x58

	public AuthenticationValues AuthenticationValues
	{
		 get { } //Length: 84
	}

	public string CachedRegionSummary
	{
		 get { } //Length: 36
	}

	public IEnumerable<PlayerRef> CommittedPlayerInternal
	{
		[IteratorStateMachine(typeof(<get_CommittedPlayerInternal>d__120))]
		 get { } //Length: 116
	}

	public ICommunicator Communicator
	{
		 get { } //Length: 8
	}

	public JoinProcessStage CurrentJoinStage
	{
		 get { } //Length: 24
	}

	public ProtocolMessageVersion CurrentProtocolMessageVersion
	{
		 get { } //Length: 24
	}

	public string CustomSTUNServer
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	public bool IsCloudReady
	{
		 get { } //Length: 32
	}

	public bool IsEncryptionEnabled
	{
		 get { } //Length: 148
	}

	public bool IsInLobby
	{
		 get { } //Length: 80
	}

	public bool IsInRoom
	{
		 get { } //Length: 80
	}

	public bool IsMasterClient
	{
		 get { } //Length: 68
	}

	public bool IsNATPunchthroughEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	private bool IsServerOrMasterClient
	{
		 get { } //Length: 164
	}

	public PlayerRef LocalPlayerRef
	{
		 get { } //Length: 164
	}

	public int MasterClientActorId
	{
		 get { } //Length: 64
	}

	public NATType NATType
	{
		 get { } //Length: 64
	}

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"average", "last"})]
	public ValueTuple<double, double> RoundTripTime
	{
		 get { } //Length: 300
	}

	public int SessionSlots
	{
		 get { } //Length: 64
	}

	public string UserId
	{
		 get { } //Length: 80
	}

	public CloudServices(NetworkRunner runner, CloudCommunicator communicator = null, RealtimeClient client = null, FusionAppSettings appSettings = null) { }

	[AsyncStateMachine(typeof(<<HandleReflexiveInfoMessage>b__98_0>d))]
	[CompilerGenerated]
	[DebuggerStepThrough]
	private Task <HandleReflexiveInfoMessage>b__98_0(CancellationToken token) { }

	[AsyncStateMachine(typeof(<<MoveSessionToNewRoom>g__RejoinSession|117_1>d))]
	[CompilerGenerated]
	[DebuggerStepThrough]
	private Task <MoveSessionToNewRoom>g__RejoinSession|117_1(GameMode gameMode, CancellationToken cancellationToken, string targetSession) { }

	[AsyncStateMachine(typeof(<<MoveSessionToNewRoom>g__WaitRejoin|117_0>d))]
	[CompilerGenerated]
	[DebuggerStepThrough]
	private Task <MoveSessionToNewRoom>g__WaitRejoin|117_0(CancellationToken cancellationToken) { }

	[CompilerGenerated]
	private bool <QueryReflexiveInfo>g__KeepRunning|110_0() { }

	[CompilerGenerated]
	private bool <QueryReflexiveInfo>g__SendAnyData|110_1(byte[] requestBytes, NetAddress target) { }

	[CompilerGenerated]
	private Task<bool> <SetupDummyTraffic>b__109_0() { }

	[CompilerGenerated]
	private void <SetupDummyTraffic>g__SendDummyTraffic|109_1(byte[] buffer) { }

	private AsyncConfig BuildAsyncConfig(CancellationToken externalCancellationToken = null) { }

	private bool CheckSubnet(NetAddress remotePrivateEndPoint) { }

	[AsyncStateMachine(typeof(<ConfirmJoin>d__102))]
	[DebuggerStepThrough]
	private Task<bool> ConfirmJoin() { }

	private void Connect(NATPunchStage punchStage, NetAddress endPoint) { }

	[AsyncStateMachine(typeof(<ConnectToCloud>d__72))]
	[DebuggerStepThrough]
	public Task ConnectToCloud(AppSettings appSettings, AuthenticationValues authentication = null, CancellationToken cancellationToken = null) { }

	[AsyncStateMachine(typeof(<DisconnectFromCloud>d__75))]
	[DebuggerStepThrough]
	public Task DisconnectFromCloud() { }

	public void Dispose() { }

	public Task<short> EnterRoom(StartGameArgs args) { }

	public CloudCommunicator ExtractCommunicator() { }

	public AuthenticationValues get_AuthenticationValues() { }

	public string get_CachedRegionSummary() { }

	[IteratorStateMachine(typeof(<get_CommittedPlayerInternal>d__120))]
	public IEnumerable<PlayerRef> get_CommittedPlayerInternal() { }

	public ICommunicator get_Communicator() { }

	public JoinProcessStage get_CurrentJoinStage() { }

	public ProtocolMessageVersion get_CurrentProtocolMessageVersion() { }

	[CompilerGenerated]
	public string get_CustomSTUNServer() { }

	public bool get_IsCloudReady() { }

	public bool get_IsEncryptionEnabled() { }

	public bool get_IsInLobby() { }

	public bool get_IsInRoom() { }

	public bool get_IsMasterClient() { }

	[CompilerGenerated]
	public bool get_IsNATPunchthroughEnabled() { }

	private bool get_IsServerOrMasterClient() { }

	public PlayerRef get_LocalPlayerRef() { }

	public int get_MasterClientActorId() { }

	public NATType get_NATType() { }

	public ValueTuple<double, double> get_RoundTripTime() { }

	public int get_SessionSlots() { }

	public string get_UserId() { }

	public string GetActorUserID(int actorID) { }

	private void HandleDisconnectMessage(int sender, Disconnect disconnect) { }

	private void HandleDummyTrafficSync(int sender, DummyTrafficSync dummyTrafficSync) { }

	private void HandleHostMigrationMessage(int sender, HostMigration hostMigration) { }

	private void HandleJoinMessage(int sender, Join join) { }

	private void HandleNetworkConfigMessage(int sender, NetworkConfigSync configSync) { }

	private bool HandlePhotonCloudDisconnect(ShutdownReason shutdownReason) { }

	private void HandlePlayerRefMapping(int sender, PlayerRefMapping msg) { }

	[AsyncStateMachine(typeof(<HandleReflexiveInfoMessage>d__98))]
	[DebuggerStepThrough]
	private void HandleReflexiveInfoMessage(int sender, ReflexiveInfo reflexiveInfo) { }

	private void HandleSnapshotMessage(int sender, Snapshot snapshot) { }

	[AsyncStateMachine(typeof(<HandleStartMessage>d__95))]
	[DebuggerStepThrough]
	private void HandleStartMessage(int sender, Start start) { }

	public bool IsPlayerCommitted(PlayerRef player) { }

	private bool IsPlayerCommitted(Room room, PlayerRef playerRef) { }

	public Task<short> JoinSessionLobby(SessionLobby sessionLobby, string lobbyID = null, LobbyType lobbyType = null, CancellationToken cancellationToken = null) { }

	[AsyncStateMachine(typeof(<MoveSessionToNewRoom>d__117))]
	[DebuggerStepThrough]
	private Task MoveSessionToNewRoom(CancellationToken token, string sessionId) { }

	public void OnConnected() { }

	public void OnConnectedToMaster() { }

	public void OnCreatedRoom() { }

	public void OnCreateRoomFailed(short returnCode, string message) { }

	public void OnCustomAuthenticationFailed(string debugMessage) { }

	public void OnCustomAuthenticationResponse(Dictionary<string, object> data) { }

	public void OnDisconnected(DisconnectCause cause) { }

	public void OnFriendListUpdate(List<FriendInfo> friendList) { }

	internal void OnInternalConnectionAttempt(int attempt, int totalConnectionAttempts, out bool shouldChange, out NetAddress newAddress) { }

	public void OnJoinedLobby() { }

	public void OnJoinedRoom() { }

	public void OnJoinRandomFailed(short returnCode, string message) { }

	public void OnJoinRoomFailed(short returnCode, string message) { }

	public void OnLeftLobby() { }

	public void OnLeftRoom() { }

	public void OnLobbyStatisticsUpdate(List<TypedLobbyInfo> lobbyStatistics) { }

	public void OnMasterClientSwitched(Player newMasterClient) { }

	public void OnPlayerEnteredRoom(Player newPlayer) { }

	public void OnPlayerLeftRoom(Player otherPlayer) { }

	public void OnPlayerPropertiesUpdate(Player targetPlayer, PhotonHashtable changedProps) { }

	public void OnRegionListReceived(RegionHandler regionHandler) { }

	internal void OnRoomChanged() { }

	private void OnRoomListChanged(List<RoomInfo> roomList) { }

	public void OnRoomListUpdate(List<RoomInfo> roomList) { }

	public void OnRoomPropertiesUpdate(PhotonHashtable propertiesThatChanged) { }

	private void OperationFailHandler(short returnCode, string message) { }

	[AsyncStateMachine(typeof(<QueryReflexiveInfo>d__110))]
	[DebuggerStepThrough]
	private Task<StunResult> QueryReflexiveInfo() { }

	private void Run_ReversePing(NetAddress remoteAddr) { }

	public void SendChangeMasterClient(int newCandidate) { }

	public void SendClearSnapshot() { }

	[AsyncStateMachine(typeof(<SendJoin>d__88))]
	[DebuggerStepThrough]
	internal Task SendJoin(CancellationToken externalCancellationToken = null, long uniqueId = null, int playerRefOverride = null, int playerRefCountOverride = null, byte[] encryptionKeyOverride = null) { }

	private void SendNetworkSyncMessage(NetworkProjectConfig projectConfig) { }

	private void SendReflexiveInfo(StunResult stunResult) { }

	public void SendStateSnapshot(byte[] data, int snapshotSize, int tick, uint lastId) { }

	[AsyncStateMachine(typeof(<Service_HostMigrationSnapshot>d__105))]
	[DebuggerStepThrough]
	private Task<bool> Service_HostMigrationSnapshot() { }

	[CompilerGenerated]
	internal void set_CustomSTUNServer(string value) { }

	[CompilerGenerated]
	internal void set_IsNATPunchthroughEnabled(bool value) { }

	private void SetupDummyTraffic(DummyTrafficSync dummyTrafficSyncMessage) { }

	internal void StartBackgroundCloudServices() { }

	internal void TriggerMoveSessionToNewRoom(string sessionId = null) { }

	public bool TryGetActorIdByUniqueId(long uniqueId, out int actorId) { }

	public void Update() { }

	public void UpdateInitializeArgs(NetworkRunnerInitializeArgs newArgs) { }

	internal bool UpdateRoomIsOpen(bool status) { }

	internal bool UpdateRoomIsVisible(bool status) { }

	internal bool UpdateRoomProperties(Dictionary<string, SessionProperty> customProperties) { }

	private void UpdateSessionInfo(SessionInfo sessionInfo, RoomInfo roomInfo, string region) { }

}

