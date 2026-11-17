namespace Fusion;

[AddComponentMenu("Fusion/Fusion Bootstrap")]
[DisallowMultipleComponent]
[ScriptHelp(BackColor = 7)]
public class FusionBootstrap : Behaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<NetworkRunner> <>9__59_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <StartWithClients>b__59_0(NetworkRunner runner) { }

	}

	[CompilerGenerated]
	private sealed class <StartClients>d__64 : T, Func<InputEventPtr, InputControl>, T
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public FusionBootstrap <>4__this; //Field offset: 0x20
		public GameMode serverMode; //Field offset: 0x28
		public SceneRef sceneRef; //Field offset: 0x2C
		public int clientCount; //Field offset: 0x30
		private List<Task> <clientTasks>5__2; //Field offset: 0x38
		private Task <clientsStartTask>5__3; //Field offset: 0x40
		private int <i>5__4; //Field offset: 0x48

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
		public <StartClients>d__64(int <>1__state) { }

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
	private sealed class <StartWithClients>d__59 : Func<LckServiceProvider, INativeAudioPlayer>, T, Func<MarkToBaseAdjustmentRecord, uint>
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public FusionBootstrap <>4__this; //Field offset: 0x20
		public GameMode serverMode; //Field offset: 0x28
		public int clientCount; //Field offset: 0x2C
		public SceneRef sceneRef; //Field offset: 0x30
		private Task <serverTask>5__2; //Field offset: 0x38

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
		public <StartWithClients>d__59(int <>1__state) { }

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

	private class RunnerVisibility
	{
		[CompilerGenerated]
		private bool <IsVisible>k__BackingField; //Field offset: 0x10
		public LinkedList<RunnerVisibilityLink> Nodes; //Field offset: 0x18

		public bool IsVisible
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			 set { } //Length: 8
		}

		public RunnerVisibility() { }

		[CompilerGenerated]
		public bool get_IsVisible() { }

		[CompilerGenerated]
		public void set_IsVisible(bool value) { }

	}

	public enum Stage : int
	{
		Disconnected = null,
		StartingUp = null,
		UnloadOriginalScene = null,
		ConnectingServer = null,
		ConnectingClients = null,
		AllConnected = null,
	}

	private class StartCommand : FusionMppmCommand
	{
		public static StartCommand Instance; //Field offset: 0x0
		public string RoomName; //Field offset: 0x10
		public SceneRef InitialScene; //Field offset: 0x18
		public int ClientCount; //Field offset: 0x1C
		public bool IsShared; //Field offset: 0x20

		public StartCommand() { }

		public override void Execute() { }

		[RuntimeInitializeOnLoadMethod(4)]
		private static void ResetStaticFields() { }

	}

	public enum StartModes : int
	{
		UserInterface = null,
		Automatic = null,
		Manual = null,
	}

	private static string _initialScenePath; //Field offset: 0x0
	[InlineHelp]
	[WarnIf("RunnerPrefab", False, "No RunnerPrefab supplied. Will search for a NetworkRunner in the scene at startup.", 0)]
	public NetworkRunner RunnerPrefab; //Field offset: 0x20
	[InlineHelp]
	[WarnIf("StartMode", 2, "Start network by calling the methods StartHost(), StartServer(), StartClient(), StartHostPlusClients(), or StartServerPlusClients()", 0)]
	public StartModes StartMode; //Field offset: 0x28
	[DrawIf("StartMode", 1, 0, 0, Hide = True)]
	[FormerlySerializedAs("Server")]
	[InlineHelp]
	public GameMode AutoStartAs; //Field offset: 0x2C
	[DrawIf("StartMode", 0, 0, 0, Hide = True)]
	[InlineHelp]
	public bool AutoHideGUI; //Field offset: 0x30
	[DrawIf("ShowAutoClients", Hide = True)]
	[InlineHelp]
	public int AutoClients; //Field offset: 0x34
	[InlineHelp]
	public float ClientStartDelay; //Field offset: 0x38
	[InlineHelp]
	public ushort ServerPort; //Field offset: 0x3C
	[InlineHelp]
	public string DefaultRoomName; //Field offset: 0x40
	private NetworkRunner _server; //Field offset: 0x48
	[InlineHelp]
	[ScenePath]
	public string InitialScenePath; //Field offset: 0x50
	[InlineHelp]
	[ReadOnly]
	[SerializeField]
	protected Stage _currentStage; //Field offset: 0x58
	[DrawIf("IsMPPMEnabled", True, 0, 0)]
	[Header("Multiplayer Play Mode")]
	public bool AutoConnectVirtualInstances; //Field offset: 0x5C
	[DrawIf("IsMPPMEnabled", True, 0, 0)]
	public float VirtualInstanceConnectDelay; //Field offset: 0x60
	[CompilerGenerated]
	private int <LastCreatedClientIndex>k__BackingField; //Field offset: 0x64
	[CompilerGenerated]
	private GameMode <CurrentServerMode>k__BackingField; //Field offset: 0x68

	protected bool CanAddClients
	{
		 get { } //Length: 36
	}

	protected bool CanAddSharedClients
	{
		 get { } //Length: 36
	}

	public GameMode CurrentServerMode
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	public Stage CurrentStage
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	private static bool IsMPPMEnabled
	{
		 get { } //Length: 80
	}

	protected bool IsShutdown
	{
		 get { } //Length: 16
	}

	protected bool IsShutdownAndMultiPeer
	{
		 get { } //Length: 56
	}

	public int LastCreatedClientIndex
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	public bool ShouldShowGUI
	{
		 get { } //Length: 116
	}

	protected bool ShowAutoClients
	{
		 get { } //Length: 88
	}

	protected bool UsingMultiPeerMode
	{
		 get { } //Length: 40
	}

	public FusionBootstrap() { }

	public Task AddClient(GameMode serverMode, SceneRef sceneRef) { }

	[DrawIf("CanAddClients", Hide = True)]
	[EditorButton("Add Additional Client", 0, 0, False)]
	public void AddClient() { }

	[DrawIf("CanAddSharedClients", Hide = True)]
	[EditorButton("Add Additional Shared Client", 0, 0, False)]
	public void AddSharedClient() { }

	private void FixedUpdate() { }

	protected bool get_CanAddClients() { }

	protected bool get_CanAddSharedClients() { }

	[CompilerGenerated]
	public GameMode get_CurrentServerMode() { }

	public Stage get_CurrentStage() { }

	private static bool get_IsMPPMEnabled() { }

	protected bool get_IsShutdown() { }

	protected bool get_IsShutdownAndMultiPeer() { }

	[CompilerGenerated]
	public int get_LastCreatedClientIndex() { }

	public bool get_ShouldShowGUI() { }

	protected bool get_ShowAutoClients() { }

	protected bool get_UsingMultiPeerMode() { }

	protected virtual Task InitializeNetworkRunner(NetworkRunner runner, GameMode gameMode, NetAddress address, SceneRef scene, Action<NetworkRunner> onGameStarted, INetworkRunnerUpdater updater = null) { }

	[RuntimeInitializeOnLoadMethod(4)]
	private static void ResetStaticFields() { }

	[CompilerGenerated]
	internal void set_CurrentServerMode(GameMode value) { }

	internal void set_CurrentStage(Stage value) { }

	[CompilerGenerated]
	internal void set_LastCreatedClientIndex(int value) { }

	protected void ShowUserInterface() { }

	[DrawIf("CurrentStage", Hide = True)]
	[EditorButton(0, 0, False)]
	public void Shutdown() { }

	public void ShutdownAll() { }

	protected virtual void Start() { }

	[DrawIf("IsShutdown", Hide = True)]
	[EditorButton("Start Auto Host Or Client", 0, 0, False)]
	public virtual void StartAutoClient() { }

	[DrawIf("IsShutdown", Hide = True)]
	[EditorButton(0, 0, False)]
	public virtual void StartClient() { }

	[IteratorStateMachine(typeof(<StartClients>d__64))]
	protected IEnumerator StartClients(int clientCount, GameMode serverMode, SceneRef sceneRef = null) { }

	[DrawIf("IsShutdown", Hide = True)]
	[EditorButton(0, 0, False)]
	public virtual void StartHost() { }

	[DrawIf("IsShutdown", Hide = True)]
	[EditorButton(0, 0, False)]
	public void StartHostPlusClients() { }

	public void StartHostPlusClients(int clientCount) { }

	public void StartMultipleAutoClients(int clientCount) { }

	public void StartMultipleClients(int clientCount) { }

	public void StartMultipleSharedClients(int clientCount) { }

	[DrawIf("IsShutdown", Hide = True)]
	[EditorButton(0, 0, False)]
	public virtual void StartServer() { }

	[DrawIf("IsShutdown", Hide = True)]
	[EditorButton(0, 0, False)]
	public virtual void StartServerPlusClients() { }

	public virtual void StartServerPlusClients(int clientCount) { }

	[DrawIf("IsShutdown", Hide = True)]
	[EditorButton(0, 0, False)]
	public virtual void StartSharedClient() { }

	[DrawIf("IsShutdown", Hide = True)]
	[EditorButton(0, 0, False)]
	public virtual void StartSinglePlayer() { }

	[IteratorStateMachine(typeof(<StartWithClients>d__59))]
	protected IEnumerator StartWithClients(GameMode serverMode, SceneRef sceneRef, int clientCount) { }

	[IteratorStateMachine(typeof(<StartWithMppmVirtualInstance>d__60))]
	protected IEnumerator StartWithMppmVirtualInstance() { }

	private bool TryGetSceneRef(out SceneRef sceneRef) { }

	private void Update() { }

}

