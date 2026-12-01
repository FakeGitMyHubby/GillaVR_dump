namespace Fusion;

public class FusionBootstrap : Behaviour
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<NetworkRunner> <>9__59_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <StartWithClients>b__59_0(NetworkRunner runner) { }

	}

	private sealed class <StartClients>d__64 : List<GlyphPairAdjustmentRecord>, T, List<GlyphPairAdjustmentRecord>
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
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 8
		}

		public <StartClients>d__64(int <>1__state) { }

		private bool MoveNext() { }

		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	private sealed class <StartWithClients>d__59 : T, List<GlyphPairAdjustmentRecord>, T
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
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 8
		}

		public <StartWithClients>d__59(int <>1__state) { }

		private bool MoveNext() { }

		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	private class RunnerVisibility
	{
		private bool <IsVisible>k__BackingField; //Field offset: 0x10
		public LinkedList<RunnerVisibilityLink> Nodes; //Field offset: 0x18

		public bool IsVisible
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public RunnerVisibility() { }

		public bool get_IsVisible() { }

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

		private static void ResetStaticFields() { }

	}

	public enum StartModes : int
	{
		UserInterface = null,
		Automatic = null,
		Manual = null,
	}

	private static string _initialScenePath; //Field offset: 0x0
	public NetworkRunner RunnerPrefab; //Field offset: 0x20
	public StartModes StartMode; //Field offset: 0x28
	public GameMode AutoStartAs; //Field offset: 0x2C
	public bool AutoHideGUI; //Field offset: 0x30
	public int AutoClients; //Field offset: 0x34
	public float ClientStartDelay; //Field offset: 0x38
	public ushort ServerPort; //Field offset: 0x3C
	public string DefaultRoomName; //Field offset: 0x40
	private NetworkRunner _server; //Field offset: 0x48
	public string InitialScenePath; //Field offset: 0x50
	protected Stage _currentStage; //Field offset: 0x58
	public bool AutoConnectVirtualInstances; //Field offset: 0x5C
	public float VirtualInstanceConnectDelay; //Field offset: 0x60
	private int <LastCreatedClientIndex>k__BackingField; //Field offset: 0x64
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
		 get { } //Length: 8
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
		 get { } //Length: 8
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

	public void AddClient() { }

	public void AddSharedClient() { }

	private void FixedUpdate() { }

	protected bool get_CanAddClients() { }

	protected bool get_CanAddSharedClients() { }

	public GameMode get_CurrentServerMode() { }

	public Stage get_CurrentStage() { }

	private static bool get_IsMPPMEnabled() { }

	protected bool get_IsShutdown() { }

	protected bool get_IsShutdownAndMultiPeer() { }

	public int get_LastCreatedClientIndex() { }

	public bool get_ShouldShowGUI() { }

	protected bool get_ShowAutoClients() { }

	protected bool get_UsingMultiPeerMode() { }

	protected virtual Task InitializeNetworkRunner(NetworkRunner runner, GameMode gameMode, NetAddress address, SceneRef scene, Action<NetworkRunner> onGameStarted, INetworkRunnerUpdater updater = null) { }

	private static void ResetStaticFields() { }

	internal void set_CurrentServerMode(GameMode value) { }

	internal void set_CurrentStage(Stage value) { }

	internal void set_LastCreatedClientIndex(int value) { }

	protected void ShowUserInterface() { }

	public void Shutdown() { }

	public void ShutdownAll() { }

	protected virtual void Start() { }

	public virtual void StartAutoClient() { }

	public virtual void StartClient() { }

	protected IEnumerator StartClients(int clientCount, GameMode serverMode, SceneRef sceneRef = null) { }

	public virtual void StartHost() { }

	public void StartHostPlusClients() { }

	public void StartHostPlusClients(int clientCount) { }

	public void StartMultipleAutoClients(int clientCount) { }

	public void StartMultipleClients(int clientCount) { }

	public void StartMultipleSharedClients(int clientCount) { }

	public virtual void StartServer() { }

	public virtual void StartServerPlusClients() { }

	public virtual void StartServerPlusClients(int clientCount) { }

	public virtual void StartSharedClient() { }

	public virtual void StartSinglePlayer() { }

	protected IEnumerator StartWithClients(GameMode serverMode, SceneRef sceneRef, int clientCount) { }

	protected IEnumerator StartWithMppmVirtualInstance() { }

	private bool TryGetSceneRef(out SceneRef sceneRef) { }

	private void Update() { }

}

