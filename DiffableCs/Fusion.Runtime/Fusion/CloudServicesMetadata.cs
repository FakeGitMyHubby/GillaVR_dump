namespace Fusion;

internal class CloudServicesMetadata
{
	public static readonly TypedLobby LobbyClientServer; //Field offset: 0x0
	public static readonly TypedLobby LobbyShared; //Field offset: 0x8
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private NetworkRunnerInitializeArgs <RunnerInitializeArgs>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private NATPunchStage <CurrentPunchStage>k__BackingField; //Field offset: 0x1A0
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private JoinProcessStage <CurrentJoinStage>k__BackingField; //Field offset: 0x1A4
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private ProtocolMessageVersion <CurrentProtocolMessageVersion>k__BackingField; //Field offset: 0x1A8
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private ReflexiveInfo <RemoteReflexiveInfo>k__BackingField; //Field offset: 0x1B0
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private byte[] <UniqueId>k__BackingField; //Field offset: 0x1B8
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private int <PlayerRef>k__BackingField; //Field offset: 0x1C0
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private EncryptionToken <EncryptionToken>k__BackingField; //Field offset: 0x1C8
	public ScheduledRequests ScheduledRequests; //Field offset: 0x1D0
	public Disconnect LastDisconnectMsg; //Field offset: 0x1D8
	public Dictionary<long, ReflexiveInfo> UniqueIdToReflexiveInfoTable; //Field offset: 0x1E0
	public RejoinMetadata RejoinMetadata; //Field offset: 0x1E8
	private StunResult _localStunResult; //Field offset: 0x3D0

	public JoinProcessStage CurrentJoinStage
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public ProtocolMessageVersion CurrentProtocolMessageVersion
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public NATPunchStage CurrentPunchStage
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public EncryptionToken EncryptionToken
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public StunResult LocalReflexiveInfo
	{
		 get { } //Length: 8
		 set { } //Length: 180
	}

	public int PlayerRef
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public ReflexiveInfo RemoteReflexiveInfo
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public NetworkRunnerInitializeArgs RunnerInitializeArgs
	{
		[CompilerGenerated]
		 get { } //Length: 16
		[CompilerGenerated]
		 set { } //Length: 36
	}

	public byte[] UniqueId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 16
	}

	private static CloudServicesMetadata() { }

	public CloudServicesMetadata() { }

	[CompilerGenerated]
	public JoinProcessStage get_CurrentJoinStage() { }

	[CompilerGenerated]
	public ProtocolMessageVersion get_CurrentProtocolMessageVersion() { }

	[CompilerGenerated]
	public NATPunchStage get_CurrentPunchStage() { }

	[CompilerGenerated]
	public EncryptionToken get_EncryptionToken() { }

	public StunResult get_LocalReflexiveInfo() { }

	[CompilerGenerated]
	public int get_PlayerRef() { }

	[CompilerGenerated]
	public ReflexiveInfo get_RemoteReflexiveInfo() { }

	[CompilerGenerated]
	public NetworkRunnerInitializeArgs get_RunnerInitializeArgs() { }

	[CompilerGenerated]
	public byte[] get_UniqueId() { }

	[CompilerGenerated]
	public void set_CurrentJoinStage(JoinProcessStage value) { }

	[CompilerGenerated]
	public void set_CurrentProtocolMessageVersion(ProtocolMessageVersion value) { }

	[CompilerGenerated]
	public void set_CurrentPunchStage(NATPunchStage value) { }

	[CompilerGenerated]
	public void set_EncryptionToken(EncryptionToken value) { }

	public void set_LocalReflexiveInfo(StunResult value) { }

	[CompilerGenerated]
	public void set_PlayerRef(int value) { }

	[CompilerGenerated]
	public void set_RemoteReflexiveInfo(ReflexiveInfo value) { }

	[CompilerGenerated]
	public void set_RunnerInitializeArgs(NetworkRunnerInitializeArgs value) { }

	[CompilerGenerated]
	public void set_UniqueId(byte[] value) { }

}

