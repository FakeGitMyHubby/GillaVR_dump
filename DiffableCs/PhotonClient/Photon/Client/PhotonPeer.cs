namespace Photon.Client;

public class PhotonPeer
{
	public const bool NoSocket = null; //Field offset: 0x0
	public const bool DebugBuild = null; //Field offset: 0x0
	public const int NativeEncryptorApiVersion = null; //Field offset: 0x0
	private static string clientVersion; //Field offset: 0x0
	public static bool NoNativeCallbacks; //Field offset: 0x8
	public static int OutgoingStreamBufferSize; //Field offset: 0xC
	public static bool AsyncKeyExchange; //Field offset: 0x10
	public TargetFrameworks TargetFramework; //Field offset: 0x10
	public byte ClientSdkId; //Field offset: 0x14
	public bool RemoveAppIdFromWebSocketPath; //Field offset: 0x15
	internal bool UseInitV3; //Field offset: 0x16
	public bool EnableEncryptedFlag; //Field offset: 0x17
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private SerializationProtocol <SerializationProtocolType>k__BackingField; //Field offset: 0x18
	public Dictionary<ConnectionProtocol, Type> SocketImplementationConfig; //Field offset: 0x20
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private Type <SocketImplementation>k__BackingField; //Field offset: 0x28
	public LogLevel LogLevel; //Field offset: 0x30
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private IPhotonPeerListener <Listener>k__BackingField; //Field offset: 0x38
	private bool reuseEventInstance; //Field offset: 0x40
	private bool useByteArraySlicePoolForEvents; //Field offset: 0x41
	private bool wrapIncomingStructs; //Field offset: 0x42
	public bool SendInCreationOrder; //Field offset: 0x43
	public int SendWindowSize; //Field offset: 0x44
	private byte quickResendAttempts; //Field offset: 0x48
	public int MaxResends; //Field offset: 0x4C
	public int InitialResendTimeMax; //Field offset: 0x50
	private int disconnectTimeout; //Field offset: 0x54
	private bool crcEnabled; //Field offset: 0x58
	public int PingInterval; //Field offset: 0x5C
	public byte ChannelCount; //Field offset: 0x60
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private ConnectionProtocol <TransportProtocol>k__BackingField; //Field offset: 0x61
	private int mtu; //Field offset: 0x64
	internal bool RandomizeSequenceNumbers; //Field offset: 0x68
	internal byte[] RandomizedSequenceNumbers; //Field offset: 0x70
	private Type payloadEncryptorType; //Field offset: 0x78
	protected internal byte[] PayloadEncryptionSecret; //Field offset: 0x80
	private Type encryptorType; //Field offset: 0x88
	protected internal IPhotonEncryptor Encryptor; //Field offset: 0x90
	public ITrafficRecorder TrafficRecorder; //Field offset: 0x98
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private bool <EnableServerTracing>k__BackingField; //Field offset: 0xA0
	public bool PingUsedAsInit; //Field offset: 0xA1
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private int <CountDiscarded>k__BackingField; //Field offset: 0xA4
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private int <DeltaUnreliableNumber>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private TrafficStats <Stats>k__BackingField; //Field offset: 0xB0
	[Obsolete("Not used anymore.")]
	public bool TrafficStatsEnabled; //Field offset: 0xB8
	internal PeerBase peerBase; //Field offset: 0xC0
	internal readonly object sendOutgoingLockObject; //Field offset: 0xC8
	private readonly object dispatchLockObject; //Field offset: 0xD0
	internal readonly object enqueueLock; //Field offset: 0xD8

	public ByteArraySlicePool ByteArraySlicePool
	{
		 get { } //Length: 36
	}

	public int ByteCountCurrentDispatch
	{
		 get { } //Length: 24
	}

	public int ByteCountLastOperation
	{
		 get { } //Length: 24
	}

	public long BytesIn
	{
		 get { } //Length: 24
	}

	public long BytesOut
	{
		 get { } //Length: 24
	}

