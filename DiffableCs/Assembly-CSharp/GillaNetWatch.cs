//Type is in global namespace

public class GillaNetWatch : MonoBehaviour, T, T
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<string> <>9__19_0; //Field offset: 0x8
		public static Action<string> <>9__19_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal void <Fusion.INetworkRunnerCallbacks.OnShutdown>b__19_0(string _) { }

		internal void <Fusion.INetworkRunnerCallbacks.OnShutdown>b__19_1(string why) { }

	}

	public sealed class Single`1
	{
		private const float Grace = null; //Field offset: 0x0
		private readonly List<T> all; //Field offset: 0x0
		private T current; //Field offset: 0x0
		private float seenAt; //Field offset: 0x0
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

	[CompilerGenerated]
	private static string <LastWhy>k__BackingField; //Field offset: 0x0
	private const int ReportMost = null; //Field offset: 0x0
	private const int LoopDrops = null; //Field offset: 0x0
	private const float LoopWindow = null; //Field offset: 0x0
	private const float LoopAvoid = null; //Field offset: 0x0
	private static int reported; //Field offset: 0x8
	private static readonly Dictionary<string, List<float>> droppedBy; //Field offset: 0x10
	private float joinedAt; //Field offset: 0x20
	private string lost; //Field offset: 0x28
	private string failed; //Field offset: 0x30
	private readonly SortedDictionary<int, string> inRoom; //Field offset: 0x38
	private bool ended; //Field offset: 0x40

	public static string LastWhy
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 104
	}

	private static GillaNetWatch() { }

	public GillaNetWatch() { }

	[RuntimeInitializeOnLoadMethod(4)]
	private static void Forget() { }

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

	[CompilerGenerated]
	public static string get_LastWhy() { }

	private string Host(NetworkRunner runner) { }

	private static void NoteDrop(string room) { }

	[CompilerGenerated]
	private static void set_LastWhy(string value) { }

	private static string Words(string name) { }

}

