namespace Fusion;

[AddComponentMenu("Fusion/Network Runner")]
[DefaultExecutionOrder(50000)]
[DisallowMultipleComponent]
[HelpURL("https://doc.photonengine.com/fusion/v2/manual/network-runner")]
[ScriptHelp(BackColor = 3)]
public sealed class NetworkRunner : Behaviour, Action<UnlinkGameCenterAccountResult>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<NetworkObject, bool> <>9__275_0; //Field offset: 0x8
		public static Func<NetworkBehaviour, bool> <>9__283_0; //Field offset: 0x10
		public static Func<NetworkRunner, SceneRef, NetworkSceneAsyncOp> <>9__354_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal bool <FlagsFromInstance>b__283_0(NetworkBehaviour x) { }

		internal bool <RegisterSceneObjects>b__275_0(NetworkObject o) { }

		internal NetworkSceneAsyncOp <UnloadScene>b__354_0(NetworkRunner runner, SceneRef x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass184_0
	{
		public NetworkRunner <>4__this; //Field offset: 0x10
		public bool destroyGameObject; //Field offset: 0x18
		public ShutdownReason shutdownReason; //Field offset: 0x1C

		public <>c__DisplayClass184_0() { }

		internal Task <Shutdown>b__2(CancellationToken token) { }

		internal Task <Shutdown>g__ContinueTasksWithDestroy|0(Task[] precedingTasks) { }

		internal void <Shutdown>g__InvokeOnShutdownCallbacks|1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass353_0
	{
		public NetworkLoadSceneParameters sceneParameters; //Field offset: 0x10

		public <>c__DisplayClass353_0() { }

		internal NetworkSceneAsyncOp <LoadScene>b__0(NetworkRunner runner, SceneRef x) { }

	}

	[CompilerGenerated]
	private struct <>c__DisplayClass425_0
	{
		public NetworkRunner <>4__this; //Field offset: 0x0
		public NetworkObjectSpawnDelegate spawnedCallback; //Field offset: 0x8

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass425_1
	{
		public AsyncOpData asyncOp; //Field offset: 0x10

		public <>c__DisplayClass425_1() { }

		internal void <SpawnInternal>b__4(NetworkSpawnOp op) { }

	}

	[CompilerGenerated]
	private sealed class <DisconnectFromCloud>d__484 : T
	{
		public int <>1__state; //Field offset: 0x10
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x18
		public NetworkRunner <>4__this; //Field offset: 0x30
		private TaskAwaiter <>u__1; //Field offset: 0x38

		public <DisconnectFromCloud>d__484() { }

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private sealed class <GetEntries>d__14 : T, Action<SetPlayerSecretResult>, T, Action<SetProfileLanguageResponse>, T
	{
		private int <>1__state; //Field offset: 0x10
		private ValueTuple<NetworkPrefabId, INetworkPrefabSource> <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x28
		public NetworkPrefabTable <>4__this; //Field offset: 0x30
		private int <i>5__1; //Field offset: 0x38

		private ValueTuple<NetworkPrefabId, INetworkPrefabSource> System.Collections.Generic.IEnumerator<System.ValueTuple<Fusion.NetworkPrefabId,Fusion.INetworkPrefabSource>>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 12
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 92
		}

		[DebuggerHidden]
		public <GetEntries>d__14(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<ValueTuple<NetworkPrefabId, INetworkPrefabSource>> System.Collections.Generic.IEnumerable<System.ValueTuple<Fusion.NetworkPrefabId,Fusion.INetworkPrefabSource>>.GetEnumerator() { }

		[DebuggerHidden]
		private ValueTuple<NetworkPrefabId, INetworkPrefabSource> System.Collections.Generic.IEnumerator<System.ValueTuple<Fusion.NetworkPrefabId,Fusion.INetworkPrefabSource>>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <GetResumeSnapshotNetworkObjects>d__5 : Action<SpriteAtlas>, T, Action<SpriteAtlas>, T, Action<StartPurchaseResult>
	{
		private int <>1__state; //Field offset: 0x10
		private NetworkObject <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public NetworkRunner <>4__this; //Field offset: 0x28
		private Server <server>5__1; //Field offset: 0x30
		private Dictionary<NetworkId, NetworkObjectHeaderPtr> <headerMapping>5__2; //Field offset: 0x38
		private Dictionary<NetworkId, List<NetworkId>> <nestedMapping>5__3; //Field offset: 0x40
		private Enumerator<NetworkId, NetworkObjectHeaderPtr> <>s__4; //Field offset: 0x48
		private NetworkObjectHeaderPtr <header>5__5; //Field offset: 0x60
		private NetworkObject <resumeObj>5__6; //Field offset: 0x68

		private NetworkObject System.Collections.Generic.IEnumerator<Fusion.NetworkObject>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		[DebuggerHidden]
		public <GetResumeSnapshotNetworkObjects>d__5(int <>1__state) { }

		private void <>m__Finally1() { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<NetworkObject> System.Collections.Generic.IEnumerable<Fusion.NetworkObject>.GetEnumerator() { }

		[DebuggerHidden]
		private NetworkObject System.Collections.Generic.IEnumerator<Fusion.NetworkObject>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <GetResumeSnapshotNetworkSceneObjects>d__6 : T, Action<Texture>, T, Action<TransformDispatchData>, T
	{
		private int <>1__state; //Field offset: 0x10
		private ValueTuple<NetworkObject, NetworkObjectHeaderPtr> <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x28
		public NetworkRunner <>4__this; //Field offset: 0x30
		private Server <server>5__1; //Field offset: 0x38
		private Dictionary<NetworkId, NetworkObjectHeaderPtr> <headerMapping>5__2; //Field offset: 0x40
		private Dictionary<NetworkId, List<NetworkId>> <nestedMapping>5__3; //Field offset: 0x48
		private Enumerator<NetworkId, NetworkObjectHeaderPtr> <>s__4; //Field offset: 0x50
		private NetworkObjectHeaderPtr <header>5__5; //Field offset: 0x68
		private NetworkObject <resumeObj>5__6; //Field offset: 0x70

		private ValueTuple<NetworkObject, NetworkObjectHeaderPtr> System.Collections.Generic.IEnumerator<System.ValueTuple<Fusion.NetworkObject,Fusion.NetworkObjectHeaderPtr>>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 12
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 92
		}

		[DebuggerHidden]
		public <GetResumeSnapshotNetworkSceneObjects>d__6(int <>1__state) { }

		private void <>m__Finally1() { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<ValueTuple<NetworkObject, NetworkObjectHeaderPtr>> System.Collections.Generic.IEnumerable<System.ValueTuple<Fusion.NetworkObject,Fusion.NetworkObjectHeaderPtr>>.GetEnumerator() { }

		[DebuggerHidden]
		private ValueTuple<NetworkObject, NetworkObjectHeaderPtr> System.Collections.Generic.IEnumerator<System.ValueTuple<Fusion.NetworkObject,Fusion.NetworkObjectHeaderPtr>>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <JoinSessionLobby>d__481 : Action<TypeDispatchData>
	{
		public int <>1__state; //Field offset: 0x10
		public AsyncTaskMethodBuilder<StartGameResult> <>t__builder; //Field offset: 0x18
		public SessionLobby sessionLobby; //Field offset: 0x30
		public string lobbyID; //Field offset: 0x38
		public AuthenticationValues authentication; //Field offset: 0x40
		public FusionAppSettings customAppSettings; //Field offset: 0x48
		public CancellationToken cancellationToken; //Field offset: 0x50
		public bool useCachedRegions; //Field offset: 0x58
		public NetworkRunner <>4__this; //Field offset: 0x60
		private object <>s__1; //Field offset: 0x68
		private int <>s__2; //Field offset: 0x70
		private short <result>5__3; //Field offset: 0x74
		private short <>s__4; //Field offset: 0x76
		private Exception <e>5__5; //Field offset: 0x78
		private StartGameResult <>s__6; //Field offset: 0x80
		private TaskAwaiter <>u__1; //Field offset: 0x88
		private TaskAwaiter<short> <>u__2; //Field offset: 0x90
		private TaskAwaiter<StartGameResult> <>u__3; //Field offset: 0x98

		public <JoinSessionLobby>d__481() { }

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private sealed class <PushHostMigrationSnapshot>d__2 : T
	{
		public int <>1__state; //Field offset: 0x10
		public AsyncTaskMethodBuilder<bool> <>t__builder; //Field offset: 0x18
		public NetworkRunner <>4__this; //Field offset: 0x30
		private bool <>s__1; //Field offset: 0x38
		private Exception <e>5__2; //Field offset: 0x40
		private TaskAwaiter<bool> <>u__1; //Field offset: 0x48

		public <PushHostMigrationSnapshot>d__2() { }

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private sealed class <RunHostMigrationResume>d__13 : Action<TypeDispatchData>, T, Action<UnlinkAndroidDeviceIDResult>
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public NetworkRunnerInitializeArgs args; //Field offset: 0x20
		public NetworkRunner <>4__this; //Field offset: 0x1B0
		private Server <server>5__1; //Field offset: 0x1B8

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		[DebuggerHidden]
		public <RunHostMigrationResume>d__13(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <ShutdownAndBuildResult>d__487 : T
	{
		public int <>1__state; //Field offset: 0x10
		public AsyncTaskMethodBuilder<StartGameResult> <>t__builder; //Field offset: 0x18
		public Exception e; //Field offset: 0x30
		public NetworkRunner <>4__this; //Field offset: 0x38
		private StartGameResult <result>5__1; //Field offset: 0x40
		private TaskAwaiter <>u__1; //Field offset: 0x48

		public <ShutdownAndBuildResult>d__487() { }

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private sealed class <StartGameModeCloud>d__486 : Action<UnlinkFacebookInstantGamesIdResult>
	{
		public int <>1__state; //Field offset: 0x10
		public AsyncTaskMethodBuilder<StartGameResult> <>t__builder; //Field offset: 0x18
		public StartGameArgs args; //Field offset: 0x30
		public NetworkRunner <>4__this; //Field offset: 0x208
		private Nullable<SimulationModes> <simulationMode>5__1; //Field offset: 0x210
		private GameMode <>s__2; //Field offset: 0x218
		private object <>s__3; //Field offset: 0x220
		private int <>s__4; //Field offset: 0x228
		private ShutdownReason <result>5__5; //Field offset: 0x22C
		private int <customPropertiesSize>5__6; //Field offset: 0x230
		private string <invalidReason>5__7; //Field offset: 0x238
		private DataConsistency <requiredConsistency>5__8; //Field offset: 0x240
		private ShutdownReason <>s__9; //Field offset: 0x244
		private Exception <e>5__10; //Field offset: 0x248
		private StartGameResult <>s__11; //Field offset: 0x250
		private TaskAwaiter <>u__1; //Field offset: 0x258
		private TaskAwaiter<short> <>u__2; //Field offset: 0x260
		private TaskAwaiter<ShutdownReason> <>u__3; //Field offset: 0x268
		private TaskAwaiter<StartGameResult> <>u__4; //Field offset: 0x270

		public <StartGameModeCloud>d__486() { }

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[Flags]
	private enum AttachOptions : int
	{
		LocalSpawn = null,
		AttachExisting = null,
	}

	public enum BuildStages : int
	{
		Preview = null,
		Stable = null,
	}

	public enum BuildTypes : int
	{
		Debug = null,
		Release = null,
	}

	public delegate CloudConnectionLostHandler
	{

		public CloudConnectionLostHandler(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(NetworkRunner networkRunner, ShutdownReason shutdownReason, bool reconnecting, AsyncCallback callback, object object) { }

		public virtual void EndInvoke(IAsyncResult result) { }

		public virtual void Invoke(NetworkRunner networkRunner, ShutdownReason shutdownReason, bool reconnecting) { }

	}

	public enum CloudConnectionLostMode : byte
	{
		Disabled = null,
		QuickRejoin = null,
		MoveSessionToNewRoom = null,
	}

	private enum CreateInstanceResult : int
	{
		Success = null,
		Failed = null,
		InProgress = null,
		Ignore = null,
	}

	private struct DeferredShutdownParams
	{
		public bool ShutdownRequested; //Field offset: 0x0
		public ShutdownReason ShutdownReason; //Field offset: 0x4
		public bool DestroyGO; //Field offset: 0x8

	}

	public delegate FailedToResolveNetworkObjectDelegate
	{

		public FailedToResolveNetworkObjectDelegate(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(NetworkRunner runner, NetworkId id, AsyncCallback callback, object object) { }

		public virtual void EndInvoke(IAsyncResult result) { }

		public virtual void Invoke(NetworkRunner runner, NetworkId id) { }

	}

	public delegate ObjectDelegate
	{

		public ObjectDelegate(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(NetworkRunner runner, NetworkObject obj, AsyncCallback callback, object object) { }

		public virtual void EndInvoke(IAsyncResult result) { }

		public virtual void Invoke(NetworkRunner runner, NetworkObject obj) { }

	}

	public delegate OnBeforeSpawned
	{

		public OnBeforeSpawned(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(NetworkRunner runner, NetworkObject obj, AsyncCallback callback, object object) { }

		public virtual void EndInvoke(IAsyncResult result) { }

		public virtual void Invoke(NetworkRunner runner, NetworkObject obj) { }

	}

	[Flags]
	private enum ShutdownFlags : int
	{
		Regular = null,
	}

	private enum SimulationPhase : int
	{
		None = null,
		Update = null,
		Render = null,
	}

	[IsReadOnly]
	private struct SpawnArgs
	{
		public readonly NetworkObjectTypeId TypeId; //Field offset: 0x0
		public readonly Nullable<Vector3> Position; //Field offset: 0x8
		public readonly Nullable<Quaternion> Rotation; //Field offset: 0x18
		public readonly Nullable<PlayerRef> InputAuthority; //Field offset: 0x2C
		public readonly object OnBeforeSpawned; //Field offset: 0x38
		public readonly NetworkObjectSpawnDelegate Spawned; //Field offset: 0x40
		public readonly SpawnFlagsInternal SpawnFlags; //Field offset: 0x48
		public readonly NetworkObject ResumeNO; //Field offset: 0x50

		public bool DontDestroyOnLoad
		{
			 get { } //Length: 12
		}

		public Nullable<bool> MasterClientOverride
		{
			 get { } //Length: 136
		}

		public bool Synchronous
		{
			 get { } //Length: 12
		}

		public SpawnArgs(in SpawnArgs other, NetworkObjectSpawnDelegate del) { }

		public SpawnArgs(NetworkObjectTypeId typeId, Nullable<Vector3> position, Nullable<Quaternion> rotation, Nullable<PlayerRef> inputAuthority, object onBeforeSpawned, NetworkSpawnFlags flags, NetworkObjectSpawnDelegate spawned, bool synchronous, NetworkObject resumeNO) { }

		public bool get_DontDestroyOnLoad() { }

		public Nullable<bool> get_MasterClientOverride() { }

		public bool get_Synchronous() { }

		public override string ToString() { }

	}

	[Flags]
	private enum SpawnFlagsInternal : int
	{
		DontDestroyOnLoad = null,
		SharedModeStateAuthMasterClient = null,
		SharedModeStateAuthLocalPlayer = null,
		Synchronous = null,
	}

	public enum States : int
	{
		Starting = null,
		Running = null,
		Shutdown = null,
	}

	private const bool DefaultSetActiveOnLoad = null; //Field offset: 0x0
	private const int HostSnapshotTransferDataSize = null; //Field offset: 0x0
	public static CloudConnectionLostHandler CloudConnectionLost; //Field offset: 0x0
	private static CloudConnectionLostMode _cloudConnectionLostCurrentMode; //Field offset: 0x8
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private static NetworkRunnerDebugEventDelegate DebugEvent; //Field offset: 0x10
	public static NetworkRunnerRpcEventDelegate DebugRpcEvent; //Field offset: 0x18
	private static List<NetworkRunner> _instances; //Field offset: 0x20
	private static string _cachedRegionSummary; //Field offset: 0x28
	private HostMigration _lastHostMigrationInfo; //Field offset: 0x20
	private byte[] _hostSnapshotTempData; //Field offset: 0x28
	internal int LastSnapshotTick; //Field offset: 0x30
	internal int LastConfirmedSnapshotTick; //Field offset: 0x34
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private ObjectDelegate ObjectAcquired; //Field offset: 0x38
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private FailedToResolveNetworkObjectDelegate FailedToResolveNetworkObject; //Field offset: 0x40
	private DeferredShutdownParams _deferredShutdownParams; //Field offset: 0x48
	internal Simulation _simulation; //Field offset: 0x58
	private SimulationPhase _simulationPhase; //Field offset: 0x60
	private ShutdownFlags _simulationShutdown; //Field offset: 0x64
	private SimulationBehaviourUpdater _behaviourUpdater; //Field offset: 0x68
	private List<INetworkRunnerCallbacks> _callbacks; //Field offset: 0x70
	private List<NetworkId> _destroyIdsBuffer; //Field offset: 0x78
	private readonly Queue<SpawnArgs> _spawnQueue; //Field offset: 0x80
	internal TaskCompletionSource<bool> _initializeOperation; //Field offset: 0x88
	internal bool OnGameStartedInvoked; //Field offset: 0x90
	private Queue<ISpawned> _spawnedSimBehaviourQueue; //Field offset: 0x98
	private NetworkRunnerFlags _flags; //Field offset: 0xA0
	private NetworkProjectConfig _config; //Field offset: 0xA8
	private int _ticksExecuted; //Field offset: 0xB0
	private INetworkRunnerUpdater _updater; //Field offset: 0xB8
	private INetworkObjectInitializer _objectInitializer; //Field offset: 0xC0
	private INetworkObjectProvider _objectProvider; //Field offset: 0xC8
	internal byte[] _connectionToken; //Field offset: 0xD0
	private Dictionary<NetworkObjectTypeId, NetworkObject> _attachableInstances; //Field offset: 0xD8
	private Nullable<bool> _provideInput; //Field offset: 0xE0
	private Nullable<int> _overrideInterestCellSize; //Field offset: 0xE4
	private Nullable<Vector3Int> _overrideInterestCellGridSize; //Field offset: 0xEC
	private CancellationTokenSource OperationsCancellationTokenSource; //Field offset: 0x100
	private HitboxManager _lagCompensation; //Field offset: 0x108
	private bool _hasWarnedLagCompensation; //Field offset: 0x110
	private readonly List<NetworkObject> _remotePrefabsWaitingForSpawnedCallback; //Field offset: 0x118
	private readonly Queue<NetworkId> _remoteCreateQueue; //Field offset: 0x120
	private readonly Queue<NetworkId> _remoteCreateNestedQueue; //Field offset: 0x128
	private readonly Queue<NetworkId> _remoteDestroyQueue; //Field offset: 0x130
	private Action<NetworkRunner> _onGameStartAction; //Field offset: 0x138
	private Dictionary<NetworkObjectTypeId, NetworkObjectTypeDescriptor> _knownTypes; //Field offset: 0x140
	internal Stack<NetworkObjectInactivityGuard> _inactivityGuardPool; //Field offset: 0x148
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private int <FixedUpdateCount>k__BackingField; //Field offset: 0x150
	private bool _simulateMultiPeerPhysicsScenes; //Field offset: 0x154
	private INetworkSceneManager _sceneManager; //Field offset: 0x158
	private NetworkSceneInfo _sceneInfoInitial; //Field offset: 0x160
	private NetworkSceneInfoChangeSource _sceneInfoChangeSource; //Field offset: 0x220
	private NetworkSceneInfo _sceneInfoSnapshot; //Field offset: 0x224
	private TaskCompletionSource<int> _sceneLoadInitialTCS; //Field offset: 0x2E8
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private GameMode <GameMode>k__BackingField; //Field offset: 0x2F0
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private SessionInfo <SessionInfo>k__BackingField; //Field offset: 0x2F8
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private LobbyInfo <LobbyInfo>k__BackingField; //Field offset: 0x300
	private bool _alreadyInitialized; //Field offset: 0x308
	public Func<string, ServerConnection, string> CloudAddressRewriter; //Field offset: 0x310
	internal AsyncOperationHandler<ShutdownReason> StartGameOperation; //Field offset: 0x318
	internal CloudServices _cloudServices; //Field offset: 0x320

	public static event NetworkRunnerDebugEventDelegate DebugEvent
	{
		[CompilerGenerated]
		 add { } //Length: 220
		[CompilerGenerated]
		 remove { } //Length: 220
	}

	public event FailedToResolveNetworkObjectDelegate FailedToResolveNetworkObject
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public event ObjectDelegate ObjectAcquired
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public IEnumerable<PlayerRef> ActivePlayers
	{
		 get { } //Length: 148
	}

	public AreaOfInterestState AreaOfInterest
	{
		 get { } //Length: 24
	}

	public AuthenticationValues AuthenticationValues
	{
		 get { } //Length: 52
	}

	public static BuildStages BuildStage
	{
		 get { } //Length: 8
	}

	public static BuildTypes BuildType
	{
		 get { } //Length: 8
	}

	public bool CanSpawn
	{
		 get { } //Length: 72
	}

	public static CloudConnectionLostMode CloudConnectionLostCurrentMode
	{
		 get { } //Length: 88
		 set { } //Length: 244
	}

	public IEnumerable<PlayerRef> CommittedPlayers
	{
		 get { } //Length: 172
	}

	public NetworkProjectConfig Config
	{
		 get { } //Length: 8
	}

	public ConnectionType CurrentConnectionType
	{
		 get { } //Length: 312
	}

	public float DeltaTime
	{
		 get { } //Length: 188
	}

	public int FixedUpdateCount
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	private bool Fusion.Simulation.ICallbacks.CanReceivePlayerJoinLeaveCallbacks
	{
		 get { } //Length: 48
	}

	private bool Fusion.Simulation.ICallbacks.IsSharedModeMasterClient
	{
		 get { } //Length: 4
	}

	private PlayerRef Fusion.Simulation.ICallbacks.LocalPlayerRef
	{
		 get { } //Length: 168
	}

	public GameMode GameMode
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public bool HasCustomPlugin
	{
		 get { } //Length: 12
	}

	public Tick InputTick
	{
		 get { } //Length: 24
	}

	public static IReadOnlyList<NetworkRunner> Instances
	{
		 get { } //Length: 88
	}

	public bool IsClient
	{
		 get { } //Length: 120
	}

	public bool IsCloudReady
	{
		 get { } //Length: 128
	}

	public bool IsConnectedToServer
	{
		 get { } //Length: 156
	}

	public bool IsFirstTick
	{
		 get { } //Length: 32
	}

	public bool IsForward
	{
		 get { } //Length: 20
	}

	private bool IsForwardingUnregisteredRpcsEnabled
	{
		 get { } //Length: 12
	}

	internal bool IsInitialized
	{
		 get { } //Length: 144
	}

	public bool IsInSession
	{
		 get { } //Length: 128
	}

	public bool IsLastTick
	{
		 get { } //Length: 32
	}

	public bool IsPlayer
	{
		 get { } //Length: 36
	}

	private bool IsRegularShutdown
	{
		 get { } //Length: 12
	}

	public bool IsResimulation
	{
		 get { } //Length: 32
	}

	public bool IsResume
	{
		 get { } //Length: 108
	}

	public bool IsRunning
	{
		 get { } //Length: 32
	}

	public bool IsSceneAuthority
	{
		 get { } //Length: 40
	}

	public bool IsSceneManagerBusy
	{
		 get { } //Length: 192
	}

	public bool IsServer
	{
		 get { } //Length: 120
	}

	private bool IsServerOrPlugin
	{
		 get { } //Length: 4
	}

	public bool IsSharedModeMasterClient
	{
		 get { } //Length: 60
	}

	public bool IsShutdown
	{
		 get { } //Length: 16
	}

	internal bool IsShutdownDeferred
	{
		 get { } //Length: 8
	}

	public bool IsSimulationUpdating
	{
		 get { } //Length: 16
	}

	public bool IsSinglePlayer
	{
		 get { } //Length: 60
	}

	public bool IsStarting
	{
		 get { } //Length: 40
	}

	public HitboxManager LagCompensation
	{
		 get { } //Length: 424
	}

	public Tick LatestServerTick
	{
		 get { } //Length: 28
	}

	public LobbyInfo LobbyInfo
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public NetAddress LocalAddress
	{
		 get { } //Length: 52
	}

	public float LocalAlpha
	{
		 get { } //Length: 24
	}

	public PlayerRef LocalPlayer
	{
		 get { } //Length: 28
	}

	public float LocalRenderTime
	{
		 get { } //Length: 276
	}

	public SimulationModes Mode
	{
		 get { } //Length: 24
	}

	public NATType NATType
	{
		 get { } //Length: 20
	}

	public INetworkObjectProvider ObjectProvider
	{
		 get { } //Length: 8
	}

	internal CancellationToken OperationsCancellationToken
	{
		 get { } //Length: 204
	}

	public NetworkPrefabTable Prefabs
	{
		 get { } //Length: 24
	}

	public bool ProvideInput
	{
		 get { } //Length: 60
		 set { } //Length: 104
	}

	public int ReliableDataSendRate
	{
		 get { } //Length: 20
		 set { } //Length: 156
	}

	public float RemoteRenderTime
	{
		 get { } //Length: 184
	}

	public NetworkSceneInfo SceneInfo
	{
		 get { } //Length: 288
	}

	public INetworkSceneManager SceneManager
	{
		 get { } //Length: 8
	}

	public SessionInfo SessionInfo
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	internal Simulation Simulation
	{
		 get { } //Length: 8
	}

	public float SimulationTime
	{
		 get { } //Length: 80
	}

	public Scene SimulationUnityScene
	{
		 get { } //Length: 176
	}

	public SimulationStages Stage
	{
		 get { } //Length: 24
	}

	public States State
	{
		 get { } //Length: 48
	}

	public Tick Tick
	{
		 get { } //Length: 24
	}

	public int TickRate
	{
		 get { } //Length: 32
	}

	public int TicksExecuted
	{
		 get { } //Length: 8
	}

	public Topologies Topology
	{
		 get { } //Length: 40
	}

	public string UserId
	{
		 get { } //Length: 52
	}

	private static NetworkRunner() { }

	public NetworkRunner() { }

	[CompilerGenerated]
	private void <Fusion.Simulation.ICallbacks.UpdateRemotePrefabs>g__InstanceAcquired|387_0(NetworkObjectMeta meta, NetworkObject instance) { }

	[CompilerGenerated]
	private bool <RunHostMigrationResume>b__13_0() { }

	[CompilerGenerated]
	private void <SceneInfoSyncSceneManager>b__372_0(NetworkSceneAsyncOp op) { }

	[CompilerGenerated]
	private void <SceneInfoSyncSceneManager>b__372_1(NetworkSceneAsyncOp op) { }

	[CompilerGenerated]
	private bool <SendHostMigrationSnapshot>b__20_0() { }

	[CompilerGenerated]
	private NetworkId <SpawnInternal>g__CheckIdOrGetNewId|425_0(NetworkObject obj, ref <>c__DisplayClass425_0 unnamed_param_1) { }

	[CompilerGenerated]
	private NetworkSpawnOp <SpawnInternal>g__Complete|425_2(NetworkObject instance, ref <>c__DisplayClass425_0 unnamed_param_1) { }

	[CompilerGenerated]
	private NetworkSpawnOp <SpawnInternal>g__Failed|425_1(NetworkSpawnStatus status, ref <>c__DisplayClass425_0 unnamed_param_1) { }

	[CompilerGenerated]
	private NetworkSpawnOp <SpawnInternal>g__Incomplete|425_3(in SpawnArgs spawnArgs, ref <>c__DisplayClass425_0 unnamed_param_1) { }

	[CompilerGenerated]
	private void <StartGameModeCloud>b__486_0() { }

	[CompilerGenerated]
	public static void add_DebugEvent(NetworkRunnerDebugEventDelegate value) { }

	[CompilerGenerated]
	public void add_FailedToResolveNetworkObject(FailedToResolveNetworkObjectDelegate value) { }

	[CompilerGenerated]
	public void add_ObjectAcquired(ObjectDelegate value) { }

	public void AddCallbacks(INetworkRunnerCallbacks[] callbacks) { }

	public void AddGlobal(SimulationBehaviour instance) { }

	private void AddInactiveObjectGuard(NetworkObject obj) { }

	private static bool AddInstance(NetworkRunner runner) { }

	public void AddPlayerAreaOfInterest(PlayerRef player, Vector3 center, float radius) { }

	internal void AddSimulationBehaviour(SimulationBehaviour behaviour) { }

	[Conditional("false")]
	private static void ApplySpawnArgsPlugin(NetworkObject obj, in SpawnArgs spawnArgs) { }

	[Conditional("FUSION_UNITY")]
	private static void ApplySpawnArgsUnity(NetworkObject obj, in SpawnArgs spawnArgs) { }

	public void Attach(NetworkObject[] networkObjects, Nullable<PlayerRef> inputAuthority = null, bool allocate = null, Nullable<bool> masterClientObjectOverride = null) { }

	public void Attach(NetworkObject networkObject, Nullable<PlayerRef> inputAuthority = null, bool allocate = null, Nullable<bool> masterClientObjectOverride = null) { }

	internal void AttachActivatedByUser(NetworkObject networkObject) { }

	private static NetworkObjectRuntimeFlags AttachOptionsToNetworkObjectFlags(AttachOptions options) { }

	private void Awake() { }

	public bool BatchReleaseStateAuthority(List<NetworkId> ids) { }

	public bool BatchRequestStateAuthority(List<NetworkId> ids) { }

	internal bool CanAssignInputAuthority(NetworkObject networkObject, PlayerRef player) { }

	private bool ChecksForHostMigration() { }

	public bool ClearHostMigrationSnapshot() { }

	public void ClearPlayerAreaOfInterest(PlayerRef player) { }

	internal void Connect(NetAddress address, byte[] token, byte[] uniqueId) { }

	internal Task ConnectToCloud(AuthenticationValues authentication = null, FusionAppSettings customAppSettings = null, RealtimeClient realtimeClient = null, CloudCommunicator externalCommunicator = null, CancellationToken cancellationToken = null, bool useCachedRegions = null) { }

	private INetSocket CreateCloudSocket() { }

	private NetworkObjectTypeDescriptor CreateDescriptorFromInstance(NetworkObject instance) { }

	[MustUseReturnValue]
	internal RpcBuilder CreateRpcBuilder(uint messageType, int payloadByteCount, NetworkBehaviour targetBehaviour, PlayerRef targetPlayer) { }

	private void DebugOnDestroy() { }

	private void DebugOnDisable() { }

	private void DeinitializeObjectUnassignRunner(NetworkObject obj) { }

	public void Despawn(NetworkObject networkObject) { }

	internal void DestroyNetworkObjectInternal(NetworkObject obj, NetworkObjectDestroyFlags flags) { }

	public void DestroySingleton() { }

	public void Disconnect(PlayerRef player, byte[] token = null) { }

	internal void Disconnect(NetAddress address) { }

	[AsyncStateMachine(typeof(<DisconnectFromCloud>d__484))]
	[DebuggerStepThrough]
	private Task DisconnectFromCloud() { }

	private string DumpChange(string prefix, in NetworkObjectChange change) { }

	private void EnqueueStateObjectWantingNetworkObject(in NetworkObjectHeader header) { }

	public bool EnsureRunnerSceneIsActive(out Scene previousActiveScene) { }

	public bool Exists(NetworkId id) { }

	public bool Exists(NetworkObject obj) { }

	public NetworkObject FindObject(NetworkId networkId) { }

	private void FixedUpdate() { }

	private NetworkObjectHeaderFlags FlagsFromInstance(NetworkObject instance) { }

	private bool Fusion.Simulation.ICallbacks.get_CanReceivePlayerJoinLeaveCallbacks() { }

	private bool Fusion.Simulation.ICallbacks.get_IsSharedModeMasterClient() { }

	private PlayerRef Fusion.Simulation.ICallbacks.get_LocalPlayerRef() { }

	private void Fusion.Simulation.ICallbacks.ObjectEnterAOI(PlayerRef player, NetworkId id) { }

	private void Fusion.Simulation.ICallbacks.ObjectExitAOI(PlayerRef player, NetworkId id) { }

	private void Fusion.Simulation.ICallbacks.ObjectInputAuthorityChanged(NetworkId id, bool gained) { }

	private void Fusion.Simulation.ICallbacks.ObjectIsSimulatedChanged(NetworkId id, bool simulated) { }

	private void Fusion.Simulation.ICallbacks.ObjectStateAuthorityChanged(NetworkId id, bool gained) { }

	private void Fusion.Simulation.ICallbacks.OnAfterAllTicks(bool resimulation, int tickCount) { }

	private void Fusion.Simulation.ICallbacks.OnAfterClientSidePredictionReset() { }

	private void Fusion.Simulation.ICallbacks.OnAfterSimulation() { }

	private void Fusion.Simulation.ICallbacks.OnAfterTick(bool resimulation) { }

	private void Fusion.Simulation.ICallbacks.OnBeforeAllTicks(bool resimulation, int tickCount) { }

	private void Fusion.Simulation.ICallbacks.OnBeforeClientSidePredictionReset() { }

	private void Fusion.Simulation.ICallbacks.OnBeforeCopyPreviousState() { }

	private void Fusion.Simulation.ICallbacks.OnBeforeSimulation(int forwardTickCount) { }

	private void Fusion.Simulation.ICallbacks.OnBeforeTick(bool resimulation) { }

	private void Fusion.Simulation.ICallbacks.OnClientStart() { }

	private void Fusion.Simulation.ICallbacks.OnConnectedToServer() { }

	private void Fusion.Simulation.ICallbacks.OnConnectionFailed(NetAddress remoteAddress, NetConnectFailedReason reason) { }

	private OnConnectionRequestReply Fusion.Simulation.ICallbacks.OnConnectionRequest(NetAddress remoteAddress, byte[] token) { }

	private void Fusion.Simulation.ICallbacks.OnDisconnectedFromServer(NetDisconnectReason reason) { }

	private void Fusion.Simulation.ICallbacks.OnInput(SimulationInput input) { }

	private void Fusion.Simulation.ICallbacks.OnInputMissing(SimulationInput input) { }

	private void Fusion.Simulation.ICallbacks.OnInternalConnectionAttempt(int attempt, int totalConnectionAttempts, out bool shouldChange, out NetAddress newAddress) { }

	private void Fusion.Simulation.ICallbacks.OnObjectChanged(in NetworkObjectChange change) { }

	private void Fusion.Simulation.ICallbacks.OnObjectWrite(in NetworkObjectChange change) { }

	private void Fusion.Simulation.ICallbacks.OnRejoinRequest(string sessionId) { }

	private void Fusion.Simulation.ICallbacks.OnReliableData(PlayerRef player, ReliableKey key, bool local, ReadOnlySpan<byte> dataArray) { }

	private void Fusion.Simulation.ICallbacks.OnReliableDataProgress(PlayerRef player, ReliableKey key, float progress) { }

	private RemoteObjectCreateResult Fusion.Simulation.ICallbacks.OnRemoteCreate(PlayerRef player, in NetworkObjectHeader header) { }

	private bool Fusion.Simulation.ICallbacks.OnRemoteDestroy(PlayerRef player, NetworkId id) { }

	private void Fusion.Simulation.ICallbacks.OnServerStart() { }

	private bool Fusion.Simulation.ICallbacks.OnStateAuthorityRequested(PlayerRef player, NetworkObjectMeta meta, bool acquire) { }

	private void Fusion.Simulation.ICallbacks.OnTick() { }

	private void Fusion.Simulation.ICallbacks.PlayerJoined(PlayerRef player) { }

	private void Fusion.Simulation.ICallbacks.PlayerLeft(PlayerRef player) { }

	private void Fusion.Simulation.ICallbacks.UpdateRemotePrefabs() { }

	public IEnumerable<PlayerRef> get_ActivePlayers() { }

	public AreaOfInterestState get_AreaOfInterest() { }

	public AuthenticationValues get_AuthenticationValues() { }

	public static BuildStages get_BuildStage() { }

	public static BuildTypes get_BuildType() { }

	public bool get_CanSpawn() { }

	public static CloudConnectionLostMode get_CloudConnectionLostCurrentMode() { }

	public IEnumerable<PlayerRef> get_CommittedPlayers() { }

	public NetworkProjectConfig get_Config() { }

	public ConnectionType get_CurrentConnectionType() { }

	public float get_DeltaTime() { }

	[CompilerGenerated]
	public int get_FixedUpdateCount() { }

	[CompilerGenerated]
	public GameMode get_GameMode() { }

	public bool get_HasCustomPlugin() { }

	public Tick get_InputTick() { }

	public static IReadOnlyList<NetworkRunner> get_Instances() { }

	public bool get_IsClient() { }

	public bool get_IsCloudReady() { }

	public bool get_IsConnectedToServer() { }

	public bool get_IsFirstTick() { }

	public bool get_IsForward() { }

	private bool get_IsForwardingUnregisteredRpcsEnabled() { }

	internal bool get_IsInitialized() { }

	public bool get_IsInSession() { }

	public bool get_IsLastTick() { }

	public bool get_IsPlayer() { }

	private bool get_IsRegularShutdown() { }

	public bool get_IsResimulation() { }

	public bool get_IsResume() { }

	public bool get_IsRunning() { }

	public bool get_IsSceneAuthority() { }

	public bool get_IsSceneManagerBusy() { }

	public bool get_IsServer() { }

	private bool get_IsServerOrPlugin() { }

	public bool get_IsSharedModeMasterClient() { }

	public bool get_IsShutdown() { }

	internal bool get_IsShutdownDeferred() { }

	public bool get_IsSimulationUpdating() { }

	public bool get_IsSinglePlayer() { }

	public bool get_IsStarting() { }

	public HitboxManager get_LagCompensation() { }

	public Tick get_LatestServerTick() { }

	[CompilerGenerated]
	public LobbyInfo get_LobbyInfo() { }

	public NetAddress get_LocalAddress() { }

	public float get_LocalAlpha() { }

	public PlayerRef get_LocalPlayer() { }

	public float get_LocalRenderTime() { }

	public SimulationModes get_Mode() { }

	public NATType get_NATType() { }

	public INetworkObjectProvider get_ObjectProvider() { }

	internal CancellationToken get_OperationsCancellationToken() { }

	public NetworkPrefabTable get_Prefabs() { }

	public bool get_ProvideInput() { }

	public int get_ReliableDataSendRate() { }

	public float get_RemoteRenderTime() { }

	public NetworkSceneInfo get_SceneInfo() { }

	public INetworkSceneManager get_SceneManager() { }

	[CompilerGenerated]
	public SessionInfo get_SessionInfo() { }

	internal Simulation get_Simulation() { }

	public float get_SimulationTime() { }

	public Scene get_SimulationUnityScene() { }

	public SimulationStages get_Stage() { }

	public States get_State() { }

	public Tick get_Tick() { }

	public int get_TickRate() { }

	public int get_TicksExecuted() { }

	public Topologies get_Topology() { }

	public string get_UserId() { }

	public List<T> GetAllBehaviours() { }

	public void GetAllBehaviours(List<T> result) { }

	public SimulationBehaviour[] GetAllBehaviours(Type type) { }

	public void GetAllNetworkObjects(List<NetworkObject> result) { }

	public List<NetworkObject> GetAllNetworkObjects() { }

	public void GetAreaOfInterestGizmoData(List<ValueTuple<Vector3, Vector3, int, int>> result) { }

	public static Task<List<RegionInfo>> GetAvailableRegions(string appId = null, CancellationToken cancellationToken = null) { }

	public Nullable<T> GetInputForPlayer(PlayerRef player) { }

	public static Enumerator<NetworkRunner> GetInstancesEnumerator() { }

	public SimulationBehaviourListScope GetInterfaceListHead(Type type, int index, out SimulationBehaviour head) { }

	public SimulationBehaviour GetInterfaceListNext(SimulationBehaviour behaviour) { }

	public SimulationBehaviour GetInterfaceListPrev(SimulationBehaviour behaviour) { }

	public int GetInterfaceListsCount(Type type) { }

	public PlayerRef GetMasterClient() { }

	private NetworkObject GetNetworkObjectFromResumeSnapshot(NetworkObjectHeaderPtr networkObjectPtr, Dictionary<NetworkId, NetworkObjectHeaderPtr> headerList, Dictionary<NetworkId, List<NetworkId>> nestedMapping) { }

	public List<NetworkId> GetObjectsInAreaOfInterestForPlayer(PlayerRef player) { }

	public PhysicsScene GetPhysicsScene() { }

	public PhysicsScene2D GetPhysicsScene2D() { }

	public Nullable<int> GetPlayerActorId(PlayerRef player) { }

	public byte[] GetPlayerConnectionToken(PlayerRef player = null) { }

	public ConnectionType GetPlayerConnectionType(PlayerRef player) { }

	public NetworkObject GetPlayerObject(PlayerRef player) { }

	public double GetPlayerRtt(PlayerRef playerRef) { }

	public string GetPlayerUserId(PlayerRef player = null) { }

	public Nullable<NetworkInput> GetRawInputForPlayer(PlayerRef player) { }

	public Dictionary<PlayerRef, NetworkId> GetResumeSnapshotNetworkObjectPlayerObjects() { }

	[IteratorStateMachine(typeof(<GetResumeSnapshotNetworkObjects>d__5))]
	public IEnumerable<NetworkObject> GetResumeSnapshotNetworkObjects() { }

	[IteratorStateMachine(typeof(<GetResumeSnapshotNetworkSceneObjects>d__6))]
	public IEnumerable<ValueTuple<NetworkObject, NetworkObjectHeaderPtr>> GetResumeSnapshotNetworkSceneObjects() { }

	[Obsolete("No longer used")]
	public RpcTargetStatus GetRpcTargetStatus(PlayerRef target) { }

	public ValueTuple<double, double> GetRttToPhotonCloud() { }

	public static NetworkRunner GetRunnerForGameObject(GameObject gameObject) { }

	public static NetworkRunner GetRunnerForScene(Scene scene) { }

	public SceneRef GetSceneRef(GameObject gameObj) { }

	public SceneRef GetSceneRef(string sceneNameOrPath) { }

	private bool GetServerSnapshot(ref byte[] data, out Tick tick, out uint idCounter, out int length) { }

	public T GetSingleton() { }

	public bool HasAnyActiveConnections() { }

	public bool HasSingleton() { }

	internal Task<bool> Initialize(NetworkRunnerInitializeArgs args) { }

	private void InitializeNetworkObjectAssignRunner(NetworkObject instance, Nullable<NetworkObjectTypeId> typeId = null) { }

	private void InitializeNetworkObjectInstance(NetworkObjectMeta meta, NetworkObject instance, Nullable<PlayerRef> inputAuthority, AttachOptions options, Nullable<bool> masterClientObjectOverride) { }

	private void InitializeNetworkObjectState(NetworkObject instance) { }

	private void InitializeTempNetworkObjectInstance(NetworkObjectHeader* header, NetworkObject instance) { }

	public GameObject InstantiateInRunnerScene(GameObject original, Vector3 position, Quaternion rotation) { }

	public GameObject InstantiateInRunnerScene(GameObject original) { }

	public T InstantiateInRunnerScene(T original, Vector3 position, Quaternion rotation) { }

	public T InstantiateInRunnerScene(T original) { }

	private void InvokeAfterSpawnedCallback(NetworkObject instance) { }

	private void InvokeAfterUpdate() { }

	private void InvokeBeforeSpawnedCallbacks(NetworkObject instance, AttachOptions options, OnBeforeSpawned onBeforeSpawned) { }

	private void InvokeBeforeUpdate() { }

	internal void InvokeCustomAuthenticationResponse(Dictionary<string, object> data) { }

	internal void InvokeDespawnedCallback(NetworkObject instance, bool hasState) { }

	internal void InvokeFailedToResolveNetworkObject(NetworkId id) { }

	private void InvokeHostMigration(HostMigrationToken migrationToken) { }

	private void InvokeObjectAcquired(NetworkObject instance) { }

	internal void InvokeOnBeforeHitboxRegistration() { }

	internal void InvokeOnGameStartedCallback() { }

	public void InvokeSceneLoadDone(in SceneLoadDoneArgs info) { }

	public void InvokeSceneLoadStart(SceneRef sceneRef) { }

	internal void InvokeSessionListUpdated(List<SessionInfo> sessionList) { }

	private void InvokeSpawnedCallback(NetworkObject instance) { }

	private static bool IsAwakeAtInitialization(NetworkObject obj) { }

	public Nullable<bool> IsInterestedIn(NetworkObject obj, PlayerRef player) { }

	public bool IsPlayerCommitted(PlayerRef player) { }

	public bool IsPlayerValid(PlayerRef player) { }

	private static bool IsPreexistingAtInitialization(NetworkObject obj) { }

	[AsyncStateMachine(typeof(<JoinSessionLobby>d__481))]
	[DebuggerStepThrough]
	public Task<StartGameResult> JoinSessionLobby(SessionLobby sessionLobby, string lobbyID = null, AuthenticationValues authentication = null, FusionAppSettings customAppSettings = null, CancellationToken cancellationToken = null, bool useCachedRegions = null) { }

	public NetworkSceneAsyncOp LoadScene(SceneRef sceneRef, LoadSceneParameters parameters, bool setActiveOnLoad = null) { }

	public NetworkSceneAsyncOp LoadScene(SceneRef sceneRef, LoadSceneMode loadSceneMode = null, LocalPhysicsMode localPhysicsMode = null, bool setActiveOnLoad = null) { }

	public NetworkSceneAsyncOp LoadScene(string sceneName, LoadSceneMode loadSceneMode = null, LocalPhysicsMode localPhysicsMode = null, bool setActiveOnLoad = null) { }

	public NetworkSceneAsyncOp LoadScene(string sceneName, LoadSceneParameters parameters, bool setActiveOnLoad = null) { }

	public void MakeDontDestroyOnLoad(GameObject obj) { }

	public bool MoveGameObjectToSameScene(GameObject gameObj, GameObject other) { }

	public bool MoveGameObjectToScene(GameObject gameObj, SceneRef sceneRef) { }

	public void MoveToRunnerScene(GameObject instance, Nullable<SceneRef> targetSceneRef = null) { }

	public void MoveToRunnerScene(T component) { }

	private static AttachOptions NetworkObjectFlagsToAttachOptions(NetworkObjectRuntimeFlags flags) { }

	internal void OnApplicationQuit() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnRemoteSceneLoadCompleted(NetworkSceneAsyncOp asyncOp) { }

	private void OnRemoteSceneUnloadCompleted(NetworkSceneAsyncOp asyncOp) { }

	internal void OnRuntimeConfigReady() { }

	private void OnValidate() { }

	private void ProcessSpawnQueue() { }

	private void PromoteNewMasterClient(PlayerRef player) { }

	[AsyncStateMachine(typeof(<PushHostMigrationSnapshot>d__2))]
	[DebuggerStepThrough]
	public Task<bool> PushHostMigrationSnapshot() { }

	private void RegisterNetworkCallbacks() { }

	public int RegisterSceneObjects(SceneRef scene, NetworkObject[] objects, NetworkSceneLoadId loadId = null) { }

	public bool ReleaseStateAuthority(NetworkId id) { }

	[CompilerGenerated]
	public static void remove_DebugEvent(NetworkRunnerDebugEventDelegate value) { }

	[CompilerGenerated]
	public void remove_FailedToResolveNetworkObject(FailedToResolveNetworkObjectDelegate value) { }

	[CompilerGenerated]
	public void remove_ObjectAcquired(ObjectDelegate value) { }

	public void RemoveCallbacks(INetworkRunnerCallbacks[] callbacks) { }

	public void RemoveGlobal(SimulationBehaviour instance) { }

	private static bool RemoveInstance(NetworkRunner runner) { }

	internal void RemoveSimulationBehavior(SimulationBehaviour behaviour) { }

	public void RenderInternal() { }

	public void RequestMasterClientReassign() { }

	internal void RequestRejoin(PlayerRef playerRef, string sessionID) { }

	internal void RequestRejoinAllPlayers(string sessionID) { }

	public bool RequestStateAuthority(NetworkId id) { }

	[RuntimeInitializeOnLoadMethod(4)]
	private static void ResetAllSimulationStatics() { }

	internal static void ResetStatics() { }

	[IteratorStateMachine(typeof(<RunHostMigrationResume>d__13))]
	private IEnumerator RunHostMigrationResume(NetworkRunnerInitializeArgs args) { }

	private void SceneInfoSyncSceneManager(NetworkSceneInfoChangeSource changeSource, ref NetworkSceneInfo sceneInfo, ref NetworkSceneInfo prevInfo) { }

	private void SceneInfoUpdate() { }

	private bool SendHostMigrationClear() { }

	internal Task<bool> SendHostMigrationSnapshot() { }

	public void SendReliableDataToPlayer(PlayerRef player, ReliableKey key, ReadOnlySpan<byte> data) { }

	public void SendReliableDataToServer(ReliableKey key, ReadOnlySpan<byte> data) { }

	public static void set_CloudConnectionLostCurrentMode(CloudConnectionLostMode value) { }

	[CompilerGenerated]
	private void set_FixedUpdateCount(int value) { }

	[CompilerGenerated]
	private void set_GameMode(GameMode value) { }

	[CompilerGenerated]
	private void set_LobbyInfo(LobbyInfo value) { }

	public void set_ProvideInput(bool value) { }

	public void set_ReliableDataSendRate(int value) { }

	[CompilerGenerated]
	private void set_SessionInfo(SessionInfo value) { }

	[Obsolete("Use InterestManagementConfig instead.")]
	public void SetAreaOfInterestCellSize(int size) { }

	[Obsolete("Use InterestManagementConfig instead.")]
	public void SetAreaOfInterestGrid(int x, int y, int z) { }

	private void SetBehaviourReplicateTo(NetworkBehaviour behaviour, SimulationConnection sc, bool replicate, bool forceCreate) { }

	public void SetBehaviourReplicateTo(NetworkBehaviour behaviour, PlayerRef player, bool replicate) { }

	public void SetBehaviourReplicateToAll(NetworkBehaviour behaviour, bool replicate) { }

	private void SetHostMigrationBandwidth(int bytePerSecond) { }

	private void SetInitializationDone(NetworkRunnerInitializeArgs args) { }

	public bool SetIsSimulated(NetworkObject obj, bool simulate) { }

	public void SetMasterClient(PlayerRef player) { }

	public void SetPlayerAlwaysInterested(PlayerRef player, NetworkObject networkObject, bool alwaysInterested) { }

	public void SetPlayerObject(PlayerRef player, NetworkObject networkObject) { }

	public void SetSimulateMultiPeerPhysics(bool value) { }

	internal void SetupEncryption(EncryptionToken token) { }

	internal void SetupHostMigration(HostMigration hostMigration) { }

	internal static NetworkProjectConfig SetupNetworkProjectConfig(NetworkRunnerInitializeArgs args) { }

	public Task Shutdown(bool destroyGameObject = null, ShutdownReason shutdownReason = null, bool forceShutdownProcedure = null) { }

	[EditorButton("Shutdown", 0, 0, False)]
	internal void ShutdownAction() { }

	[AsyncStateMachine(typeof(<ShutdownAndBuildResult>d__487))]
	[DebuggerStepThrough]
	private Task<StartGameResult> ShutdownAndBuildResult(Exception e) { }

	private void SimulatePhysicsScenes(float fixedDeltaTime) { }

	public void SinglePlayerContinue() { }

	public void SinglePlayerPause() { }

	public void SinglePlayerPause(bool paused) { }

	public NetworkObject Spawn(NetworkObjectGuid prefabGuid, Nullable<Vector3> position = null, Nullable<Quaternion> rotation = null, Nullable<PlayerRef> inputAuthority = null, OnBeforeSpawned onBeforeSpawned = null, NetworkSpawnFlags flags = null) { }

	public NetworkObject Spawn(NetworkPrefabId typeId, Nullable<Vector3> position = null, Nullable<Quaternion> rotation = null, Nullable<PlayerRef> inputAuthority = null, OnBeforeSpawned onBeforeSpawned = null, NetworkSpawnFlags flags = null) { }

	public NetworkObject Spawn(NetworkPrefabRef prefabRef, Nullable<Vector3> position = null, Nullable<Quaternion> rotation = null, Nullable<PlayerRef> inputAuthority = null, OnBeforeSpawned onBeforeSpawned = null, NetworkSpawnFlags flags = null) { }

	public NetworkObject Spawn(NetworkObject prefab, Nullable<Vector3> position = null, Nullable<Quaternion> rotation = null, Nullable<PlayerRef> inputAuthority = null, OnBeforeSpawned onBeforeSpawned = null, NetworkSpawnFlags flags = null) { }

	public NetworkObject Spawn(GameObject prefab, Nullable<Vector3> position = null, Nullable<Quaternion> rotation = null, Nullable<PlayerRef> inputAuthority = null, OnBeforeSpawned onBeforeSpawned = null, NetworkSpawnFlags flags = null) { }

	public T Spawn(T prefab, Nullable<Vector3> position = null, Nullable<Quaternion> rotation = null, Nullable<PlayerRef> inputAuthority = null, OnBeforeSpawned onBeforeSpawned = null, NetworkSpawnFlags flags = null) { }

	public NetworkObject Spawn(string nameOrPath, Nullable<Vector3> position = null, Nullable<Quaternion> rotation = null, Nullable<PlayerRef> inputAuthority = null, OnBeforeSpawned onBeforeSpawned = null, NetworkSpawnFlags flags = null) { }

	public NetworkSpawnOp SpawnAsync(NetworkPrefabId typeId, Nullable<Vector3> position = null, Nullable<Quaternion> rotation = null, Nullable<PlayerRef> inputAuthority = null, OnBeforeSpawned onBeforeSpawned = null, NetworkSpawnFlags flags = null, NetworkObjectSpawnDelegate onCompleted = null) { }

	public NetworkSpawnOp SpawnAsync(NetworkObjectGuid prefabGuid, Nullable<Vector3> position = null, Nullable<Quaternion> rotation = null, Nullable<PlayerRef> inputAuthority = null, OnBeforeSpawned onBeforeSpawned = null, NetworkSpawnFlags flags = null, NetworkObjectSpawnDelegate onCompleted = null) { }

	public NetworkSpawnOp SpawnAsync(string nameOrPath, Nullable<Vector3> position = null, Nullable<Quaternion> rotation = null, Nullable<PlayerRef> inputAuthority = null, OnBeforeSpawned onBeforeSpawned = null, NetworkSpawnFlags flags = null, NetworkObjectSpawnDelegate onCompleted = null) { }

	public NetworkSpawnOp SpawnAsync(NetworkPrefabRef prefabRef, Nullable<Vector3> position = null, Nullable<Quaternion> rotation = null, Nullable<PlayerRef> inputAuthority = null, OnBeforeSpawned onBeforeSpawned = null, NetworkSpawnFlags flags = null, NetworkObjectSpawnDelegate onCompleted = null) { }

	public NetworkSpawnOp SpawnAsync(NetworkObject prefab, Nullable<Vector3> position = null, Nullable<Quaternion> rotation = null, Nullable<PlayerRef> inputAuthority = null, OnBeforeSpawned onBeforeSpawned = null, NetworkSpawnFlags flags = null, NetworkObjectSpawnDelegate onCompleted = null) { }

	public NetworkSpawnOp SpawnAsync(T prefab, Nullable<Vector3> position = null, Nullable<Quaternion> rotation = null, Nullable<PlayerRef> inputAuthority = null, OnBeforeSpawned onBeforeSpawned = null, NetworkSpawnFlags flags = null, NetworkObjectSpawnDelegate onCompleted = null) { }

	public NetworkSpawnOp SpawnAsync(GameObject prefab, Nullable<Vector3> position = null, Nullable<Quaternion> rotation = null, Nullable<PlayerRef> inputAuthority = null, OnBeforeSpawned onBeforeSpawned = null, NetworkSpawnFlags flags = null, NetworkObjectSpawnDelegate onCompleted = null) { }

	private NetworkSpawnOp SpawnInternal(in SpawnArgs args) { }

	public Task<StartGameResult> StartGame(StartGameArgs args) { }

	[AsyncStateMachine(typeof(<StartGameModeCloud>d__486))]
	[DebuggerStepThrough]
	private Task<StartGameResult> StartGameModeCloud(StartGameArgs args) { }

	[AsyncStateMachine(typeof(<StartGameModeSinglePlayer>d__485))]
	[DebuggerStepThrough]
	private Task<StartGameResult> StartGameModeSinglePlayer(StartGameArgs args) { }

	internal void StartHostMigration(Snapshot snapshot = null) { }

	private CreateInstanceResult TryAcquireInstance(NetworkObjectTypeId typeId, NetworkObjectMeta meta, out NetworkObject result, bool synchronous = null, bool dontDestroyOnLoad = null) { }

	public bool TryFindBehaviour(NetworkBehaviourId behaviourId, out NetworkBehaviour behaviour) { }

	public bool TryFindBehaviour(NetworkBehaviourId id, out T behaviour) { }

	[ContractAnnotation("=> true, networkObject: notnull; => false, networkObject: null")]
	public bool TryFindObject(NetworkId objectId, out NetworkObject networkObject) { }

	public bool TryGetBehaviourStatistics(Type behaviourType, out BehaviourStatisticsSnapshot behaviourStatisticsSnapshot) { }

	public bool TryGetFusionStatistics(out FusionStatisticsManager statisticsManager) { }

	public bool TryGetInputForPlayer(PlayerRef player, out T input) { }

	private bool TryGetInterfaceWithDefaultType(string defaultTypeName, out T result) { }

	public T TryGetNetworkedBehaviourFromNetworkedObjectRef(NetworkId networkId) { }

	public NetworkBehaviourId TryGetNetworkedBehaviourId(NetworkBehaviour behaviour) { }

	public NetworkId TryGetObjectRefFromNetworkedBehaviour(NetworkBehaviour behaviour) { }

	public bool TryGetPhysicsInfo(out NetworkPhysicsInfo info) { }

	public bool TryGetPlayerObject(PlayerRef player, out NetworkObject networkObject) { }

	internal static bool TryGetPrettyRunnerName(StringBuilder output, NetworkRunner runner) { }

	public bool TryGetSceneInfo(out NetworkSceneInfo sceneInfo) { }

	public bool TrySetPhysicsInfo(NetworkPhysicsInfo info) { }

	public NetworkSpawnStatus TrySpawn(NetworkObject prefab, out NetworkObject obj, Nullable<Vector3> position = null, Nullable<Quaternion> rotation = null, Nullable<PlayerRef> inputAuthority = null, OnBeforeSpawned onBeforeSpawned = null, NetworkSpawnFlags flags = null) { }

	public NetworkSpawnStatus TrySpawn(T prefab, out T obj, Nullable<Vector3> position = null, Nullable<Quaternion> rotation = null, Nullable<PlayerRef> inputAuthority = null, OnBeforeSpawned onBeforeSpawned = null, NetworkSpawnFlags flags = null) { }

	public NetworkSpawnStatus TrySpawn(GameObject prefab, out NetworkObject obj, Nullable<Vector3> position = null, Nullable<Quaternion> rotation = null, Nullable<PlayerRef> inputAuthority = null, OnBeforeSpawned onBeforeSpawned = null, NetworkSpawnFlags flags = null) { }

	public NetworkSpawnStatus TrySpawn(NetworkPrefabRef prefabRef, out NetworkObject obj, Nullable<Vector3> position = null, Nullable<Quaternion> rotation = null, Nullable<PlayerRef> inputAuthority = null, OnBeforeSpawned onBeforeSpawned = null, NetworkSpawnFlags flags = null) { }

	public NetworkSpawnStatus TrySpawn(string nameOrPath, out NetworkObject obj, Nullable<Vector3> position = null, Nullable<Quaternion> rotation = null, Nullable<PlayerRef> inputAuthority = null, OnBeforeSpawned onBeforeSpawned = null, NetworkSpawnFlags flags = null) { }

	public NetworkSpawnStatus TrySpawn(NetworkObjectGuid prefabGuid, out NetworkObject obj, Nullable<Vector3> position = null, Nullable<Quaternion> rotation = null, Nullable<PlayerRef> inputAuthority = null, OnBeforeSpawned onBeforeSpawned = null, NetworkSpawnFlags flags = null) { }

	public NetworkSpawnStatus TrySpawn(NetworkPrefabId typeId, out NetworkObject obj, Nullable<Vector3> position = null, Nullable<Quaternion> rotation = null, Nullable<PlayerRef> inputAuthority = null, OnBeforeSpawned onBeforeSpawned = null, NetworkSpawnFlags flags = null) { }

	private void UnityPreInitialize(NetworkObjectMeta meta, AttachOptions options) { }

	public NetworkSceneAsyncOp UnloadScene(string sceneName) { }

	public NetworkSceneAsyncOp UnloadScene(SceneRef sceneRef) { }

	private void Update() { }

	public void UpdateInternal(double dt) { }

	private SceneRef ValidateSceneName(string sceneName) { }

	private NetworkSceneAsyncOp ValidateSceneOp(NetworkSceneAsyncOp op) { }

	private SceneRef ValidateSceneRef(SceneRef sceneRef) { }

	private bool VerifyBakedData(NetworkObject obj) { }

}

