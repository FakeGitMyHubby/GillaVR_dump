namespace Fusion;

public struct StartGameArgs
{
	public GameMode GameMode; //Field offset: 0x0
	public string SessionName; //Field offset: 0x8
	public Func<string> SessionNameGenerator; //Field offset: 0x10
	public Nullable<NetAddress> Address; //Field offset: 0x18
	public Nullable<NetAddress> CustomPublicAddress; //Field offset: 0x38
	public INetworkObjectProvider ObjectProvider; //Field offset: 0x58
	public INetworkSceneManager SceneManager; //Field offset: 0x60
	public INetworkRunnerUpdater Updater; //Field offset: 0x68
	public INetworkObjectInitializer ObjectInitializer; //Field offset: 0x70
	public NetworkProjectConfig Config; //Field offset: 0x78
	public Nullable<int> PlayerCount; //Field offset: 0x80
	public Nullable<NetworkSceneInfo> Scene; //Field offset: 0x88
	public Action<NetworkRunner> OnGameStarted; //Field offset: 0x150
	public bool DisableNATPunchthrough; //Field offset: 0x158
	public Type[] CustomCallbackInterfaces; //Field offset: 0x160
	public byte[] ConnectionToken; //Field offset: 0x168
	public long PlayerUniqueId; //Field offset: 0x170
	public Dictionary<string, SessionProperty> SessionProperties; //Field offset: 0x178
	public Nullable<bool> IsOpen; //Field offset: 0x180
	public Nullable<bool> IsVisible; //Field offset: 0x182
	public Nullable<MatchmakingMode> MatchmakingMode; //Field offset: 0x184
	public string CustomLobbyName; //Field offset: 0x188
	public string CustomSTUNServer; //Field offset: 0x190
	public AuthenticationValues AuthValues; //Field offset: 0x198
	public FusionAppSettings CustomPhotonAppSettings; //Field offset: 0x1A0
	public RealtimeClient RealtimeClient; //Field offset: 0x1A8
	public Nullable<bool> EnableClientSessionCreation; //Field offset: 0x1B0
	public HostMigrationToken HostMigrationToken; //Field offset: 0x1B8
	public Action<NetworkRunner> HostMigrationResume; //Field offset: 0x1C0
	public CancellationToken StartGameCancellationToken; //Field offset: 0x1C8
	public Nullable<bool> UseCachedRegions; //Field offset: 0x1D0

	[IsReadOnly]
	public override string ToString() { }

}

