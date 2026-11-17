namespace Fusion;

public abstract class Simulation : T, Action<Expression>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<SimulationMessagePacketData, string> <>9__308_0; //Field offset: 0x8
		public static Func<KeyValuePair<NetworkId, NetworkObjectMeta>, string> <>9__328_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal string <Fusion.Sockets.INetPeerGroupCallbacks.OnNotifyDataDelivered>b__308_0(SimulationMessagePacketData x) { }

		internal string <LogAllObjectIds>b__328_0(KeyValuePair<NetworkId, NetworkObjectMeta> x) { }

	}

	[CompilerGenerated]
	private sealed class <get_ActivePlayers>d__149 : T, Action<Panel>, T, Action<Panel>, T
	{
		private int <>1__state; //Field offset: 0x10
		private PlayerRef <>2__current; //Field offset: 0x14
		private int <>l__initialThreadId; //Field offset: 0x18
		public Simulation <>4__this; //Field offset: 0x20
		private Enumerator<int, SimulationConnection> <>s__1; //Field offset: 0x28
		private SimulationConnection <value>5__2; //Field offset: 0x40

		private PlayerRef System.Collections.Generic.IEnumerator<Fusion.PlayerRef>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 92
		}

		[DebuggerHidden]
		public <get_ActivePlayers>d__149(int <>1__state) { }

		private void <>m__Finally1() { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<PlayerRef> System.Collections.Generic.IEnumerable<Fusion.PlayerRef>.GetEnumerator() { }

		[DebuggerHidden]
		private PlayerRef System.Collections.Generic.IEnumerator<Fusion.PlayerRef>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[Obsolete("Use NetworkRunner.AreaOfInterest instead")]
	public struct AreaOfInterest
	{
		[CompilerGenerated]
		[UnsafeValueType]
		public struct <_sceneRef>e__FixedBuffer
		{
			public uint FixedElementField; //Field offset: 0x0

		}


		[Obsolete("Use NetworkRunner.SetAreaOfInterestCellSize or NetworkRunner.AreaOfInterest.GetCellSize instead.")]
		public static int CELL_SIZE
		{
			 get { } //Length: 44
		}

		[Obsolete("Use NetworkRunner.AreaOfInterest.ClampCellCoords instead.")]
		public static ValueTuple<int, int, int> ClampCellCoords(int x, int y, int z) { }

		public static int get_CELL_SIZE() { }

		[Obsolete("Use NetworkRunner.AreaOfInterest.GetCellSize instead.")]
		public static int GetCellSize() { }

		private static NetworkRunner GetFirstRunningRunner() { }

		[Obsolete("Use NetworkRunner.AreaOfInterest.GetGridSize instead.")]
		public static ValueTuple<int, int, int> GetGridSize() { }

		[Obsolete("Use NetworkRunner.AreaOfInterest.SphereToCells instead.")]
		public static void SphereToCells(Vector3 position, float radius, HashSet<int> cells) { }

		[Obsolete("Use NetworkRunner.AreaOfInterest.ToCell instead.")]
		public static int ToCell(Vector3 position) { }

		[Obsolete("Use NetworkRunner.AreaOfInterest.ToCell instead.")]
		public static int ToCell(int x, int y, int z) { }

		[Obsolete("Use NetworkRunner.AreaOfInterest.ToCellCenter instead.")]
		public static Vector3 ToCellCenter(int index) { }

		[Obsolete("Use NetworkRunner.AreaOfInterest.ToCellCoords instead.")]
		public static ValueTuple<int, int, int> ToCellCoords(Vector3 position) { }

		[Obsolete("Use NetworkRunner.AreaOfInterest.ToCellCoords instead.")]
		public static ValueTuple<int, int, int> ToCellCoords(int index) { }

	}

	private class AreaOfInterestCell
	{
		public int Key; //Field offset: 0x10
		public AreaOfInterestList Objects; //Field offset: 0x18
		public BitSet512 Connections; //Field offset: 0x28

		public bool Empty
		{
			 get { } //Length: 108
		}

		public AreaOfInterestCell() { }

		public bool get_Empty() { }

		public void PoolInit(Simulation simulation, int cellKey) { }

		public void PoolReset(Simulation simulation) { }

	}

	[IsReadOnly]
	public struct AreaOfInterestState
	{
		private const int MAX_SHARED_RADIUS_PER_CELL_SIZE = null; //Field offset: 0x0
		internal const int CELL_SIZE_DEFAULT = null; //Field offset: 0x0
		internal const int GRID_CELL_COUNT_DEFAULT = null; //Field offset: 0x0
		internal const int MIN_CELL_SIZE = null; //Field offset: 0x0
		internal const int MAX_CELL_SIZE_SHARED = null; //Field offset: 0x0
		private readonly int _xSize; //Field offset: 0x0
		private readonly int _ySize; //Field offset: 0x4
		private readonly int _zSize; //Field offset: 0x8
		private readonly int _cellSize; //Field offset: 0xC

		public int MaxSharedRadius
		{
			 get { } //Length: 12
		}

		public AreaOfInterestState(InterestManagementConfig config) { }

		[CompilerGenerated]
		internal static int <ClampCellCoords>g__Clamp|20_0(int v, int max) { }

		public ValueTuple<int, int, int> ClampCellCoords(int x, int y, int z) { }

		public int get_MaxSharedRadius() { }

		public int GetCellSize() { }

		public ValueTuple<int, int, int> GetGridSize() { }

		public void SphereToCells(Vector3 position, float radius, HashSet<int> cells) { }

		public int ToCell(Vector3 position) { }

		public int ToCell(int x, int y, int z) { }

		public Vector3 ToCellCenter(int index) { }

		public ValueTuple<int, int, int> ToCellCoords(Vector3 position) { }

		public ValueTuple<int, int, int> ToCellCoords(int index) { }

	}

	internal class Client : Simulation
	{
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9; //Field offset: 0x0
			public static Func<NetworkRunner, bool> <>9__11_0; //Field offset: 0x8

			private static <>c() { }

			public <>c() { }

			internal bool <GetFirstRunningRunner>b__11_0(NetworkRunner runner) { }

		}

		private const int SendPacketsDespiteNoSimulationThresholdMilliseconds = null; //Field offset: 0x0
		private NetConnection* _server; //Field offset: 0x250
		private bool _stateReceived; //Field offset: 0x258
		private Timeline _history; //Field offset: 0x260
		private InterpolationParams _globalInterpolationParams; //Field offset: 0x268
		private Buffer _inputBuffer; //Field offset: 0x280
		private SimulationInput[] _inputArray; //Field offset: 0x288
		private Nullable<bool> _previousWasMC; //Field offset: 0x290
		public Tick PreviousServerTick; //Field offset: 0x292
		private Tick _rollbackTick; //Field offset: 0x296
		private readonly Stopwatch _timeSinceLastSimulation; //Field offset: 0x2A0

		public override IEnumerable<PlayerRef> ActivePlayers
		{
			[IteratorStateMachine(typeof(<get_ActivePlayers>d__22))]
			 get { } //Length: 128
		}

		public bool IsConnectedToServer
		{
			 get { } //Length: 16
		}

		public override Tick LatestServerTick
		{
			 get { } //Length: 120
		}

		public override PlayerRef LocalPlayer
		{
			 get { } //Length: 164
		}

		public double RttToServer
		{
			 get { } //Length: 24
		}

		public NetAddress ServerAddress
		{
			 get { } //Length: 48
		}

		internal NetConnection* ServerConnection
		{
			 get { } //Length: 8
		}

		internal Client(SimulationArgs args) { }

		protected override void AfterSimulation() { }

		protected override void BeforeFirstTick() { }

		protected override int BeforeSimulation() { }

		protected override void BeforeUpdate() { }

		public void Connect(NetAddress address, byte[] token = null, byte[] uniqueId = null) { }

		public void Connect(string ip, ushort port, byte[] token = null, byte[] uniqueId = null) { }

		internal override PlayerRef Connection2Player(NetConnection* c) { }

		[IteratorStateMachine(typeof(<get_ActivePlayers>d__22))]
		public override IEnumerable<PlayerRef> get_ActivePlayers() { }

		public bool get_IsConnectedToServer() { }

		public override Tick get_LatestServerTick() { }

		public override PlayerRef get_LocalPlayer() { }

		public double get_RttToServer() { }

		public NetAddress get_ServerAddress() { }

		internal NetConnection* get_ServerConnection() { }

		internal override SimulationInput GetBufferedInput(Tick tick, PlayerRef player) { }

		internal override double GetPlayerRtt(PlayerRef player) { }

		private ValueTuple<SimulationInput[], int> GetSortedInputs() { }

		protected override void NetworkConnected(NetConnection* connection) { }

		protected override void NetworkDisconnected(NetConnection* connection, NetDisconnectReason reason) { }

		protected override void NetworkReceiveDone() { }

		protected override void NoSimulation() { }

		private static string NullableToString(Nullable<T> value) { }

		internal override void OnNetworkShutdown() { }

		internal override int Player2Connection(PlayerRef player) { }

		internal override SimulationInput PollInput(Tick tick, PlayerRef player) { }

		internal override void RecvPacket(ref RecvContext rc) { }

		internal void ResetClientSimulationState() { }

		internal void ResetPredictedObjectsToLatestServerState(bool force) { }

		internal void ResetRttToServer(double rtt = null) { }

		private void RunClientSideResimulationLoop(int ticks) { }

		protected override void UpdateInterpolationParams() { }

		internal void UpdateObjectInterpolationParams(NetworkObjectMeta obj) { }

		private void UpdateObjectTimelines() { }

		private void WriteInput(ref SendContext sc) { }

		internal override void WritePackets(ref SendContext sc) { }

	}

	internal class ExceptionLimits
	{
		public readonly LogTracker ReadObjectUpdatesPerPlayer; //Field offset: 0x10
		public readonly LogTracker ReadObjectDestroysOfInternalObjects; //Field offset: 0x18
		public readonly LogTracker AllocateObjects; //Field offset: 0x20
		public readonly LogTracker ReadMessagesFromBuffer; //Field offset: 0x28
		public readonly LogTracker PluginVersionWrite; //Field offset: 0x30
		public readonly LogTracker PluginAuthorityData; //Field offset: 0x38

		public ExceptionLimits() { }

		public void ResetAllTrackers() { }

		public void ResetTrackers(int dynamicUniqueId) { }

	}

	internal class History
	{
		private List _entryList; //Field offset: 0x10

		public SimulationHistoryEntry Latest
		{
			 get { } //Length: 24
		}

		public SimulationHistoryEntry Oldest
		{
			 get { } //Length: 24
		}

		public History(int capacity) { }

		public SimulationHistoryEntry Add(Tick tick, double time) { }

		public SimulationHistoryEntry get_Latest() { }

		public SimulationHistoryEntry get_Oldest() { }

	}

	internal interface ICallbacks
	{

		public bool CanReceivePlayerJoinLeaveCallbacks
		{
			 get { } //Length: 0
		}

		public bool IsSharedModeMasterClient
		{
			 get { } //Length: 0
		}

		public PlayerRef LocalPlayerRef
		{
			 get { } //Length: 0
		}

		public bool get_CanReceivePlayerJoinLeaveCallbacks() { }

		public bool get_IsSharedModeMasterClient() { }

		public PlayerRef get_LocalPlayerRef() { }

		public void ObjectEnterAOI(PlayerRef player, NetworkId id) { }

		public void ObjectExitAOI(PlayerRef player, NetworkId id) { }

		public void ObjectInputAuthorityChanged(NetworkId id, bool gained) { }

		public void ObjectIsSimulatedChanged(NetworkId id, bool simulated) { }

		public void ObjectStateAuthorityChanged(NetworkId id, bool gained) { }

		public void OnAfterAllTicks(bool resimulation, int tickCount) { }

		public void OnAfterClientSidePredictionReset() { }

		public void OnAfterSimulation() { }

		public void OnAfterTick(bool resimulation) { }

		public void OnBeforeAllTicks(bool resimulation, int tickCount) { }

		public void OnBeforeClientSidePredictionReset() { }

		public void OnBeforeCopyPreviousState() { }

		public void OnBeforeSimulation(int forwardTickCount) { }

		public void OnBeforeTick(bool resimulation) { }

		public void OnClientStart() { }

		public void OnConnectedToServer() { }

		public void OnConnectionFailed(NetAddress remoteAddress, NetConnectFailedReason reason) { }

		public OnConnectionRequestReply OnConnectionRequest(NetAddress remoteAddress, byte[] token) { }

		public void OnDisconnectedFromServer(NetDisconnectReason reason) { }

		public void OnInput(SimulationInput input) { }

		public void OnInputMissing(SimulationInput input) { }

		public void OnInternalConnectionAttempt(int attempt, int totalConnectionAttempts, out bool shouldChange, out NetAddress newAddress) { }

		public void OnObjectChanged(in NetworkObjectChange change) { }

		public void OnObjectWrite(in NetworkObjectChange change) { }

		public void OnRejoinRequest(string sessionId) { }

		public void OnReliableData(PlayerRef player, ReliableKey key, bool local, ReadOnlySpan<byte> dataArray) { }

		public void OnReliableDataProgress(PlayerRef player, ReliableKey key, float progress) { }

		public RemoteObjectCreateResult OnRemoteCreate(PlayerRef player, in NetworkObjectHeader header) { }

		public bool OnRemoteDestroy(PlayerRef player, NetworkId id) { }

		public void OnServerStart() { }

		public bool OnStateAuthorityRequested(PlayerRef player, NetworkObjectMeta meta, bool acquire) { }

		public void OnTick() { }

		public void PlayerJoined(PlayerRef player) { }

		public void PlayerLeft(PlayerRef player) { }

		public void UpdateRemotePrefabs() { }

	}

	internal enum ObjectChangeType : int
	{
		Created = null,
		Updated = null,
		Destroyed = null,
	}

	internal struct PlayerRefMapping
	{
		public int ActorId; //Field offset: 0x0
		public PlayerRef PlayerRef; //Field offset: 0x4

	}

	internal struct PlayerSimulationData
	{
		public PlayerRef Player; //Field offset: 0x0
		public NetworkId Object; //Field offset: 0x4
		public int Actor; //Field offset: 0x8

	}

	private enum ReadObjectUpdateWordsResult : int
	{
		Success = null,
		NoMoreData = null,
		Error = null,
	}

	[IsByRefLike]
	[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
	internal struct RecvContext
	{
		public Simulation Simulation; //Field offset: 0x0
		public ReadBuffer Read; //Field offset: 0x8
		public SimulationConnection Connection; //Field offset: 0x10
		public PlayerRef Player; //Field offset: 0x18
		public Tick Tick; //Field offset: 0x1C
		public int MessageBytes; //Field offset: 0x20

		public RecvContext(Simulation simulation) { }

		public void Done() { }

		public void Init(SimulationConnection connection, ReadBuffer read) { }

		[IsReadOnly]
		public bool IsValidSenderForStateAuthority(PlayerRef stateAuthority) { }

	}

	[IsByRefLike]
	[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
	internal struct SendContext : Action<Block>
	{
		public readonly Simulation Simulation; //Field offset: 0x0
		public readonly WriteBuffer Write; //Field offset: 0x8
		private SimulationPacketEnvelope _envelope; //Field offset: 0x10
		public Tick Tick; //Field offset: 0x18
		public int MessageBytes; //Field offset: 0x1C
		public PlayerRef Player; //Field offset: 0x20
		public SimulationConnection Connection; //Field offset: 0x28

		public SendContext(Simulation simulation, WriteBuffer write) { }

		public void Dispose() { }

		public void Init(SimulationConnection connection, Tick tick) { }

		public void Send(bool reliable) { }

		public void TrackMessage(SimulationMessagePacketData entry) { }

		public void TrackObject(NetworkId id, Tick tickSent, NetworkObjectPacketFlags flags) { }

	}

	internal class Server : Simulation
	{
		private const int HostMigrationBufferSize = null; //Field offset: 0x0
		private const int HostMigrationMaxTransferBufferSize = null; //Field offset: 0x0
		private Buffer _inputBuffer; //Field offset: 0x250
		private SimulationInput _inputReadTarget; //Field offset: 0x258
		[CompilerGenerated]
		[DebuggerBrowsable(0)]
		private readonly Dictionary<NetworkId, NetworkObjectHeaderSnapshot> <NetworkObjectMap>k__BackingField; //Field offset: 0x260
		private NetBitBuffer* _hostMigrationWriteBuffer; //Field offset: 0x268

		public override Tick LatestServerTick
		{
			 get { } //Length: 8
		}

		public override PlayerRef LocalPlayer
		{
			 get { } //Length: 236
		}

		private Dictionary<NetworkId, NetworkObjectHeaderSnapshot> NetworkObjectMap
		{
			[CompilerGenerated]
			 get { } //Length: 8
		}

		internal Server(SimulationArgs args) { }

		protected override void AfterSimulation() { }

		protected override void BeforeFirstTick() { }

		protected override int BeforeSimulation() { }

		protected override void BeforeUpdate() { }

		internal void ClearHostMigrationData() { }

		private SimulationRuntimeConfig CreateRuntimeConfiguration() { }

		internal void Disconnect(PlayerRef player, byte[] token) { }

		internal void Disconnect(NetAddress address) { }

		internal void DisposeHostMigration() { }

		public override Tick get_LatestServerTick() { }

		public override PlayerRef get_LocalPlayer() { }

		[CompilerGenerated]
		private Dictionary<NetworkId, NetworkObjectHeaderSnapshot> get_NetworkObjectMap() { }

		internal override SimulationInput GetBufferedInput(Tick tick, PlayerRef player) { }

		internal override double GetPlayerRtt(PlayerRef player) { }

		internal ValueTuple<Dictionary<NetworkId, NetworkObjectHeaderPtr>, Dictionary<NetworkId, List<NetworkId>>> GetResumeObjectHeader() { }

		protected override void NetworkConnected(NetConnection* connection) { }

		protected override void NetworkDisconnected(NetConnection* connection, NetDisconnectReason reason) { }

		internal override SimulationInput PollInput(Tick tick, PlayerRef player) { }

		internal static bool ProcessHostMigrationData(byte[] data, Dictionary<NetworkId, NetworkObjectHeaderSnapshot> networkObjectMap, Allocator allocator = null) { }

		private void ReadHostMigrationData(byte[] data) { }

		private void ReadInput(ref RecvContext rc) { }

		private void ReadStateTick(ref RecvContext rc) { }

		internal override void RecvPacket(ref RecvContext rc) { }

		internal void RequestRejoin(PlayerRef player, string sessionID) { }

		internal void SpawnRuntimeConfiguration() { }

		protected override void UpdateInterpolationParams() { }

		internal int WriteHostMigrationData(ref byte[] target, int targetBytes) { }

		internal override void WritePackets(ref SendContext sc) { }

	}

	private struct SimulationMessageResult : Action<WriteEventsResponse>, T
	{
		public PooledList<SimulationConnection> TargetConnections; //Field offset: 0x0
		private readonly SimulationMessageResultCode _resultCode; //Field offset: 0x20
		private readonly Simulation _simulation; //Field offset: 0x28

		public bool IsForward
		{
			 get { } //Length: 16
		}

		public bool IsRetry
		{
			 get { } //Length: 16
		}

		public SimulationMessageResult(SimulationMessageResultCode result, Simulation simulation, PooledList<SimulationConnection> targetConnections) { }

		public void Dispose() { }

		[CompilerGenerated]
		[IsReadOnly]
		public override bool Equals(object obj) { }

		[CompilerGenerated]
		[IsReadOnly]
		public bool Equals(SimulationMessageResult other) { }

		public bool get_IsForward() { }

		public bool get_IsRetry() { }

		[CompilerGenerated]
		[IsReadOnly]
		public override int GetHashCode() { }

		[CompilerGenerated]
		public static bool op_Equality(SimulationMessageResult left, SimulationMessageResult right) { }

		[CompilerGenerated]
		public static bool op_Inequality(SimulationMessageResult left, SimulationMessageResult right) { }

		[CompilerGenerated]
		private bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		public override string ToString() { }

	}

	private enum SimulationMessageResultCode : int
	{
		Handled = null,
		Forward = null,
		Retry = null,
		InvalidTargetPlayer = null,
		InvalidTargetObject = null,
		InsufficientSourceAuthority = null,
		InsufficientTargetAuthority = null,
		InstanceDoesNotExist = null,
		InstanceTypeInvalid = null,
		LocalInvokeThrewException = null,
		TargetObjectNotInPlayerInterest = null,
		InvalidTargetBehaviour = null,
		InvalidRpcKey = null,
	}

	internal class StateReplicator
	{
		[CompilerGenerated]
		private sealed class <get_ActivePlayers>d__22 : T, Action<ValidateEntityTokenResponse>, T, Action<ValidateWindowsReceiptResult>, T
		{
			private int <>1__state; //Field offset: 0x10
			private PlayerRef <>2__current; //Field offset: 0x14
			private int <>l__initialThreadId; //Field offset: 0x18
			public Client <>4__this; //Field offset: 0x20
			private Enumerator<PlayerRef> <>s__1; //Field offset: 0x28
			private PlayerRef <player>5__2; //Field offset: 0x40

			private PlayerRef System.Collections.Generic.IEnumerator<Fusion.PlayerRef>.Current
			{
				[DebuggerHidden]
				 get { } //Length: 8
			}

			private object System.Collections.IEnumerator.Current
			{
				[DebuggerHidden]
				 get { } //Length: 92
			}

			[DebuggerHidden]
			public <get_ActivePlayers>d__22(int <>1__state) { }

			private void <>m__Finally1() { }

			private bool MoveNext() { }

			[DebuggerHidden]
			private IEnumerator<PlayerRef> System.Collections.Generic.IEnumerable<Fusion.PlayerRef>.GetEnumerator() { }

			[DebuggerHidden]
			private PlayerRef System.Collections.Generic.IEnumerator<Fusion.PlayerRef>.get_Current() { }

			[DebuggerHidden]
			private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

			[DebuggerHidden]
			private object System.Collections.IEnumerator.get_Current() { }

			[DebuggerHidden]
			private void System.Collections.IEnumerator.Reset() { }

			[DebuggerHidden]
			private void System.IDisposable.Dispose() { }

		}

		internal const int DATA_BLOCK_SIZE = null; //Field offset: 0x0
		internal const int OFFSET_BLOCK_SIZE = null; //Field offset: 0x0
		protected const int HEADER_BLOCK_SIZE = null; //Field offset: 0x0
		protected const int GLOBAL_BLOCK_SIZE = null; //Field offset: 0x0
		private const int POSITION_ACCURACY = null; //Field offset: 0x0
		private readonly Simulation _simulation; //Field offset: 0x10
		private readonly List<AreaOfInterestList> _aoiQuery; //Field offset: 0x18
		private readonly bool _notUsingAreaOfInterest; //Field offset: 0x20
		private readonly DataConsistency _dataConsistency; //Field offset: 0x24
		private WordList _words; //Field offset: 0x28

		private ExceptionLimits Trackers
		{
			 get { } //Length: 24
		}

		public StateReplicator(Simulation simulation) { }

		private bool CheckSendPriority(ref SendContext sc, NetworkObjectMeta meta, NetworkObjectConnectionData data) { }

		private NetworkObjectMeta CreateFromIncomingHeader(ref RecvContext rc, in NetworkObjectHeader header) { }

		private ExceptionLimits get_Trackers() { }

		private Tick GetSnapshotTick(ref RecvContext rc, NetworkObjectMeta meta) { }

		private ChangeTick GetWriteBaseTick(NetworkObjectConnectionData data) { }

		internal bool HasObjectInterest(SimulationConnection sc, NetworkObjectMeta meta) { }

		private bool HasWriteAuthority(NetworkObjectMeta meta) { }

		private bool HasWriteAuthorityFast(NetworkObjectMeta meta, Topologies topology, PlayerRef localPlayer, bool isServer) { }

		public static string LogPrefix(Simulation simulation, NetworkId id) { }

		private string LogPrefix(NetworkObjectMeta meta) { }

		private void NotifyObjectWritten(ref SendContext sc, NetworkObjectMeta meta) { }

		public void OnObjectSpawnedLocal(NetworkId id) { }

		public void OnPacketDelivered(NetConnection* c, Tick tick, ReadOnlySpan<NetworkObjectPacketData> objects) { }

		public void OnPacketLost(NetConnection* c, Tick tick, ReadOnlySpan<NetworkObjectPacketData> objects) { }

		private void ReadObjectDestroys(ref RecvContext rc) { }

		private void ReadObjectUpdate_ApplyData(ref RecvContext rc, NetworkObjectMeta meta, bool created, uint pluginVersion) { }

		private void ReadObjectUpdate_ApplyStateAuthDataOverride(ref RecvContext rc, NetworkObjectMeta meta) { }

		private ReadObjectUpdateWordsResult ReadObjectUpdate_GetWords(ref RecvContext rc, out NetworkId id, out uint pluginVersion) { }

		private NetworkObjectMeta ReadObjectUpdate_TryCreateNew(ref RecvContext rc, NetworkId id) { }

		public void RecvPacket(ref RecvContext rc) { }

		private bool ScanObjectForChanges(NetworkObjectMeta meta) { }

		public void SendPacket(ref SendContext sc) { }

		internal void UpdateChangedStructSet() { }

		private bool WriteObject(ref SendContext sc, NetworkObjectMeta meta, NetworkObjectConnectionData data) { }

		private bool WriteObject_WriteData(ref SendContext sc, NetworkObjectMeta meta, NetworkObjectConnectionData data, ChangeTick baseTick) { }

		private void WriteObjectDestroys(ref SendContext sc) { }

		private void WriteStructs(ref SendContext sc) { }

		private void WriteUsingAllObjects(ref SendContext sc) { }

		private void WriteUsingAreaOfInterest(ref SendContext sc) { }

		private void WriteWord(WriteBuffer writer, Span<int> ptr, ref int w, ref int p) { }

	}

	internal struct TimeFeedback
	{
		public const double SUSPEND_THRESHOLD = null; //Field offset: 0x0
		private const int ACCURACY = null; //Field offset: 0x0
		public float OffsetAvg; //Field offset: 0x0
		public float OffsetDev; //Field offset: 0x4
		public float RecvDeltaAvg; //Field offset: 0x8
		public float RecvDeltaDev; //Field offset: 0xC

		public TimeFeedback(SimulationConnection sc) { }

		public TimeFeedback(double offsetAvg, double offsetDev, double recvDeltaAvg, double recvDeltaDev) { }

		public void Read(ReadBuffer read) { }

		public void Write(WriteBuffer write) { }

	}

	private const int SendReliableFragmentThreshold = null; //Field offset: 0x0
	private Dictionary<int, AreaOfInterestCell> _aoiCells; //Field offset: 0x10
	private Dictionary<int, HashSet<int>> _aoiConnections; //Field offset: 0x18
	internal AreaOfInterestState AreaOfInterestInstance; //Field offset: 0x20
	private ulong _interpolateSequence; //Field offset: 0x30
	private bool _isShutdown; //Field offset: 0x38
	private bool _isWaitingForShutdown; //Field offset: 0x39
	internal NetworkRunner Runner; //Field offset: 0x40
	private ICallbacks _callbacks; //Field offset: 0x48
	private Tick _tick; //Field offset: 0x50
	private Tick _inputTick; //Field offset: 0x54
	private SimulationModes _mode; //Field offset: 0x58
	private SimulationStages _stage; //Field offset: 0x5C
	private SimulationConfig _config; //Field offset: 0x60
	private NetworkProjectConfig _projectConfig; //Field offset: 0x68
	internal ITimeProvider _time; //Field offset: 0x70
	private Tick _interpTo; //Field offset: 0x78
	private Tick _interpFrom; //Field offset: 0x7C
	private float _remoteAlpha; //Field offset: 0x80
	private float _localAlpha; //Field offset: 0x84
	private Tick _interpToPrev; //Field offset: 0x88
	private Tick _interpFromPrev; //Field offset: 0x8C
	private float _remoteAlphaPrev; //Field offset: 0x90
	private float _localAlphaPrev; //Field offset: 0x94
	private SimulationInput _inputRoot; //Field offset: 0x98
	private SimulationInputCollection _inputCollection; //Field offset: 0xA0
	private StateReplicator _stateReplicator; //Field offset: 0xA8
	internal Dictionary<int, SimulationConnection> _connections; //Field offset: 0xB0
	internal Dictionary<PlayerRef, SimulationConnection> _playersConnections; //Field offset: 0xB8
	private HashSet<PlayerRef> _players; //Field offset: 0xC0
	private double _updateTime; //Field offset: 0xC8
	private bool _isResume; //Field offset: 0xD0
	private Tick _sendTick; //Field offset: 0xD1
	private bool _isLastTick; //Field offset: 0xD5
	private bool _isFirstTick; //Field offset: 0xD6
	private bool _isResimulation; //Field offset: 0xD7
	private bool _isInTick; //Field offset: 0xD8
	private bool _isInitialLocalTick; //Field offset: 0xD9
	private int _continuousFragmentLoss; //Field offset: 0xDC
	private Nullable<bool> _isPaused; //Field offset: 0xE0
	internal FusionStatisticsManager _fusionStatsManager; //Field offset: 0xE8
	private Dictionary<Tick, double> _tickUpdateTimes; //Field offset: 0xF0
	private Queue<ValueTuple<PlayerRef, bool>> _invokeJoinedLeaveQueue; //Field offset: 0xF8
	private HashSet<NetworkId> _globalInterestObjects; //Field offset: 0x100
	private Dictionary<ulong, PlayerRefMapping> _uniqueIdPlayerRefMapping; //Field offset: 0x108
	private WriteBuffer _writer; //Field offset: 0x110
	internal readonly ExceptionLimits ExceptionLimitTrackers; //Field offset: 0x118
	[NativeInteger]
	private readonly Dictionary<nuint, SimulationPacketEnvelope> _simulationPacketDictionary; //Field offset: 0x120
	private uint _nextSimulationPacketId; //Field offset: 0x128
	internal INetSocket _netSocket; //Field offset: 0x130
	internal NetPeer* _netPeer; //Field offset: 0x138
	private NetPeerGroup* _netPeerGroup; //Field offset: 0x140
	private Random _netPeerRng; //Field offset: 0x148
	private List<nint> _deliverListCache; //Field offset: 0x150
	private ReadBuffer _readBuffer; //Field offset: 0x158
	private uint _idCounter; //Field offset: 0x160
	private Dictionary<NetworkId, NetworkObjectMeta> _metaLookup; //Field offset: 0x168
	private Dictionary<PlayerRef, NetworkId> _playerDataLookup; //Field offset: 0x170
	private Dictionary<PlayerRef, NetworkId> _playerLeftTempObjectCache; //Field offset: 0x178
	private HashSet<NetworkId> _structs; //Field offset: 0x180
	private int _structsVersion; //Field offset: 0x188
	private Allocator _allocator; //Field offset: 0x190
	private Allocator _allocatorObjects; //Field offset: 0x198
	private readonly ObjectPool<SimulationMessage> _poolSimulationMessage; //Field offset: 0x1A0
	private readonly ObjectPool<SimulationPacketEnvelope> _poolSimulationPacketEnvelope; //Field offset: 0x1A8
	private readonly ObjectPool<NetworkObjectMeta> _poolNetworkObjectMeta; //Field offset: 0x1B0
	private readonly ObjectPool<NetworkObjectHeaderSnapshot> _poolNetworkObjectHeaderSnapshot; //Field offset: 0x1B8
	private readonly ObjectPool<AreaOfInterestCell> _poolAreaOfInterestCell; //Field offset: 0x1C0
	private readonly ObjectPool<SimulationInput> _poolSimulationInput; //Field offset: 0x1C8
	private readonly ArrayPool<byte> _poolByte; //Field offset: 0x1D0
	private int _poolByteCount; //Field offset: 0x1D8
	private readonly ArrayPool<NetworkObjectPacketData> _poolNetworkObjectPacketData; //Field offset: 0x1E0
	private int _poolNetworkObjectPacketDataCount; //Field offset: 0x1E8
	private readonly ArrayPool<SimulationMessagePacketData> _poolSimulationMessagePacketData; //Field offset: 0x1F0
	private int _poolSimulationMessagePacketDataCount; //Field offset: 0x1F8
	private readonly ArrayPool<SimulationConnection> _poolSimulationConnection; //Field offset: 0x200
	private int _poolSimulationConnectionCount; //Field offset: 0x208
	private int _allocatedObjectDataBytes; //Field offset: 0x20C
	private int _allocatedObjectChangesBytes; //Field offset: 0x210
	private int _allocatedObjectSnapshotBytes; //Field offset: 0x214
	private int _allocatedInputDataBytes; //Field offset: 0x218
	private Queue<SimulationMessagePacketData> _pendingMessages; //Field offset: 0x220
	private byte[] _largeRpcWriteBuffer; //Field offset: 0x228
	private readonly Dictionary<NetworkObjectTypeId, NetworkObjectMeta> _metaSceneLookup; //Field offset: 0x230
	private MigrationList _metaMigration; //Field offset: 0x238
	private readonly Queue<NetworkId> _metaMigrationRemoved; //Field offset: 0x248

	public virtual IEnumerable<PlayerRef> ActivePlayers
	{
		[IteratorStateMachine(typeof(<get_ActivePlayers>d__149))]
		 get { } //Length: 116
	}

	internal ICallbacks Callbacks
	{
		 get { } //Length: 8
	}

	public SimulationConfig Config
	{
		 get { } //Length: 8
	}

	internal IEnumerable<SimulationConnection> Connections
	{
		[IteratorStateMachine(typeof(<get_Connections>d__165))]
		 get { } //Length: 116
	}

	public float DeltaTime
	{
		 get { } //Length: 176
	}

	private List<nint> Fusion.Sockets.INetPeerGroupCallbacks.DeliverList
	{
		 get { } //Length: 132
	}

	private ReadBuffer Fusion.Sockets.INetPeerGroupCallbacks.ReadBuffer
	{
		 get { } //Length: 8
	}

	internal bool HasRuntimeConfig
	{
		 get { } //Length: 120
	}

	internal uint IdCounter
	{
		 get { } //Length: 8
	}

	public int InputCount
	{
		 get { } //Length: 24
	}

	public Tick InputTick
	{
		 get { } //Length: 8
	}

	internal double InputTime
	{
		 get { } //Length: 164
	}

	internal ulong InterpolateSequence
	{
		 get { } //Length: 8
	}

	public bool IsClient
	{
		 get { } //Length: 120
	}

	public bool IsFirstTick
	{
		 get { } //Length: 8
	}

	public bool IsForward
	{
		 get { } //Length: 16
	}

	private bool IsForwardingUnregisteredRpcsEnabled
	{
		 get { } //Length: 8
	}

	internal bool IsInTick
	{
		 get { } //Length: 8
	}

	public bool IsLastTick
	{
		 get { } //Length: 8
	}

	public bool IsLocalPlayerFirstExecution
	{
		 get { } //Length: 16
	}

	public bool IsMasterClient
	{
		 get { } //Length: 164
	}

	internal bool IsPaused
	{
		 get { } //Length: 108
	}

	public bool IsPlayer
	{
		 get { } //Length: 20
	}

	public bool IsResimulation
	{
		 get { } //Length: 8
	}

	internal bool IsResume
	{
		 get { } //Length: 8
	}

	public bool IsRunning
	{
		 get { } //Length: 16
	}

	public bool IsServer
	{
		 get { } //Length: 120
	}

	public bool IsShutdown
	{
		 get { } //Length: 8
	}

	public bool IsSinglePlayer
	{
		 get { } //Length: 52
	}

	internal bool IsWaitingForTheInitialTick
	{
		 get { } //Length: 8
	}

	public abstract Tick LatestServerTick
	{
		 get { } //Length: 0
	}

	public double LatestServerTime
	{
		 get { } //Length: 88
	}

	public NetAddress LocalAddress
	{
		 get { } //Length: 24
	}

	public float LocalAlpha
	{
		 get { } //Length: 8
	}

	public abstract PlayerRef LocalPlayer
	{
		 get { } //Length: 0
	}

	internal double LocalTime
	{
		 get { } //Length: 172
	}

	internal int MetaMigrationCount
	{
		 get { } //Length: 8
	}

	public SimulationModes Mode
	{
		 get { } //Length: 8
	}

	public NetConfig* NetConfigPointer
	{
		 get { } //Length: 12
	}

	public int ObjectCount
	{
		 get { } //Length: 80
	}

	public Dictionary<NetworkId, NetworkObjectMeta> Objects
	{
		 get { } //Length: 8
	}

	public NetworkProjectConfig ProjectConfig
	{
		 get { } //Length: 8
	}

	internal int ReliableDataSendRate
	{
		 get { } //Length: 44
		 set { } //Length: 644
	}

	public float RemoteAlpha
	{
		 get { } //Length: 8
	}

	public Tick RemoteTick
	{
		 get { } //Length: 8
	}

	public Tick RemoteTickPrevious
	{
		 get { } //Length: 8
	}

	internal double RemoteTime
	{
		 get { } //Length: 172
	}

	internal StateReplicator Replicator
	{
		 get { } //Length: 8
	}

	internal SimulationRuntimeConfig RuntimeConfig
	{
		 get { } //Length: 36
	}

	internal SimulationRuntimeConfig RuntimeConfigRef
	{
		 get { } //Length: 224
	}

	public double SendDelta
	{
		 get { } //Length: 172
	}

	public int SendRate
	{
		 get { } //Length: 152
	}

	public SimulationStages Stage
	{
		 get { } //Length: 8
	}

	public Tick Tick
	{
		 get { } //Length: 8
	}

	public double TickDeltaDouble
	{
		 get { } //Length: 44
	}

	public float TickDeltaFloat
	{
		 get { } //Length: 48
	}

	public Tick TickPrevious
	{
		 get { } //Length: 224
	}

	public int TickRate
	{
		 get { } //Length: 20
	}

	public int TickStride
	{
		 get { } //Length: 156
	}

	public double Time
	{
		 get { } //Length: 56
	}

	public Topologies Topology
	{
		 get { } //Length: 24
	}

	internal Simulation(SimulationArgs args) { }

	[CompilerGenerated]
	private SimulationMessageResult <HandleMessage>g__Error|397_3(SimulationMessageResultCode value) { }

	[CompilerGenerated]
	private SimulationMessageResult <HandleMessage>g__Forward|397_2(NetworkObjectMeta obj, int forwardAuthorityMask) { }

	[CompilerGenerated]
	private SimulationMessageResult <HandleMessage>g__ForwardToTarget|397_1(SimulationConnection connection) { }

	[CompilerGenerated]
	internal static SimulationMessageResult <HandleMessage>g__Handled|397_0() { }

	[CompilerGenerated]
	private SimulationMessageResult <HandleMessage>g__Retry|397_4() { }

	[CompilerGenerated]
	private Nullable<Vector3> <UpdateAreaOfInterest>g__ResolveCellPosition|245_0(NetworkObjectMeta m) { }

	private AreaOfInterestCell AcquireAreaOfInterestCell(int cellKey) { }

	internal PooledList<byte> AcquireByteList(int capacity) { }

	internal NetworkObjectHeaderSnapshot AcquireNetworkObjectHeaderSnapshot(int wordCount) { }

	private NetworkObjectMeta AcquireNetworkObjectMeta(in NetworkObjectHeader header) { }

	internal PooledList<NetworkObjectPacketData> AcquireNetworkObjectPacketDataList(int capacity) { }

	internal PooledList<SimulationConnection> AcquireSimulationConnectionList(int capacity) { }

	private SimulationInput AcquireSimulationInput(SimulationConfig config) { }

	internal SimulationMessage AcquireSimulationMessage(in SimulationMessageHeader header) { }

	internal PooledList<SimulationMessagePacketData> AcquireSimulationMessagePacketDataList(int capacity) { }

	internal SimulationPacketEnvelope AcquireSimulationPacketEnvelope(Tick tick) { }

	internal void AddReference(SimulationMessage obj) { }

	internal void AddReference(SimulationPacketEnvelope obj) { }

	internal void AddToGlobalObjectInterest(NetworkObjectMeta meta) { }

	protected virtual void AfterSimulation() { }

	protected virtual void AfterUpdate() { }

	internal NetworkObjectMeta AllocateObject(in NetworkObjectHeader header) { }

	internal NetworkObjectMeta AllocateObject(NetworkId id, int wordCount, NetworkObjectTypeId type = null, int behaviourCount = null, NetworkId nestingRoot = null, NetworkObjectNestingKey nestingKey = null, NetworkObjectHeaderFlags flags = null) { }

	internal NetworkObjectMeta AllocateStruct(NetworkId id, int words, Nullable<NetworkObjectTypeId> objectTypeId = null) { }

	internal T AllocateStruct(NetworkId id, int extraWords = null, Nullable<NetworkObjectTypeId> objectTypeId = null) { }

	private AreaOfInterestCell AOI_GetCell(int cellKey, bool create) { }

	internal bool AOI_Query(SimulationConnection sc, List<AreaOfInterestList> result, bool clearResult) { }

	private void AOI_ReleaseCell(AreaOfInterestCell cell) { }

	internal void AOI_RemoveConnection(SimulationConnection sc) { }

	internal void AOI_RemoveFromAreaOfInterest(NetworkObjectMeta meta, bool invokeExit = null) { }

	internal void AOI_UpdateAreaOfInterest(NetworkObjectMeta meta, int newCellKey) { }

	internal void AOI_UpdateAreaOfInterest(SimulationConnection sc) { }

	internal bool BatchRequestStateAuthority(List<NetworkId> ids, bool wants) { }

	protected virtual void BeforeFirstTick() { }

	protected virtual int BeforeSimulation() { }

	protected virtual void BeforeUpdate() { }

	private int CalculateForwardTicks() { }

	private int CalculateInputTicks() { }

	private void CalculateUpdateTime() { }

	private static bool CanQueueSimulationPacket(PlayerRef player, Connection* connection) { }

	internal bool CanRequestStateAuthorityChange(PlayerRef source, NetworkId id, bool wants, bool allowRedundant) { }

	internal PlayerRef Connection2Player(SimulationConnection c) { }

	internal virtual PlayerRef Connection2Player(NetConnection* c) { }

	internal void CreateInternalStateObjects() { }

	private void DeletePlayerSimulationDataOnDisconnect(PlayerRef player) { }

	private void DeliverMessages(int tick) { }

	internal void DestroyStateObject(NetworkId id) { }

	internal void Dispose() { }

	private void DrainPendingMessages() { }

	[Conditional("DEBUG")]
	internal void DumpObject(NetworkId id, StringBuilder sb) { }

	internal string DumpObject(NetworkObjectMeta meta) { }

	internal string DumpObject(NetworkId id) { }

	[Conditional("DEBUG")]
	internal void DumpObject(NetworkObjectMeta meta, StringBuilder sb) { }

	internal void EnterAreaOfInterest(SimulationConnection connection, NetworkId id) { }

	internal void EnterAreaOfInterest(int connection, NetworkId id) { }

	internal void ExitAreaOfInterest(SimulationConnection connection, NetworkId id) { }

	internal void ExitAreaOfInterest(int connection, NetworkId id) { }

	private Object Fusion.ILogSource.GetUnityObject() { }

	private List<nint> Fusion.Sockets.INetPeerGroupCallbacks.get_DeliverList() { }

	private ReadBuffer Fusion.Sockets.INetPeerGroupCallbacks.get_ReadBuffer() { }

	private void Fusion.Sockets.INetPeerGroupCallbacks.OnConnected(NetConnection* connection) { }

	private void Fusion.Sockets.INetPeerGroupCallbacks.OnConnectionAttempt(NetConnection* connection, int attempt, int totalConnectionAttempts) { }

	private void Fusion.Sockets.INetPeerGroupCallbacks.OnConnectionFailed(NetAddress address, NetConnectFailedReason reason) { }

	private OnConnectionRequestReply Fusion.Sockets.INetPeerGroupCallbacks.OnConnectionRequest(NetAddress remoteAddress, byte[] token, byte[] uniqueid) { }

	private void Fusion.Sockets.INetPeerGroupCallbacks.OnDisconnected(NetConnection* connection, NetDisconnectReason reason) { }

	private bool Fusion.Sockets.INetPeerGroupCallbacks.OnNotifyData(NetConnection* c, ReadBuffer read) { }

	private void Fusion.Sockets.INetPeerGroupCallbacks.OnNotifyDataDelivered(NetConnection* connection, in NetNotifyDataInfo info) { }

	private void Fusion.Sockets.INetPeerGroupCallbacks.OnNotifyDataLost(NetConnection* connection, in NetNotifyDataInfo info) { }

	private void Fusion.Sockets.INetPeerGroupCallbacks.OnRejoinRequest(string sessionId) { }

	private void Fusion.Sockets.INetPeerGroupCallbacks.OnReliableData(NetConnection* connection, ReadOnlySpan<byte> data) { }

	private void Fusion.Sockets.INetPeerGroupCallbacks.OnReliableDataProgress(NetConnection* connection, ReadOnlySpan<byte> data, int fragmentNum, int fragmentCount) { }

	private void Fusion.Sockets.INetPeerGroupCallbacks.OnUnconnectedData(NetBitBuffer* buffer) { }

	private void Fusion.Sockets.INetPeerGroupCallbacks.OnUnreliableData(NetConnection* connection, NetBitBuffer* buffer) { }

	[IteratorStateMachine(typeof(<get_ActivePlayers>d__149))]
	public virtual IEnumerable<PlayerRef> get_ActivePlayers() { }

	internal ICallbacks get_Callbacks() { }

	public SimulationConfig get_Config() { }

	[IteratorStateMachine(typeof(<get_Connections>d__165))]
	internal IEnumerable<SimulationConnection> get_Connections() { }

	public float get_DeltaTime() { }

	internal bool get_HasRuntimeConfig() { }

	internal uint get_IdCounter() { }

	public int get_InputCount() { }

	public Tick get_InputTick() { }

	internal double get_InputTime() { }

	internal ulong get_InterpolateSequence() { }

	public bool get_IsClient() { }

	public bool get_IsFirstTick() { }

	public bool get_IsForward() { }

	private bool get_IsForwardingUnregisteredRpcsEnabled() { }

	internal bool get_IsInTick() { }

	public bool get_IsLastTick() { }

	public bool get_IsLocalPlayerFirstExecution() { }

	public bool get_IsMasterClient() { }

	internal bool get_IsPaused() { }

	public bool get_IsPlayer() { }

	public bool get_IsResimulation() { }

	internal bool get_IsResume() { }

	public bool get_IsRunning() { }

	public bool get_IsServer() { }

	public bool get_IsShutdown() { }

	public bool get_IsSinglePlayer() { }

	internal bool get_IsWaitingForTheInitialTick() { }

	public abstract Tick get_LatestServerTick() { }

	public double get_LatestServerTime() { }

	public NetAddress get_LocalAddress() { }

	public float get_LocalAlpha() { }

	public abstract PlayerRef get_LocalPlayer() { }

	internal double get_LocalTime() { }

	internal int get_MetaMigrationCount() { }

	public SimulationModes get_Mode() { }

	public NetConfig* get_NetConfigPointer() { }

	public int get_ObjectCount() { }

	public Dictionary<NetworkId, NetworkObjectMeta> get_Objects() { }

	public NetworkProjectConfig get_ProjectConfig() { }

	internal int get_ReliableDataSendRate() { }

	public float get_RemoteAlpha() { }

	public Tick get_RemoteTick() { }

	public Tick get_RemoteTickPrevious() { }

	internal double get_RemoteTime() { }

	internal StateReplicator get_Replicator() { }

	internal SimulationRuntimeConfig get_RuntimeConfig() { }

	internal SimulationRuntimeConfig get_RuntimeConfigRef() { }

	public double get_SendDelta() { }

	public int get_SendRate() { }

	public SimulationStages get_Stage() { }

	public Tick get_Tick() { }

	public double get_TickDeltaDouble() { }

	public float get_TickDeltaFloat() { }

	public Tick get_TickPrevious() { }

	public int get_TickRate() { }

	public int get_TickStride() { }

	public double get_Time() { }

	public Topologies get_Topology() { }

	public void GetAreaOfInterestGizmoData(List<ValueTuple<Vector3, Vector3, int, int>> result) { }

	internal abstract SimulationInput GetBufferedInput(Tick tick, PlayerRef player) { }

	internal void GetGeneralAllocatorMemorySnapshot(ref FusionAllocatorMemorySnapshot snapshot) { }

	public SimulationInput GetInputForPlayer(PlayerRef player) { }

	internal Span<byte> GetLargeRpcWriteBuffer(int payloadNumBytes, bool clear) { }

	internal NetworkObjectHeaderSnapshotRef GetLatestSnapshot(NetworkId id) { }

	internal int GetLocalAuthorityMask(in NetworkObjectHeader obj) { }

	internal double GetMasterClientConnectionIdleTime() { }

	internal NetworkId GetNextId() { }

	internal void GetObjectAllocatorMemorySnapshot(ref FusionAllocatorMemorySnapshot snapshot) { }

	public void GetObjectsAndPlayersInAreaOfInterestCell(int cellKey, List<PlayerRef> players, List<NetworkId> objects) { }

	public List<NetworkId> GetObjectsInAreaOfInterestForPlayer(PlayerRef player) { }

	internal Nullable<int> GetPlayerActorId(PlayerRef player) { }

	internal NetAddress GetPlayerAddress(PlayerRef player) { }

	internal int GetPlayerAuthorityMask(in NetworkObjectHeader header, PlayerRef player) { }

	internal byte[] GetPlayerConnectionToken(PlayerRef player) { }

	internal NetworkId GetPlayerObjectId(PlayerRef player) { }

	internal Nullable<PlayerRefMapping> GetPlayerRefMapping(byte* id) { }

	internal Nullable<PlayerRefMapping> GetPlayerRefMapping(byte[] id) { }

	internal abstract double GetPlayerRtt(PlayerRef player) { }

	internal long GetPlayerUniqueId(PlayerRef player) { }

	public PlayerRef GetRealPlayer(PlayerRef playerRef) { }

	internal SimulationConnection GetSimulationConnectionForLocalPlayer() { }

	internal int GetSimulationConnections(ref PooledList<SimulationConnection> list, NetworkObjectMeta targetObject = null, int authorityMask = null) { }

	public PlayerRef GetStateAuthority(PlayerRef objectStateAuthority) { }

	private SimulationMessageResult HandleMessage(in SimulationMessageHeader header, int msgTick, ReadOnlySpan<byte> payload) { }

	public bool HasAnyActiveConnections() { }

	internal bool HasObject(NetworkId id) { }

	internal bool HasObjectAuthority(SimulationConnection connection, NetworkObjectMeta obj, int authorityMask) { }

	internal bool HasObjectInterest(SimulationConnection connection, NetworkObjectMeta obj) { }

	private void HostMigrationAfterAllocateObject(NetworkObjectMeta meta) { }

	private void HostMigrationAfterFreeObject(NetworkObjectMeta meta) { }

	private void HostMigrationDispose() { }

	internal void InterpolateSequenceIncrement() { }

	private void InvokeOnAfterAllTicks(bool resimulation, int ticks) { }

	private void InvokeOnAfterSimulation() { }

	private void InvokeOnBeforeAllTicks(bool resimulation, int ticks) { }

	private void InvokeOnBeforeSimulation(int forwardTickCount) { }

	private void InvokePlayerJoinedLeft() { }

	private void InvokeTick(SimulationStages stage, bool releaseAllInputs) { }

	internal bool IsHostPlayer(PlayerRef player) { }

	public bool IsInputAuthority(PlayerRef inputAuthority, PlayerRef playerRef) { }

	public bool IsInputAuthority(NetworkObjectMeta meta, PlayerRef playerRef) { }

	public Nullable<bool> IsInterestedIn(NetworkObjectMeta meta, PlayerRef player) { }

	internal bool IsLocalPlayer(PlayerRef player) { }

	internal bool IsLocalSimulationInputAuthority(in NetworkObjectHeader obj) { }

	internal bool IsLocalSimulationStateAuthority(in NetworkObjectHeader obj) { }

	internal bool IsLocalSimulationStateAuthorityFast(in NetworkObjectHeader obj, Topologies topology, PlayerRef player, bool isServer) { }

	internal bool IsSimulated(NetworkObjectMeta meta) { }

	internal bool IsStateAuthority(NetworkObjectMeta meta, PlayerRef playerRef) { }

	public bool IsStateAuthority(PlayerRef stateAuthority, PlayerRef playerRef) { }

	internal void LogAllObjectIds() { }

	internal int* NativeAllocInputData(int count) { }

	internal ChangeTick* NativeAllocObjectChanges(int count) { }

	internal int* NativeAllocObjectData(int count) { }

	internal int* NativeAllocObjectSnapshot(int count) { }

	internal void NativeFreeInputData(ref int* ptr, int count) { }

	internal void NativeFreeObjectChanges(ref ChangeTick* ptr, int count) { }

	internal void NativeFreeObjectData(ref int* ptr, int count) { }

	internal void NativeFreeObjectSnapshot(ref int* ptr, int count) { }

	protected virtual void NetworkConnected(NetConnection* connection) { }

	protected virtual void NetworkDisconnected(NetConnection* connection, NetDisconnectReason reason) { }

	[ContractAnnotation("=> false, buffer:null; => true, buffer:notnull")]
	private bool NetworkGetBuffer(NetConnection* connection, out NetBitBuffer* buffer) { }

	private void NetworkInit(INetSocket socket, NetAddress address) { }

	protected virtual void NetworkReceiveDone() { }

	private void NetworkRecv() { }

	private void NetworkSend() { }

	private bool NetworkSendBuffer(NetConnection* connection, WriteBuffer writer, SimulationPacketEnvelope envelope, bool reliable) { }

	internal bool NetworkSendPing(NetAddress address, void* data, int length) { }

	private void NetworkShutdown() { }

	protected virtual void NoSimulation() { }

	internal void NotifyWaitingForShutdown() { }

	private void OnMessageInternal(PlayerRef sourcePlayer, SimulationMessageInternalTypes internalType, Span<byte> payload) { }

	internal virtual void OnNetworkShutdown() { }

	internal virtual int Player2Connection(PlayerRef player) { }

	internal void PlayerAdd(PlayerRef player, SimulationConnection connection) { }

	internal void PlayerRemove(PlayerRef player) { }

	internal bool PlayerValid(PlayerRef player) { }

	internal abstract SimulationInput PollInput(Tick tick, PlayerRef player) { }

	private void PreparePackets() { }

	private bool RecvMessages(ref RecvContext rc) { }

	internal abstract void RecvPacket(ref RecvContext rc) { }

	internal void RegisterUniqueIdPlayerMapping(int actorid, byte[] id, PlayerRef playerRef) { }

	internal void Release(ref PooledList<byte> list) { }

	internal void Release(ref PooledList<SimulationConnection> list) { }

	internal void Release(ref PooledList<SimulationMessagePacketData> list) { }

	internal void Release(ref PooledList<NetworkObjectPacketData> list) { }

	private void Release(ref SimulationInput obj) { }

	private void Release(ref NetworkObjectMeta obj) { }

	private void Release(ref AreaOfInterestCell obj) { }

	internal void Release(ref NetworkObjectHeaderSnapshot obj) { }

	internal bool ReleaseReference(SimulationMessage obj) { }

	internal bool ReleaseReference(SimulationPacketEnvelope obj) { }

	internal void RemoveFromGlobalObjectInterest(NetworkId id) { }

	internal bool RequestStateAuthority(NetworkId id, bool wants) { }

	internal bool RequestStateAuthorityByMessage(NetworkId id, bool wants) { }

	internal void SendInternalSimulationMessage(SimulationMessageInternalTypes type, T buffer, Nullable<PlayerRef> target = null) { }

	private void SendPackets() { }

	internal void SendReliableData(int connection, SimulationMessageHeader header, ReadOnlySpan<byte> data, bool progress) { }

	internal void SendReliableData(int connection, PlayerRef target, ReliableKey key, ReadOnlySpan<byte> data, bool progress = null) { }

	internal void SendTestMessage(int item, NetworkId id, int value) { }

	internal void set_ReliableDataSendRate(int value) { }

	internal void SetPlayerAlwaysInterested(PlayerRef player, NetworkId id, bool alwaysInterested) { }

	internal void SetPlayerObjectId(PlayerRef player, NetworkId id) { }

	internal bool SetPriorityOfObjectForLocalPlayerInSharedMode(NetworkId id, int priority) { }

	internal void SetStateAuthority(NetworkObjectMeta meta, PlayerRef newStateAuthority) { }

	internal void ShutdownNativeSocket() { }

	internal void SinglePlayerSetPaused(bool paused) { }

	private void StepSimulation(SimulationStages stage, bool lastTick, bool firstTick, bool freeInput) { }

	internal bool TryGetConnectionIndexForPlayer(PlayerRef player, out int connectionIndex) { }

	public bool TryGetHostPlayer(out PlayerRef player) { }

	internal bool TryGetInstance(NetworkId id, out NetworkObject instance) { }

	[ContractAnnotation("=> true, meta: notnull; => false, meta: null")]
	internal bool TryGetMeta(NetworkId id, out NetworkObjectMeta meta) { }

	private bool TryGetPlayerSimulationData(PlayerRef player, bool create, out NetworkObjectMeta resultMeta) { }

	internal bool TryGetSceneInstance(NetworkObjectTypeId sceneObjectTypeId, out NetworkObject instance) { }

	[ContractAnnotation("=> true, result: notnull; => false, result: null")]
	private bool TryGetSimulationConnection(NetConnection* c, out SimulationConnection result, bool logError = null) { }

	[ContractAnnotation("=> true, result: notnull; => false, result: null")]
	internal bool TryGetSimulationConnectionByIndex(int index, out SimulationConnection result) { }

	[ContractAnnotation("=> true, result: notnull; => false, result: null")]
	internal bool TryGetSimulationConnectionForPlayer(PlayerRef player, out SimulationConnection result) { }

	internal bool TryGetStruct(NetworkId id, out NetworkObjectMeta meta) { }

	public int Update(double dt) { }

	private void UpdateAreaOfInterest() { }

	protected virtual void UpdateInterpolationParams() { }

	internal void UpdatePoolPerformanceCounters() { }

	private bool UpdateSendTick() { }

	private void UpdateSimulationStateForMasterClientObjects(bool isMasterClient) { }

	internal void ValidateAllocatorSentinels() { }

	private int WriteMessages(ref SendContext context) { }

	internal abstract void WritePackets(ref SendContext sc) { }

}

