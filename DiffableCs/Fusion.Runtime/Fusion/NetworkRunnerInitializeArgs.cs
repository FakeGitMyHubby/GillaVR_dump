namespace Fusion;

internal struct NetworkRunnerInitializeArgs
{
	public Nullable<NetworkSceneInfo> Scene; //Field offset: 0x0
	public Nullable<NetAddress> Address; //Field offset: 0xC8
	public Nullable<NetAddress> PublicAddress; //Field offset: 0xE8
	public Nullable<int> PlayerCount; //Field offset: 0x108
	public Nullable<SimulationModes> SimulationMode; //Field offset: 0x110
	public Nullable<int> InputWordCount; //Field offset: 0x118
	public Nullable<int> SceneInfoWordCount; //Field offset: 0x120
	public NetworkProjectConfig Config; //Field offset: 0x128
	public Action<NetworkRunner> OnGameStarted; //Field offset: 0x130
	public INetworkObjectProvider ObjectProvider; //Field offset: 0x138
	public INetworkSceneManager SceneManager; //Field offset: 0x140
	public INetworkRunnerUpdater Updater; //Field offset: 0x148
	public INetworkObjectInitializer ObjectInitializer; //Field offset: 0x150
	public Type[] CustomCallbackInterfaces; //Field offset: 0x158
	public byte[] ConnectionToken; //Field offset: 0x160
	public Nullable<NetworkId> ResumeId; //Field offset: 0x168
	public Nullable<Tick> ResumeTick; //Field offset: 0x170
	public byte[] ResumeState; //Field offset: 0x178
	public Action<NetworkRunner> HostMigrationResume; //Field offset: 0x180
	public NetworkRunnerFlags Flags; //Field offset: 0x188

	public bool IsSinglePlayer
	{
		[IsReadOnly]
		 get { } //Length: 100
	}

	[IsReadOnly]
	public bool get_IsSinglePlayer() { }

}

