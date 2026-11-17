namespace Photon.Voice.Fusion;

[AddComponentMenu("Photon Voice/Fusion/Fusion Voice Client")]
[RequireComponent(typeof(NetworkRunner))]
public class FusionVoiceClient : VoiceFollowClient, IEquatable<Mask256>, T
{
	private const byte FusionNetworkIdTypeCode = null; //Field offset: 0x0
	private static byte[] memCompressedUInt64; //Field offset: 0x0
	private NetworkRunner networkRunner; //Field offset: 0xE0
	private EnterRoomParams voiceRoomParams; //Field offset: 0xE8
	private bool voiceFollowClientStarted; //Field offset: 0xF0
	[SerializeField]
	public bool UseFusionAppSettings; //Field offset: 0xF1
	[SerializeField]
	public bool UseFusionAuthValues; //Field offset: 0xF2
	private string fusionOfflineVoiceRoomName; //Field offset: 0xF8

	private string FusionOfflineVoiceRoomName
	{
		 get { } //Length: 164
	}

	protected override bool LeaderInRoom
	{
		 get { } //Length: 36
	}

	protected override bool LeaderOfflineMode
	{
		 get { } //Length: 32
	}

	private static FusionVoiceClient() { }

	public FusionVoiceClient() { }

	protected override void Awake() { }

	protected override bool ConnectVoice() { }

	private static object DeserializeFusionNetworkId(StreamBuffer instream, short length) { }

	private void Fusion.INetworkRunnerCallbacks.OnConnectedToServer(NetworkRunner runner) { }

	private void Fusion.INetworkRunnerCallbacks.OnConnectFailed(NetworkRunner runner, NetAddress remoteAddress, NetConnectFailedReason reason) { }

	private void Fusion.INetworkRunnerCallbacks.OnConnectRequest(NetworkRunner runner, ConnectRequest request, byte[] token) { }

	private void Fusion.INetworkRunnerCallbacks.OnCustomAuthenticationResponse(NetworkRunner runner, Dictionary<string, object> data) { }

	private void Fusion.INetworkRunnerCallbacks.OnDisconnectedFromServer(NetworkRunner runner, NetDisconnectReason reason) { }

	private void Fusion.INetworkRunnerCallbacks.OnHostMigration(NetworkRunner runner, HostMigrationToken hostMigrationToken) { }

	private void Fusion.INetworkRunnerCallbacks.OnInput(NetworkRunner runner, NetworkInput input) { }

	private void Fusion.INetworkRunnerCallbacks.OnInputMissing(NetworkRunner runner, PlayerRef player, NetworkInput input) { }

	private void Fusion.INetworkRunnerCallbacks.OnPlayerJoined(NetworkRunner runner, PlayerRef player) { }

	private void Fusion.INetworkRunnerCallbacks.OnPlayerLeft(NetworkRunner runner, PlayerRef player) { }

	private void Fusion.INetworkRunnerCallbacks.OnReliableDataProgress(NetworkRunner runner, PlayerRef player, ReliableKey reliableKey, float progress) { }

	private void Fusion.INetworkRunnerCallbacks.OnReliableDataReceived(NetworkRunner runner, PlayerRef player, ReliableKey key, ReadOnlySpan<byte> data) { }

	private void Fusion.INetworkRunnerCallbacks.OnSceneLoadDone(NetworkRunner runner) { }

	private void Fusion.INetworkRunnerCallbacks.OnSceneLoadStart(NetworkRunner runner) { }

	private void Fusion.INetworkRunnerCallbacks.OnSessionListUpdated(NetworkRunner runner, List<SessionInfo> sessionList) { }

	private void Fusion.INetworkRunnerCallbacks.OnShutdown(NetworkRunner runner, ShutdownReason shutdownReason) { }

	private void Fusion.INetworkRunnerCallbacks.OnUserSimulationMessage(NetworkRunner runner, SimulationMessagePtr message) { }

	private string get_FusionOfflineVoiceRoomName() { }

	protected override bool get_LeaderInRoom() { }

	protected override bool get_LeaderOfflineMode() { }

	protected override string GetVoiceRoomName() { }

	protected override Speaker InstantiateSpeakerForRemoteVoice(int playerId, byte voiceId, object userData) { }

	protected override void OnDestroy() { }

	public void OnObjectEnterAOI(NetworkRunner runner, NetworkObject obj, PlayerRef player) { }

	public void OnObjectExitAOI(NetworkRunner runner, NetworkObject obj, PlayerRef player) { }

	private static ulong ReadCompressedUInt64(StreamBuffer stream) { }

	private static short SerializeFusionNetworkId(StreamBuffer outstream, object customobject) { }

	protected override void Start() { }

	private void VoiceFollowClientStart() { }

	private static void VoiceRegisterCustomTypes() { }

	private static int WriteCompressedUInt64(StreamBuffer stream, ulong value) { }

}

