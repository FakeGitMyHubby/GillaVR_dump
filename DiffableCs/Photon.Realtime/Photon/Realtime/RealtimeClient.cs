namespace Photon.Realtime;

public class RealtimeClient : IEnumerator<SortColumnDescription>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		private struct <<ConnectToRoomAsync>b__0>d : T
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder<RealtimeClient> <>t__builder; //Field offset: 0x8
			public <>c__DisplayClass1_0 <>4__this; //Field offset: 0x20
			private bool <isRandom>5__2; //Field offset: 0x28
			private bool <canCreate>5__3; //Field offset: 0x29
			private TaskAwaiter <>u__1; //Field offset: 0x30
			private TaskAwaiter<short> <>u__2; //Field offset: 0x38

			private void MoveNext() { }

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		public RealtimeClient client; //Field offset: 0x10
		public MatchmakingArguments arguments; //Field offset: 0x18
		public AsyncConfig asyncConfig; //Field offset: 0xA8
		public CancellationToken cancelToken; //Field offset: 0xB0

		public <>c__DisplayClass3_0() { }

		[AsyncStateMachine(typeof(<<ReconnectToRoomAsync>b__0>d))]
		internal Task<RealtimeClient> <ReconnectToRoomAsync>b__0() { }

	}

	private enum ClientWorkflowOption : int
	{
		Default = null,
		GetRegionsAndPing = null,
		GetRegionsOnly = null,
	}

	public const string Version = null; //Field offset: 0x0
	private const int FriendRequestListMax = null; //Field offset: 0x0
	public readonly PhotonPeer RealtimePeer; //Field offset: 0x10
	public string LogPrefix; //Field offset: 0x18
	public LogLevel LogLevel; //Field offset: 0x20
	public int LogStatsInterval; //Field offset: 0x24
	private int lastStatsLogTime; //Field offset: 0x28
	[CompilerGenerated]
	private AppSettings <AppSettings>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private ClientAppType <ClientType>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private AuthenticationValues <AuthValues>k__BackingField; //Field offset: 0x40
	public EncryptionMode EncryptionMode; //Field offset: 0x48
	public string NameServerHost; //Field offset: 0x50
	public ProtocolPorts ProtocolPorts; //Field offset: 0x58
	[CompilerGenerated]
	private string <MasterServerAddress>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private string <GameServerAddress>k__BackingField; //Field offset: 0x68
	public Func<string, ServerConnection, string> AddressRewriter; //Field offset: 0x70
	[CompilerGenerated]
	private ServerConnection <Server>k__BackingField; //Field offset: 0x78
	private ClientState state; //Field offset: 0x7C
	[CompilerGenerated]
	private ConnectionHandler <Handler>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private Action<ClientState, ClientState> StateChanged; //Field offset: 0x88
	[CompilerGenerated]
	private Action<EventData> EventReceived; //Field offset: 0x90
	[CompilerGenerated]
	private Action<bool, object> MessageReceived; //Field offset: 0x98
	[CompilerGenerated]
	private Action<OperationResponse> OpResponseReceived; //Field offset: 0xA0
	internal ConnectionCallbacksContainer ConnectionCallbackTargets; //Field offset: 0xA8
	internal MatchMakingCallbacksContainer MatchMakingCallbackTargets; //Field offset: 0xB0
	internal InRoomCallbacksContainer InRoomCallbackTargets; //Field offset: 0xB8
	internal LobbyCallbacksContainer LobbyCallbackTargets; //Field offset: 0xC0
	internal ErrorInfoCallbacksContainer ErrorInfoCallbackTargets; //Field offset: 0xC8
	[CompilerGenerated]
	private DisconnectCause <DisconnectedCause>k__BackingField; //Field offset: 0xD0
	public SystemConnectionSummary SystemConnectionSummary; //Field offset: 0xD8
	[CompilerGenerated]
	private TypedLobby <CurrentLobby>k__BackingField; //Field offset: 0xE0
	private TypedLobby targetLobbyCache; //Field offset: 0xE8
	private readonly List<TypedLobbyInfo> lobbyStatistics; //Field offset: 0xF0
	public readonly Player LocalPlayer; //Field offset: 0xF8
	[CompilerGenerated]
	private Room <CurrentRoom>k__BackingField; //Field offset: 0x100
	[CompilerGenerated]
	private int <PlayersOnMasterCount>k__BackingField; //Field offset: 0x108
	[CompilerGenerated]
	private int <PlayersInRoomsCount>k__BackingField; //Field offset: 0x10C
	[CompilerGenerated]
	private int <RoomsCount>k__BackingField; //Field offset: 0x110
	private JoinType lastJoinType; //Field offset: 0x114
	private EnterRoomArgs enterRoomArgumentsCache; //Field offset: 0x118
	private OperationResponse failedRoomEntryOperation; //Field offset: 0x120
	private string[] friendListRequested; //Field offset: 0x128
	[CompilerGenerated]
	private string <CurrentCluster>k__BackingField; //Field offset: 0x130
	[CompilerGenerated]
	private string <CurrentRegion>k__BackingField; //Field offset: 0x138
	public RegionHandler RegionHandler; //Field offset: 0x140
	private readonly Queue<CallbackTargetChange> callbackTargetChanges; //Field offset: 0x148
	private readonly HashSet<object> callbackTargets; //Field offset: 0x150
	private ClientWorkflowOption clientWorkflow; //Field offset: 0x158
	private bool workflowRegionPinging; //Field offset: 0x15C
	private bool fallbackDisconnectPending; //Field offset: 0x15D
	public EventBetter CallbackMessage; //Field offset: 0x160
	private readonly Pool<ParameterDictionary> paramDictionaryPool; //Field offset: 0x168

	public event Action<EventData> EventReceived
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public event Action<bool, object> MessageReceived
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public event Action<OperationResponse> OpResponseReceived
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public event Action<ClientState, ClientState> StateChanged
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	[Obsolete("Use RealtimeClient.AppSettings.GetAppId(this.ClientType) instead.")]
	public string AppId
	{
		 get { } //Length: 24
	}

	public AppSettings AppSettings
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[Obsolete("Use AppSettings.AppVersion instead. ConnectUsingSettings() will overwrite the AppVersion!")]
	public string AppVersion
	{
		 get { } //Length: 24
	}

	public AuthenticationValues AuthValues
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public ClientAppType ClientType
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[Obsolete("Use CurrentRegion instead.")]
	public string CloudRegion
	{
		 get { } //Length: 8
	}

	public bool CrcEnabled
	{
		 get { } //Length: 24
		 set { } //Length: 28
	}

	public string CurrentCluster
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public TypedLobby CurrentLobby
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	public string CurrentRegion
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public Room CurrentRoom
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public string CurrentServerAddress
	{
		 get { } //Length: 24
	}

	public DisconnectCause DisconnectedCause
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		protected set { } //Length: 8
	}

	public string GameServerAddress
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		protected internal set { } //Length: 8
	}

	public ConnectionHandler Handler
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public bool InLobby
	{
		 get { } //Length: 16
	}

	public bool InRoom
	{
		 get { } //Length: 36
	}

	public bool IsConnected
	{
		 get { } //Length: 20
	}

	public bool IsConnectedAndReady
	{
		 get { } //Length: 36
	}

	public bool IsFetchingFriendList
	{
		 get { } //Length: 16
	}

	[Obsolete("Use RealtimePeer")]
	public PhotonPeer LoadBalancingPeer
	{
		 get { } //Length: 8
	}

	public LogLevel LogLevelPeer
	{
		 get { } //Length: 24
		 set { } //Length: 24
	}

	public string MasterServerAddress
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public string NameServerAddress
	{
		 get { } //Length: 4
	}

	public string NickName
	{
		 get { } //Length: 24
		 set { } //Length: 16
	}

	public int PlayersInRoomsCount
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	public int PlayersOnMasterCount
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	public int RoomsCount
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	public SerializationProtocol SerializationProtocol
	{
		 get { } //Length: 24
		 set { } //Length: 24
	}

	public ServerConnection Server
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public ClientState State
	{
		 get { } //Length: 8
		 set { } //Length: 52
	}

	public string SummaryToCache
	{
		 get { } //Length: 20
	}

	private object TokenForInit
	{
		 get { } //Length: 48
	}

	public string UserId
	{
		 get { } //Length: 24
		 set { } //Length: 140
	}

	public RealtimeClient(ConnectionProtocol protocol = null) { }

	private void AbortRegionPinging() { }

	private void AbortWorkflowRegionPinging() { }

	[CompilerGenerated]
	public void add_EventReceived(Action<EventData> value) { }

	[CompilerGenerated]
	public void add_MessageReceived(Action<bool, object> value) { }

	[CompilerGenerated]
	public void add_OpResponseReceived(Action<OperationResponse> value) { }

	[CompilerGenerated]
	public void add_StateChanged(Action<ClientState, ClientState> value) { }

	public void AddCallbackTarget(object target) { }

	private bool CallAuthenticate() { }

	private void CallbackRoomEnterFailed(OperationResponse operationResponse) { }

	private bool CallConnect(ServerConnection serverType) { }

	public void ChangeLocalID(int newID) { }

	[Conditional("UNITY_WEBGL")]
	private void CheckConnectSetupWebGl() { }

	private bool CheckIfClientIsReadyToCallOperation(byte opCode) { }

	private bool CheckIfOpAllowedOnServer(byte opCode, ServerConnection serverConnection) { }

	private bool CheckIfOpCanBeSent(byte opCode, ServerConnection serverConnection, string opName) { }

	private bool ClientTypeChecks() { }

	[Conditional("SUPPORTED_UNITY")]
	private void ConfigUnitySockets() { }

	private string ConnectLog(string prefix) { }

	public virtual bool ConnectUsingSettings(AppSettings appSettings) { }

	protected internal virtual Room CreateRoom(string roomName, RoomOptions opt) { }

	public virtual void DebugReturn(LogLevel level, string message) { }

	private void DiscardRegionHandler() { }

	internal void Disconnect(DisconnectCause cause = null) { }

	public void Disconnect() { }

	internal void DisconnectFromFallbackThread() { }

	private void DisconnectToReconnect() { }

	public bool DispatchIncomingCommands() { }

	private void GameEnteredOnGameServer(OperationResponse operationResponse) { }

	public string get_AppId() { }

	[CompilerGenerated]
	public AppSettings get_AppSettings() { }

	public string get_AppVersion() { }

	[CompilerGenerated]
	public AuthenticationValues get_AuthValues() { }

	[CompilerGenerated]
	public ClientAppType get_ClientType() { }

	public string get_CloudRegion() { }

	public bool get_CrcEnabled() { }

	[CompilerGenerated]
	public string get_CurrentCluster() { }

	[CompilerGenerated]
	public TypedLobby get_CurrentLobby() { }

	[CompilerGenerated]
	public string get_CurrentRegion() { }

	[CompilerGenerated]
	public Room get_CurrentRoom() { }

	public string get_CurrentServerAddress() { }

	[CompilerGenerated]
	public DisconnectCause get_DisconnectedCause() { }

	[CompilerGenerated]
	public string get_GameServerAddress() { }

	[CompilerGenerated]
	public ConnectionHandler get_Handler() { }

	public bool get_InLobby() { }

	public bool get_InRoom() { }

	public bool get_IsConnected() { }

	public bool get_IsConnectedAndReady() { }

	public bool get_IsFetchingFriendList() { }

	public PhotonPeer get_LoadBalancingPeer() { }

	public LogLevel get_LogLevelPeer() { }

	[CompilerGenerated]
	public string get_MasterServerAddress() { }

	public string get_NameServerAddress() { }

	public string get_NickName() { }

	[CompilerGenerated]
	public int get_PlayersInRoomsCount() { }

	[CompilerGenerated]
	public int get_PlayersOnMasterCount() { }

	[CompilerGenerated]
	public int get_RoomsCount() { }

	public SerializationProtocol get_SerializationProtocol() { }

	[CompilerGenerated]
	public ServerConnection get_Server() { }

	public ClientState get_State() { }

	public string get_SummaryToCache() { }

	private object get_TokenForInit() { }

	public string get_UserId() { }

	private string GetMatchmakingHash(TypedLobby lobbyInArgs) { }

	private string GetNameServerAddress() { }

	public void GetRegions(AppSettings appSettings, bool ping = null) { }

	private void LogStats() { }

	public void OnDisconnectMessage(DisconnectMessage obj) { }

	public virtual void OnEvent(EventData photonEvent) { }

	public virtual void OnMessage(bool isRawMessage, object message) { }

	public virtual void OnOperationResponse(OperationResponse operationResponse) { }

	private void OnRegionPingCompleted(RegionHandler regionHandler) { }

	public virtual void OnStatusChanged(StatusCode statusCode) { }

	public virtual bool OpAuthenticate(string appId, string appVersion, AuthenticationValues authValues, string regionCode, bool getLobbyStatistics) { }

	public virtual bool OpAuthenticateOnce(string appId, string appVersion, AuthenticationValues authValues, string regionCode, EncryptionMode encryptionMode, ConnectionProtocol expectedProtocol) { }

	public virtual bool OpChangeGroups(byte[] groupsToRemove, byte[] groupsToAdd) { }

	public bool OpCreateMatchmakingTicket(int[] actorsToInclude) { }

	public bool OpCreateRoom(EnterRoomArgs enterRoomArgs) { }

	private bool OpCreateRoomIntern(EnterRoomArgs opArgs) { }

	public bool OpFindFriends(string[] friendsToFind, FindFriendsArgs args = null) { }

	public virtual bool OpGetGameList(TypedLobby lobby, string queryData) { }

	public virtual bool OpGetRegions() { }

	public virtual bool OpJoinLobby(TypedLobby lobby = null) { }

	public bool OpJoinOrCreateRoom(EnterRoomArgs enterRoomArgs) { }

	public bool OpJoinRandomOrCreateRoom(JoinRandomRoomArgs joinRandomRoomArgs = null, EnterRoomArgs createRoomArgs = null) { }

	public bool OpJoinRandomRoom(JoinRandomRoomArgs joinRandomRoomArgs = null) { }

	public bool OpJoinRoom(EnterRoomArgs enterRoomArgs) { }

	private bool OpJoinRoomIntern(EnterRoomArgs opArgs) { }

	public bool OpLeaveLobby() { }

	public virtual bool OpLeaveRoom(bool becomeInactive) { }

	public virtual bool OpRaiseEvent(byte eventCode, object customEventContent, RaiseEventArgs raiseEventArgs, SendOptions sendOptions) { }

	public bool OpRejoinRoom(string roomName, object ticket = null) { }

	public bool OpSetCustomPropertiesOfActor(int actorNr, PhotonHashtable propertiesToSet, PhotonHashtable expectedProperties = null) { }

	public bool OpSetCustomPropertiesOfActor(int actorNr, PhotonHashtable actorProperties) { }

	public bool OpSetCustomPropertiesOfRoom(PhotonHashtable propertiesToSet, PhotonHashtable expectedProperties = null) { }

	public bool OpSetCustomPropertiesOfRoom(PhotonHashtable gameProperties) { }

	protected internal bool OpSetPropertiesOfActor(int actorNr, PhotonHashtable actorProperties, PhotonHashtable expectedProperties = null) { }

	protected internal bool OpSetPropertiesOfRoom(PhotonHashtable gameProperties, PhotonHashtable expectedProperties = null) { }

	protected internal bool OpSetPropertyOfRoom(byte propCode, object value) { }

	protected internal bool OpSettings(bool receiveLobbyStats) { }

	private void ReadoutProperties(PhotonHashtable gameProperties, PhotonHashtable actorProperties, int targetActorNr) { }

	private PhotonHashtable ReadoutPropertiesForActorNr(PhotonHashtable actorProperties, int actorNr) { }

	public bool ReconnectAndRejoin(object ticket = null) { }

	public bool ReconnectToMaster() { }

	[CompilerGenerated]
	public void remove_EventReceived(Action<EventData> value) { }

	[CompilerGenerated]
	public void remove_MessageReceived(Action<bool, object> value) { }

	[CompilerGenerated]
	public void remove_OpResponseReceived(Action<OperationResponse> value) { }

	[CompilerGenerated]
	public void remove_StateChanged(Action<ClientState, ClientState> value) { }

	public void RemoveCallbackTarget(object target) { }

	protected internal static string ReplacePortWithAlternative(string address, ushort replacementPort) { }

	private void RoomOptionsToOpParameters(ParameterDictionary op, RoomOptions roomOptions, bool usePropertiesKey = null) { }

	public bool SendOutgoingCommands() { }

	public void Service() { }

	[CompilerGenerated]
	private void set_AppSettings(AppSettings value) { }

	[CompilerGenerated]
	public void set_AuthValues(AuthenticationValues value) { }

	[CompilerGenerated]
	public void set_ClientType(ClientAppType value) { }

	public void set_CrcEnabled(bool value) { }

	[CompilerGenerated]
	private void set_CurrentCluster(string value) { }

	[CompilerGenerated]
	internal void set_CurrentLobby(TypedLobby value) { }

	[CompilerGenerated]
	private void set_CurrentRegion(string value) { }

	[CompilerGenerated]
	public void set_CurrentRoom(Room value) { }

	[CompilerGenerated]
	protected void set_DisconnectedCause(DisconnectCause value) { }

	[CompilerGenerated]
	protected internal void set_GameServerAddress(string value) { }

	[CompilerGenerated]
	private void set_Handler(ConnectionHandler value) { }

	public void set_LogLevelPeer(LogLevel value) { }

	[CompilerGenerated]
	public void set_MasterServerAddress(string value) { }

	public void set_NickName(string value) { }

	[CompilerGenerated]
	internal void set_PlayersInRoomsCount(int value) { }

	[CompilerGenerated]
	internal void set_PlayersOnMasterCount(int value) { }

	[CompilerGenerated]
	internal void set_RoomsCount(int value) { }

	public void set_SerializationProtocol(SerializationProtocol value) { }

	[CompilerGenerated]
	private void set_Server(ServerConnection value) { }

	public void set_State(ClientState value) { }

	public void set_UserId(string value) { }

	private void SetupEncryption(Dictionary<byte, object> encryptionData) { }

	public void SimulateConnectionLoss(bool simulateTimeout) { }

	private string ToProtocolAddress(string address, int port, ConnectionProtocol protocol) { }

	private void UpdateCallbackTarget(CallbackTargetChange change, List<T> container) { }

	protected internal void UpdateCallbackTargets() { }

	private void UpdatedActorList(int[] actorsInGame) { }

}