	protected internal byte ClientSdkIdShifted
	{
		 get { } //Length: 12
	}

	public string CommandInfoCurrentDispatch
	{
		 get { } //Length: 60
	}

	public int ConnectionTime
	{
		 get { } //Length: 24
	}

	public int CountDiscarded
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public bool CrcEnabled
	{
		 get { } //Length: 8
		 set { } //Length: 144
	}

	[Obsolete("Use LogLevel instead.")]
	public LogLevel DebugOut
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int DeltaUnreliableNumber
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public int DisconnectTimeout
	{
		 get { } //Length: 8
		 set { } //Length: 20
	}

	public bool EnableServerTracing
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Type EncryptorType
	{
		 get { } //Length: 8
		 set { } //Length: 436
	}

	public bool IsAck2Available
	{
		 get { } //Length: 8
	}

	public bool IsEncryptionAvailable
	{
		 get { } //Length: 36
	}

	public virtual bool IsSimulationEnabled
	{
		 get { } //Length: 40
		 set { } //Length: 328
	}

	public int LastReceiveDeltaTime
	{
		 get { } //Length: 52
	}

	[Obsolete("Use Stats.LastRoundtripTime instead.")]
	public int LastRoundTripTime
	{
		 get { } //Length: 24
	}

	public int LastSendAckDeltaTime
	{
		 get { } //Length: 52
	}

	[Obsolete("Use Stats.LastSendAckTimestamp instead.")]
	public int LastSendAckTime
	{
		 get { } //Length: 24
	}

	public int LastSendOutgoingDeltaTime
	{
		 get { } //Length: 52
	}

	[Obsolete("Use Stats.LastSendOutgoingTimestamp instead.")]
	public int LastSendOutgoingTime
	{
		 get { } //Length: 24
	}

