namespace Fusion;

internal class CloudServicesMetadata
{
	public static readonly TypedLobby LobbyClientServer; //Field offset: 0x0
	public static readonly TypedLobby LobbyShared; //Field offset: 0x8
	private NetworkRunnerInitializeArgs <RunnerInitializeArgs>k__BackingField; //Field offset: 0x10
	private NATPunchStage <CurrentPunchStage>k__BackingField; //Field offset: 0x1A0
	private JoinProcessStage <CurrentJoinStage>k__BackingField; //Field offset: 0x1A4
	private ProtocolMessageVersion <CurrentProtocolMessageVersion>k__BackingField; //Field offset: 0x1A8
	private ReflexiveInfo <RemoteReflexiveInfo>k__BackingField; //Field offset: 0x1B0
	private byte[] <UniqueId>k__BackingField; //Field offset: 0x1B8
	private int <PlayerRef>k__BackingField; //Field offset: 0x1C0
	private EncryptionToken <EncryptionToken>k__BackingField; //Field offset: 0x1C8
	public ScheduledRequests ScheduledRequests; //Field offset: 0x1D0
	public Disconnect LastDisconnectMsg; //Field offset: 0x1D8
	public Dictionary<long, ReflexiveInfo> UniqueIdToReflexiveInfoTable; //Field offset: 0x1E0
	public RejoinMetadata RejoinMetadata; //Field offset: 0x1E8
	private StunResult _localStunResult; //Field offset: 0x3D0

	public JoinProcessStage CurrentJoinStage
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public ProtocolMessageVersion CurrentProtocolMessageVersion
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public NATPunchStage CurrentPunchStage
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public EncryptionToken EncryptionToken
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	public StunResult LocalReflexiveInfo
	{
		 get { } //Length: 8
		 set { } //Length: 180
	}

	public int PlayerRef
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public ReflexiveInfo RemoteReflexiveInfo
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	public NetworkRunnerInitializeArgs RunnerInitializeArgs
	{
		 get { } //Length: 16
		 set { } //Length: 36
	}

	public byte[] UniqueId
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	private static CloudServicesMetadata() { }

	public CloudServicesMetadata() { }

	public JoinProcessStage get_CurrentJoinStage() { }

	public ProtocolMessageVersion get_CurrentProtocolMessageVersion() { }

	public NATPunchStage get_CurrentPunchStage() { }

	public EncryptionToken get_EncryptionToken() { }

	public StunResult get_LocalReflexiveInfo() { }

	public int get_PlayerRef() { }

	public ReflexiveInfo get_RemoteReflexiveInfo() { }

	public NetworkRunnerInitializeArgs get_RunnerInitializeArgs() { }

	public byte[] get_UniqueId() { }

	public void set_CurrentJoinStage(JoinProcessStage value) { }

	public void set_CurrentProtocolMessageVersion(ProtocolMessageVersion value) { }

	public void set_CurrentPunchStage(NATPunchStage value) { }

	public void set_EncryptionToken(EncryptionToken value) { }

	public void set_LocalReflexiveInfo(StunResult value) { }

	public void set_PlayerRef(int value) { }

	public void set_RemoteReflexiveInfo(ReflexiveInfo value) { }

	public void set_RunnerInitializeArgs(NetworkRunnerInitializeArgs value) { }

	public void set_UniqueId(byte[] value) { }

}

