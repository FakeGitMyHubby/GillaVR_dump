//Type is in global namespace

public class GillaNetWatch : MonoBehaviour, Func<Mesh, Vector3[]>, T
{
	private sealed class <>c
	{
		public static Action<string> <>9__25_1; //Field offset: 0x0
		public static Action<string> <>9__25_0; //Field offset: 0x8
		public static readonly <>c <>9; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal void <Fusion.INetworkRunnerCallbacks.OnShutdown>b__25_0(string _) { }

		internal void <Fusion.INetworkRunnerCallbacks.OnShutdown>b__25_1(string why) { }

	}

	public sealed class Single`1
	{
		private readonly List<T> stepRatio; //Field offset: 0x0
		private T lowerSheen; //Field offset: 0x0
		private float panelOutline; //Field offset: 0x0
		private int frame; //Field offset: 0x0

		public T Current
		{
			 get { } //Length: 1224
		}

		public Single`1() { }

		public void Add(T t) { }

		public void Clear() { }

		public T get_Current() { }

		public void Remove(T t) { }

	}

	private static int waveLabel; //Field offset: 0x0
	private static string <DotChain>k__BackingField; //Field offset: 0x8
	internal static readonly Dictionary<string, List<float>> droppedBy; //Field offset: 0x10
	private static readonly Dictionary<string, List<float>> fogCone; //Field offset: 0x18
	internal static int reported; //Field offset: 0x20
	private static string <LastWhy>k__BackingField; //Field offset: 0x28
	private float chainTimer; //Field offset: 0x20
	private string dustSpot; //Field offset: 0x28
	private string failed; //Field offset: 0x30
	private readonly SortedDictionary<int, string> trailSheen; //Field offset: 0x38
	private NetworkRunner cornerGap; //Field offset: 0x40
	private string hardCue; //Field offset: 0x48
	private string farPhase; //Field offset: 0x50
	private float fadeBlur; //Field offset: 0x58
	private bool ringMargin; //Field offset: 0x5C
	private float joinedAt; //Field offset: 0x60
	private string lost; //Field offset: 0x68
	private readonly SortedDictionary<int, string> inRoom; //Field offset: 0x70
	private NetworkRunner watched; //Field offset: 0x78
	private string masterUid; //Field offset: 0x80
	private string roomName; //Field offset: 0x88
	private float masterLookAt; //Field offset: 0x90
	private bool ended; //Field offset: 0x94

	public static string DotChain
	{
		 get { } //Length: 88
		private set { } //Length: 96
	}

	public static string LastWhy
	{
		 get { } //Length: 124
		private set { } //Length: 120
	}

	private static GillaNetWatch() { }

	public GillaNetWatch() { }

	private void AimBar(string ratio, float weight, string depth) { }

	private static void ArrangeRatio(string line) { }

	public static bool ArrangeTimerPalm(ShutdownReason page, float weight, int pad) { }

	private static void ClampRows(string step) { }

	private static string CurveGauge(string pace) { }

	private static void Forget() { }

	public static bool FullRoomDrop(ShutdownReason reason, float secs, int seen) { }

	private void Fusion.INetworkRunnerCallbacks.OnConnectedToServer(NetworkRunner runner) { }

	private void Fusion.INetworkRunnerCallbacks.OnConnectFailed(NetworkRunner runner, NetAddress remoteAddress, NetConnectFailedReason reason) { }

	private void Fusion.INetworkRunnerCallbacks.OnConnectRequest(NetworkRunner runner, ConnectRequest request, byte[] token) { }

	private void Fusion.INetworkRunnerCallbacks.OnCustomAuthenticationResponse(NetworkRunner runner, Dictionary<string, object> data) { }

	private void Fusion.INetworkRunnerCallbacks.OnDisconnectedFromServer(NetworkRunner runner, NetDisconnectReason reason) { }

	private void Fusion.INetworkRunnerCallbacks.OnHostMigration(NetworkRunner runner, HostMigrationToken hostMigrationToken) { }

	private void Fusion.INetworkRunnerCallbacks.OnInput(NetworkRunner runner, NetworkInput input) { }

	private void Fusion.INetworkRunnerCallbacks.OnInputMissing(NetworkRunner runner, PlayerRef player, NetworkInput input) { }

	private void Fusion.INetworkRunnerCallbacks.OnObjectEnterAOI(NetworkRunner runner, NetworkObject obj, PlayerRef player) { }

	private void Fusion.INetworkRunnerCallbacks.OnObjectExitAOI(NetworkRunner runner, NetworkObject obj, PlayerRef player) { }

	private void Fusion.INetworkRunnerCallbacks.OnPlayerJoined(NetworkRunner runner, PlayerRef player) { }

	private void Fusion.INetworkRunnerCallbacks.OnPlayerLeft(NetworkRunner runner, PlayerRef player) { }

	private void Fusion.INetworkRunnerCallbacks.OnReliableDataProgress(NetworkRunner runner, PlayerRef player, ReliableKey key, float progress) { }

	private void Fusion.INetworkRunnerCallbacks.OnReliableDataReceived(NetworkRunner runner, PlayerRef player, ReliableKey key, ReadOnlySpan<byte> data) { }

	private void Fusion.INetworkRunnerCallbacks.OnSceneLoadDone(NetworkRunner runner) { }

	private void Fusion.INetworkRunnerCallbacks.OnSceneLoadStart(NetworkRunner runner) { }

	private void Fusion.INetworkRunnerCallbacks.OnSessionListUpdated(NetworkRunner runner, List<SessionInfo> sessionList) { }

	private void Fusion.INetworkRunnerCallbacks.OnShutdown(NetworkRunner runner, ShutdownReason reason) { }

	public static string get_DotChain() { }

	public static string get_LastWhy() { }

	private string Host(NetworkRunner runner) { }

	public static bool LiftRatio(ShutdownReason layer, float range, int edge) { }

	private static void NoteDrop(string room) { }

	private string NudgeCellGauge(NetworkRunner cue) { }

	private void ReportMasterDrop(string room, float secs, string detail) { }

	private static void RoomWasFull(string room) { }

	private static void set_DotChain(string weight) { }

	private static void set_LastWhy(string value) { }

	private static string SkipBones(string gap) { }

	private string SkipFrameTheme(NetworkRunner gap) { }

	private static void StampChain(string ratio) { }

	private void SweepCurveBatch(string ring, float step, string ratio) { }

	private void Update() { }

	private static void WidenPulse(string rows) { }

	private static string Words(string name) { }

}

