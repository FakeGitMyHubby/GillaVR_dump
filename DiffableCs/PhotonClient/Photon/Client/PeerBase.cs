namespace Photon.Client;

public abstract class PeerBase
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<NCommand> <>9__34_0; //Field offset: 0x8
		public static Action<NCommand> <>9__34_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal NCommand <.ctor>b__34_0() { }

		internal void <.ctor>b__34_1(NCommand cmd) { }

	}

	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal StreamBuffer <.cctor>b__142_0() { }

		internal void <.cctor>b__142_1(StreamBuffer buffer) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass128_0
	{
		public PeerBase <>4__this; //Field offset: 0x10
		public LogLevel level; //Field offset: 0x18
		public string debugReturn; //Field offset: 0x20

		public <>c__DisplayClass128_0() { }

		internal void <EnqueueDebugReturn>b__0() { }

	}

	private static class GpBinaryV3Parameters
	{
		public const byte CustomObject = null; //Field offset: 0x0
		public const byte ExtraPlatformParams = null; //Field offset: 0x0

	}

	internal delegate MyAction
	{

		public MyAction(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object) { }

		public virtual void EndInvoke(IAsyncResult result) { }

		public virtual void Invoke() { }

	}

	internal static short peerCount; //Field offset: 0x0
	protected internal static Pool<StreamBuffer> MessageBufferPool; //Field offset: 0x8
	internal PhotonPeer photonPeer; //Field offset: 0x10
	public Protocol SerializationProtocol; //Field offset: 0x18
	internal ConnectionProtocol usedTransportProtocol; //Field offset: 0x20
	internal PhotonSocket PhotonSocket; //Field offset: 0x28
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private string <ServerAddress>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private string <ProxyServerAddress>k__BackingField; //Field offset: 0x38
	private int peerConnectionStateField; //Field offset: 0x40
	internal int ByteCountLastOperation; //Field offset: 0x44
	internal int ByteCountCurrentDispatch; //Field offset: 0x48
	internal NCommand CommandInCurrentDispatch; //Field offset: 0x50
	internal int packetLossByCrc; //Field offset: 0x58
	internal int packetLossByChallenge; //Field offset: 0x5C
	internal int throttledBySendWindow; //Field offset: 0x60
	internal readonly Queue<MyAction> ActionQueue; //Field offset: 0x68
	internal short peerID; //Field offset: 0x70
	internal int serverTimeOffset; //Field offset: 0x74
	internal bool serverTimeOffsetIsAvailable; //Field offset: 0x78
	internal float roundTripTime; //Field offset: 0x7C
	internal float roundTripTimeVariance; //Field offset: 0x80
	internal int lastRoundTripTime; //Field offset: 0x84
	internal int lowestRoundTripTime; //Field offset: 0x88
	internal int highestRoundTripTimeVariance; //Field offset: 0x8C
	internal int varianceJitterMin; //Field offset: 0x90
	internal int varianceJitterMax; //Field offset: 0x94
	internal int varianceJitterFactor; //Field offset: 0x98
	internal object PhotonToken; //Field offset: 0xA0
	internal object CustomInitData; //Field offset: 0xA8
	public string AppId; //Field offset: 0xB0
	internal EventData reusableEventData; //Field offset: 0xB8
	internal Stopwatch watch; //Field offset: 0xC0
	internal int timeoutInt; //Field offset: 0xC8
	internal int timeLastAckReceive; //Field offset: 0xCC
	internal int longestSendCall; //Field offset: 0xD0
	internal int timeIntCurrentSend; //Field offset: 0xD4
	internal bool ApplicationIsInitialized; //Field offset: 0xD8
	internal bool isEncryptionAvailable; //Field offset: 0xD9
	private ushort serverFeatureFlags; //Field offset: 0xDA
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private bool <serverFeatureFlagsAvailable>k__BackingField; //Field offset: 0xDC
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private bool <serverFeatureAck2Available>k__BackingField; //Field offset: 0xDD
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private bool <serverFeatureSyncReliableQueue>k__BackingField; //Field offset: 0xDE
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private ushort <ServerMaxQueueableReliableCommands>k__BackingField; //Field offset: 0xE0
	internal byte[] messageHeader; //Field offset: 0xE8
	private int prepareWebSocketUrlCount; //Field offset: 0xF0
	private StringBuilder prepareWebSocketUrlSB; //Field offset: 0xF8
	internal ICryptoProvider CryptoProvider; //Field offset: 0x100
	internal readonly LinkedList<SimulationItem> NetSimListOutgoing; //Field offset: 0x108
	internal readonly LinkedList<SimulationItem> NetSimListIncoming; //Field offset: 0x110
	private readonly NetworkSimulationSet networkSimulationSettings; //Field offset: 0x118

	internal byte ChannelCount
	{
		 get { } //Length: 24
	}

	internal int DisconnectTimeout
	{
		 get { } //Length: 24
	}

	protected internal bool IsIpv6
	{
		 get { } //Length: 72
	}

	internal IPhotonPeerListener Listener
	{
		 get { } //Length: 24
	}

	internal LogLevel LogLevel
	{
		 get { } //Length: 24
	}

	internal int mtu
	{
		 get { } //Length: 24
	}

	public NetworkSimulationSet NetworkSimulationSettings
	{
		 get { } //Length: 8
	}

	internal ConnectionStateValue peerConnectionState
	{
		 get { } //Length: 32
		 set { } //Length: 16
	}

	public virtual string PeerID
	{
		 get { } //Length: 32
	}

	internal int PingInterval
	{
		 get { } //Length: 24
	}

	public string ProxyServerAddress
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	internal abstract int QueuedIncomingCommandsCount
	{
		 get { } //Length: 0
	}

	internal abstract int QueuedOutgoingCommandsCount
	{
		 get { } //Length: 0
	}

	internal string rttVarString
	{
		 get { } //Length: 148
	}

	public string ServerAddress
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	internal bool serverFeatureAck2Available
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public ushort ServerFeatureFlags
	{
		 get { } //Length: 8
		internal set { } //Length: 48
	}

	internal bool serverFeatureFlagsAvailable
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	internal bool serverFeatureSyncReliableQueue
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public ushort ServerMaxQueueableReliableCommands
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	internal TrafficStats Stats
	{
		 get { } //Length: 24
	}

	internal int timeInt
	{
		 get { } //Length: 32
	}

	internal int TimeoutVarianceCompensation
	{
		 get { } //Length: 52
	}

	private static PeerBase() { }

	protected PeerBase() { }

	[CompilerGenerated]
	private void <DeserializeMessageAndCallback>b__121_0() { }

	internal abstract bool Connect(string serverAddress, string proxyServerAddress, string appID, object photonToken) { }

	internal void DeriveSharedKey(OperationResponse operationResponse) { }

	internal virtual bool DeserializeMessageAndCallback(StreamBuffer stream) { }

	internal abstract void Disconnect(bool queueStatusChangeCallback = null) { }

	internal abstract bool DispatchIncomingCommands() { }

	internal void EnqueueActionForDispatch(MyAction action) { }

	internal void EnqueueDebugReturn(LogLevel level, string debugReturn) { }

	internal abstract bool EnqueuePhotonMessage(StreamBuffer opBytes, SendOptions sendParams) { }

	internal void EnqueueStatusCallback(StatusCode statusValue) { }

	internal bool ExchangeKeysForEncryption(object lockObject) { }

	internal abstract void FetchServerTimestamp() { }

	internal byte get_ChannelCount() { }

	internal int get_DisconnectTimeout() { }

	protected internal bool get_IsIpv6() { }

	internal IPhotonPeerListener get_Listener() { }

	internal LogLevel get_LogLevel() { }

	internal int get_mtu() { }

	public NetworkSimulationSet get_NetworkSimulationSettings() { }

	internal ConnectionStateValue get_peerConnectionState() { }

	public virtual string get_PeerID() { }

	internal int get_PingInterval() { }

	[CompilerGenerated]
	public string get_ProxyServerAddress() { }

	internal abstract int get_QueuedIncomingCommandsCount() { }

	internal abstract int get_QueuedOutgoingCommandsCount() { }

	internal string get_rttVarString() { }

	[CompilerGenerated]
	public string get_ServerAddress() { }

	[CompilerGenerated]
	internal bool get_serverFeatureAck2Available() { }

	public ushort get_ServerFeatureFlags() { }

	[CompilerGenerated]
	internal bool get_serverFeatureFlagsAvailable() { }

	[CompilerGenerated]
	internal bool get_serverFeatureSyncReliableQueue() { }

	[CompilerGenerated]
	public ushort get_ServerMaxQueueableReliableCommands() { }

	internal TrafficStats get_Stats() { }

	internal int get_timeInt() { }

	internal int get_TimeoutVarianceCompensation() { }

	private string GetHttpKeyValueString(Dictionary<string, string> dic) { }

	internal virtual void InitEncryption(byte[] secret) { }

	internal abstract bool IsTransportEncrypted() { }

	private void NetSimDeliverDue(LinkedList<SimulationItem> list, List<SimulationItem> dueItems, bool outgoing) { }

	private static long NetSimHeadRemaining(LinkedList<SimulationItem> list) { }

	private long NetSimTimeUntilNextDue() { }

	private void NetworkSimQueueOrDeliver(byte[] data, LinkedList<SimulationItem> list, int lag, int jitterRange, bool outgoing) { }

	protected internal void NetworkSimRun() { }

	[Obsolete("This callback is no longer required by PhotonSocket implementations.")]
	public void OnConnect() { }

	internal void OnInitResponse() { }

	internal string PrepareWebSocketUrl(string serverAddress, string appId, object photonToken) { }

	internal abstract void ReceiveIncomingCommands(byte[] inBuff, int dataLength) { }

	internal void ReceiveNetworkSimulated(byte[] dataReceived) { }

	internal virtual void Reset() { }

	internal virtual bool SendAcksOnly() { }

	internal void SendNetworkSimulated(byte[] dataToSend) { }

	internal abstract bool SendOutgoingCommands() { }

	internal StreamBuffer SerializeMessageToMessage(object message, bool encrypt) { }

	internal StreamBuffer SerializeOperationToMessage(byte opCode, ParameterDictionary parameters, EgMessageType messageType, bool encrypt) { }

	internal void set_peerConnectionState(ConnectionStateValue value) { }

	[CompilerGenerated]
	internal void set_ProxyServerAddress(string value) { }

	[CompilerGenerated]
	internal void set_ServerAddress(string value) { }

	[CompilerGenerated]
	private void set_serverFeatureAck2Available(bool value) { }

	internal void set_ServerFeatureFlags(ushort value) { }

	[CompilerGenerated]
	private void set_serverFeatureFlagsAvailable(bool value) { }

	[CompilerGenerated]
	private void set_serverFeatureSyncReliableQueue(bool value) { }

	[CompilerGenerated]
	internal void set_ServerMaxQueueableReliableCommands(ushort value) { }

	internal abstract void SimulateTimeoutDisconnect(bool queueStatusChangeCallback = null) { }

	internal bool TryUpdateConnectionState(ConnectionStateValue expected, ConnectionStateValue desired) { }

	internal void UpdateRoundTripTimeAndVariance(int lastRoundtripTime) { }

	internal byte[] WriteInitRequest() { }

	private byte[] WriteInitV3() { }

}