	public IPhotonPeerListener Listener
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		protected set { } //Length: 8
	}

	public int LongestSendCall
	{
		 get { } //Length: 24
		 set { } //Length: 24
	}

	public int MaximumTransferUnit
	{
		 get { } //Length: 8
		 set { } //Length: 200
	}

	public static Pool<StreamBuffer> MessageBufferPool
	{
		 get { } //Length: 88
	}

	public NetworkSimulationSet NetworkSimulationSettings
	{
		 get { } //Length: 24
	}

	public int PacketLossByChallenge
	{
		 get { } //Length: 24
	}

	public int PacketLossByCrc
	{
		 get { } //Length: 24
	}

	public Type PayloadEncryptorType
	{
		 get { } //Length: 8
		 set { } //Length: 364
	}

	public string PeerID
	{
		 get { } //Length: 28
	}

	public PeerStateValue PeerState
	{
		 get { } //Length: 88
	}

	public int QueuedIncomingCommands
	{
		 get { } //Length: 28
	}

	public int QueuedOutgoingCommands
	{
		 get { } //Length: 28
	}

	public byte QuickResendAttempts
	{
		 get { } //Length: 8
		 set { } //Length: 48
	}

	[Obsolete("Use Stats.UdpReliableCommandsInFlight.")]
	public int ReliableCommandsInFlight
	{
		 get { } //Length: 24
	}

	[Obsolete("Use Stats.UdpReliableCommandsResent instead.")]
	public int ResentReliableCommands
	{
		 get { } //Length: 24
	}

	public bool ReuseEventInstance
	{
		 get { } //Length: 8
		 set { } //Length: 268
	}

	[Obsolete("Use Stats.RoundtripTime instead.")]
	public int RoundTripTime
	{
		 get { } //Length: 28
	}

	[Obsolete("Use Stats.RoundtripTimeVariance instead.")]
	public int RoundTripTimeVariance
	{
		 get { } //Length: 28
	}

	[Obsolete("Use MaxResends instead.")]
	public int SentCountAllowance
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[Obsolete("Use Stats.UdpReliableCommandsSent instead. Check reference doc to make sure this is what you want to check.")]
	public int SentReliableCommandsCount
	{
		 get { } //Length: 24
	}

	[Obsolete("Use SendWindowSize instead.")]
	public int SequenceDeltaLimitSends
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public SerializationProtocol SerializationProtocolType
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public string ServerAddress
	{
		 get { } //Length: 24
	}

	public string ServerIpAddress
	{
		 get { } //Length: 96
	}

	public int ServerTimeInMilliseconds
	{
		 get { } //Length: 56
	}

	public int SocketErrorCode
	{
		 get { } //Length: 80
	}

	public Type SocketImplementation
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	public TrafficStats Stats
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	[Obsolete("Use PingInterval instead.")]
	public int TimePingInterval
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[Obsolete("Use Stats.LastReceiveTimestamp instead.")]
	public int TimestampOfLastSocketReceive
	{
		 get { } //Length: 24
	}

	public ConnectionProtocol TransportProtocol
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public bool UseAck2
	{
		 get { } //Length: 8
		 set { } //Length: 4
	}

	public bool UseByteArraySlicePoolForEvents
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public ConnectionProtocol UsedProtocol
	{
		 get { } //Length: 24
	}

	public static string Version
	{
		 get { } //Length: 748
	}

	public bool WrapIncomingStructs
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	private static PhotonPeer() { }

	public PhotonPeer(IPhotonPeerListener listener, ConnectionProtocol protocolType) { }

	public PhotonPeer(ConnectionProtocol protocolType) { }

	[CompilerGenerated]
	private void <EstablishEncryption>b__201_0(object state) { }

	public virtual bool Connect(string serverAddress, string appId, object photonToken, object customInitData = null, string proxyServerAddress = null) { }

	[Obsolete("Use new overload with updated parameter order.")]
	public virtual bool Connect(string serverAddress, string proxyServerAddress, string appId, object photonToken, object customInitData = null) { }

	private void CreatePeerBase() { }

	public virtual void Disconnect() { }

	public virtual bool DispatchIncomingCommands() { }

	public bool EstablishEncryption() { }

	public virtual void FetchServerTimestamp() { }

	public ByteArraySlicePool get_ByteArraySlicePool() { }

	public int get_ByteCountCurrentDispatch() { }

	public int get_ByteCountLastOperation() { }

	public long get_BytesIn() { }

	public long get_BytesOut() { }

	protected internal byte get_ClientSdkIdShifted() { }

	public string get_CommandInfoCurrentDispatch() { }

	public int get_ConnectionTime() { }

	[CompilerGenerated]
	public int get_CountDiscarded() { }

	public bool get_CrcEnabled() { }

	public LogLevel get_DebugOut() { }

	[CompilerGenerated]
	public int get_DeltaUnreliableNumber() { }

	public int get_DisconnectTimeout() { }

	[CompilerGenerated]
	public bool get_EnableServerTracing() { }

	public Type get_EncryptorType() { }

	public bool get_IsAck2Available() { }

	public bool get_IsEncryptionAvailable() { }

	public virtual bool get_IsSimulationEnabled() { }

	public int get_LastReceiveDeltaTime() { }

	public int get_LastRoundTripTime() { }

	public int get_LastSendAckDeltaTime() { }

	public int get_LastSendAckTime() { }

	public int get_LastSendOutgoingDeltaTime() { }

	public int get_LastSendOutgoingTime() { }

	[CompilerGenerated]
	public IPhotonPeerListener get_Listener() { }

	public int get_LongestSendCall() { }

	public int get_MaximumTransferUnit() { }

	public static Pool<StreamBuffer> get_MessageBufferPool() { }

	public NetworkSimulationSet get_NetworkSimulationSettings() { }

	public int get_PacketLossByChallenge() { }

	public int get_PacketLossByCrc() { }

	public Type get_PayloadEncryptorType() { }

	public string get_PeerID() { }

	public PeerStateValue get_PeerState() { }

	public int get_QueuedIncomingCommands() { }

	public int get_QueuedOutgoingCommands() { }

	public byte get_QuickResendAttempts() { }

	public int get_ReliableCommandsInFlight() { }

	public int get_ResentReliableCommands() { }

	public bool get_ReuseEventInstance() { }

	public int get_RoundTripTime() { }

	public int get_RoundTripTimeVariance() { }

	public int get_SentCountAllowance() { }

	public int get_SentReliableCommandsCount() { }

	public int get_SequenceDeltaLimitSends() { }

	[CompilerGenerated]
	public SerializationProtocol get_SerializationProtocolType() { }

	public string get_ServerAddress() { }

	public string get_ServerIpAddress() { }

	public int get_ServerTimeInMilliseconds() { }

	public int get_SocketErrorCode() { }

	[CompilerGenerated]
	public Type get_SocketImplementation() { }

	[CompilerGenerated]
	public TrafficStats get_Stats() { }

	public int get_TimePingInterval() { }

	public int get_TimestampOfLastSocketReceive() { }

	[CompilerGenerated]
	public ConnectionProtocol get_TransportProtocol() { }

	public bool get_UseAck2() { }

	public bool get_UseByteArraySlicePoolForEvents() { }

	public ConnectionProtocol get_UsedProtocol() { }

	public static string get_Version() { }

	public bool get_WrapIncomingStructs() { }

	[Obsolete("Use InitDatagramEncryption(byte[] encryptionSecret, byte[] hmacSecret).")]
	public bool InitDatagramEncryption(byte[] encryptionSecret, byte[] hmacSecret, bool randomizedSequenceNumbers, bool chainingModeGCM) { }

	public bool InitDatagramEncryption(byte[] encryptionSecret, byte[] hmacSecret) { }

	public void InitPayloadEncryption(byte[] secret) { }

	public static bool RegisterType(Type customType, byte code, SerializeStreamMethod serializeMethod, DeserializeStreamMethod deserializeMethod) { }

	public virtual bool SendAcksOnly() { }

	public virtual bool SendMessage(object message, SendOptions sendOptions) { }

	public virtual bool SendOperation(byte operationCode, ParameterDictionary operationParameters, SendOptions sendOptions) { }

	public virtual bool SendOutgoingCommands() { }

	public virtual void Service() { }

	[CompilerGenerated]
	public void set_CountDiscarded(int value) { }

	public void set_CrcEnabled(bool value) { }

	public void set_DebugOut(LogLevel value) { }

	[CompilerGenerated]
	public void set_DeltaUnreliableNumber(int value) { }

	public void set_DisconnectTimeout(int value) { }

	[CompilerGenerated]
	public void set_EnableServerTracing(bool value) { }

	public void set_EncryptorType(Type value) { }

	public virtual void set_IsSimulationEnabled(bool value) { }

	[CompilerGenerated]
	protected void set_Listener(IPhotonPeerListener value) { }

	public void set_LongestSendCall(int value) { }

	public void set_MaximumTransferUnit(int value) { }

	public void set_PayloadEncryptorType(Type value) { }

	public void set_QuickResendAttempts(byte value) { }

	public void set_ReuseEventInstance(bool value) { }

	public void set_SentCountAllowance(int value) { }

	public void set_SequenceDeltaLimitSends(int value) { }

	[CompilerGenerated]
	public void set_SerializationProtocolType(SerializationProtocol value) { }

	[CompilerGenerated]
	internal void set_SocketImplementation(Type value) { }

	[CompilerGenerated]
	internal void set_Stats(TrafficStats value) { }

	public void set_TimePingInterval(int value) { }

	[CompilerGenerated]
	public void set_TransportProtocol(ConnectionProtocol value) { }

	public void set_UseAck2(bool value) { }

	public void set_UseByteArraySlicePoolForEvents(bool value) { }

	public void set_WrapIncomingStructs(bool value) { }

	public virtual void SimulateTimeoutDisconnect() { }

	public string VitalStatsToString(bool all = null) { }

}

