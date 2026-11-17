namespace Fusion.Sockets.Stun;

internal class StunMessage
{
	[CompilerGenerated]
	private sealed class <QueryReflexiveInfo>d__3 : T
	{
		public int <>1__state; //Field offset: 0x10
		public AsyncTaskMethodBuilder<StunResult> <>t__builder; //Field offset: 0x18
		public NetAddress boundLocalAddress; //Field offset: 0x30
		public Func<byte[], NetAddress, bool> sendDataViaSocket; //Field offset: 0x48
		public Nullable<NetAddress> customPublicAddress; //Field offset: 0x50
		public string customStunServer; //Field offset: 0x70
		public bool extendedAttempts; //Field offset: 0x78
		public Func<bool> keepRunning; //Field offset: 0x80
		private AddressFamily <localAddressFamily>5__1; //Field offset: 0x88
		private NetAddress <localAddress>5__2; //Field offset: 0x90
		private NetAddress <publicAddr1>5__3; //Field offset: 0xA8
		private NetAddress <publicAddr2>5__4; //Field offset: 0xC0
		private int <debugMultiplier>5__5; //Field offset: 0xD8
		private int <stunTimeout>5__6; //Field offset: 0xDC
		private Guid <requestID>5__7; //Field offset: 0xE0
		private Stopwatch <queryWatch>5__8; //Field offset: 0xF0
		private Stopwatch <attemptWatch>5__9; //Field offset: 0xF8
		private bool <skipNATDiscovery>5__10; //Field offset: 0x100
		private ConcurrentDictionary<int, NetAddress> <addresses>5__11; //Field offset: 0x108
		private NetAddress[] <publicAddresses>5__12; //Field offset: 0x110
		private TaskAwaiter <>u__1; //Field offset: 0x118

		public <QueryReflexiveInfo>d__3() { }

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private enum AttributeType : int
	{
		MappedAddress = null,
		Username = null,
		MessageIntegrity = null,
		ErrorCode = null,
		UnknownAttribute = null,
		Realm = null,
		Nonce = null,
		XorMappedAddress = null,
	}

	internal static class StunDefines
	{
		public const int STUN_MAGIC_COOKIE = null; //Field offset: 0x0
		public const ulong STUN_MAGIC_COOKIE_NETWORK_ORDER = null; //Field offset: 0x0
		public const short STUN_MAGIC_COOKIE_PARTIAL = null; //Field offset: 0x0
		public const int STUN_XOR_FINGERPRINT = null; //Field offset: 0x0
		public const int HEADER_SIZE = null; //Field offset: 0x0
		public const int TRANSACTION_ID_SIZE = null; //Field offset: 0x0

	}

	public enum StunMessageType : int
	{
		BindingRequest = null,
		BindingResponse = null,
		BindingErrorResponse = null,
		SharedSecretRequest = null,
		SharedSecretResponse = null,
		SharedSecretErrorResponse = null,
	}

	private static HashSet<int> _stunMessageTypeValues; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private StunMessageType <Type>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private byte[] <TransactionID>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private string <UserName>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private StunErrorAttribute <ErrorCode>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private Dictionary<AttributeType, object> <Attributes>k__BackingField; //Field offset: 0x30
	private Guid _id; //Field offset: 0x38

	private Dictionary<AttributeType, object> Attributes
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public StunErrorAttribute ErrorCode
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Guid ID
	{
		 get { } //Length: 192
	}

	public IPEndPoint MappedAddress
	{
		 get { } //Length: 180
		 set { } //Length: 92
	}

	private static HashSet<int> StunMessageTypeValues
	{
		 get { } //Length: 964
	}

	private byte[] TransactionID
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public StunMessageType Type
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public string UserName
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public StunMessage(Guid msgID, StunMessageType messageType = null) { }

	[CompilerGenerated]
	private Dictionary<AttributeType, object> get_Attributes() { }

	[CompilerGenerated]
	public StunErrorAttribute get_ErrorCode() { }

	public Guid get_ID() { }

	public IPEndPoint get_MappedAddress() { }

	private static HashSet<int> get_StunMessageTypeValues() { }

	[CompilerGenerated]
	private byte[] get_TransactionID() { }

	[CompilerGenerated]
	public StunMessageType get_Type() { }

	[CompilerGenerated]
	public string get_UserName() { }

	public static bool IsStunMessage(byte* data, int length) { }

	private IPEndPoint ParseEndPoint(byte* data, ref int offset) { }

	private IPEndPoint ParseXorEndPoint(byte* data, ref int offset) { }

	private void ReadAttribute(byte* data, ref int offset) { }

	public byte[] Serialize() { }

	[CompilerGenerated]
	private void set_Attributes(Dictionary<AttributeType, object> value) { }

	[CompilerGenerated]
	public void set_ErrorCode(StunErrorAttribute value) { }

	public void set_MappedAddress(IPEndPoint value) { }

	[CompilerGenerated]
	private void set_TransactionID(byte[] value) { }

	[CompilerGenerated]
	private void set_Type(StunMessageType value) { }

	[CompilerGenerated]
	public void set_UserName(string value) { }

	private void StoreEndPoint(AttributeType type, IPEndPoint endPoint, byte[] message, ref int offset) { }

	public static StunMessage TryParse(byte* data, int length) { }

	private void WriteAttributes(byte[] msg, ref int offset) { }

}

