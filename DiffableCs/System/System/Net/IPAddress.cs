namespace System.Net;

public class IPAddress
{
	internal delegate ValidateAndParseValue
	{

		public ValidateAndParseValue(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(object valueToValidate, AsyncCallback callback, object object) { }

		public virtual object EndInvoke(IAsyncResult result) { }

		public virtual object Invoke(object valueToValidate) { }

	}

	public static readonly IPAddress Any; //Field offset: 0x0
	internal const long LoopbackMask = null; //Field offset: 0x0
	internal const int NumberOfLabels = null; //Field offset: 0x0
	public static readonly IPAddress Loopback; //Field offset: 0x8
	public static readonly IPAddress Broadcast; //Field offset: 0x10
	public static readonly IPAddress None; //Field offset: 0x18
	public static readonly IPAddress IPv6Any; //Field offset: 0x20
	public static readonly IPAddress IPv6Loopback; //Field offset: 0x28
	public static readonly IPAddress IPv6None; //Field offset: 0x30
	private uint _addressOrScopeId; //Field offset: 0x10
	private readonly ushort[] _numbers; //Field offset: 0x18
	private string _toString; //Field offset: 0x20
	private int _hashCode; //Field offset: 0x28

	[Obsolete("This property has been deprecated. It is address family dependent. Please use IPAddress.Equals method to perform comparisons. https://go.microsoft.com/fwlink/?linkid=14202")]
	public long Address
	{
		 get { } //Length: 76
		 set { } //Length: 184
	}

	public AddressFamily AddressFamily
	{
		 get { } //Length: 24
	}

	private bool IsIPv4
	{
		 get { } //Length: 16
	}

	public bool IsIPv4MappedToIPv6
	{
		 get { } //Length: 100
	}

	private bool IsIPv6
	{
		 get { } //Length: 16
	}

	public bool IsIPv6LinkLocal
	{
		 get { } //Length: 56
	}

	public bool IsIPv6Multicast
	{
		 get { } //Length: 48
	}

	public bool IsIPv6SiteLocal
	{
		 get { } //Length: 56
	}

	public bool IsIPv6Teredo
	{
		 get { } //Length: 76
	}

	private uint PrivateAddress
	{
		 get { } //Length: 8
		 set { } //Length: 52
	}

	private uint PrivateScopeId
	{
		 get { } //Length: 8
		 set { } //Length: 52
	}

	public long ScopeId
	{
		 get { } //Length: 76
		 set { } //Length: 176
	}

	private static IPAddress() { }

	internal IPAddress(int newAddress) { }

	public IPAddress(long newAddress) { }

	public IPAddress(byte[] address, long scopeid) { }

	public IPAddress(ReadOnlySpan<byte> address, long scopeid) { }

	internal IPAddress(ushort* numbers, int numbersLength, uint scopeid) { }

	private IPAddress(ushort[] numbers, uint scopeid) { }

	public IPAddress(byte[] address) { }

	public IPAddress(ReadOnlySpan<byte> address) { }

	public override bool Equals(object comparand) { }

	internal bool Equals(object comparandObj, bool compareScopeId) { }

	public long get_Address() { }

	public AddressFamily get_AddressFamily() { }

	private bool get_IsIPv4() { }

	public bool get_IsIPv4MappedToIPv6() { }

	private bool get_IsIPv6() { }

	public bool get_IsIPv6LinkLocal() { }

	public bool get_IsIPv6Multicast() { }

	public bool get_IsIPv6SiteLocal() { }

	public bool get_IsIPv6Teredo() { }

	private uint get_PrivateAddress() { }

	private uint get_PrivateScopeId() { }

	public long get_ScopeId() { }

	public byte[] GetAddressBytes() { }

	public override int GetHashCode() { }

	public static long HostToNetworkOrder(long host) { }

	public static int HostToNetworkOrder(int host) { }

	public static short HostToNetworkOrder(short host) { }

	public static bool IsLoopback(IPAddress address) { }

	public IPAddress MapToIPv4() { }

	public IPAddress MapToIPv6() { }

	public static short NetworkToHostOrder(short network) { }

	public static long NetworkToHostOrder(long network) { }

	public static int NetworkToHostOrder(int network) { }

	public static IPAddress Parse(ReadOnlySpan<char> ipSpan) { }

	public static IPAddress Parse(string ipString) { }

	public void set_Address(long value) { }

	private void set_PrivateAddress(uint value) { }

	private void set_PrivateScopeId(uint value) { }

	public void set_ScopeId(long value) { }

	private static byte[] ThrowAddressNullException() { }

	public override string ToString() { }

	public bool TryFormat(Span<char> destination, out int charsWritten) { }

	public static bool TryParse(ReadOnlySpan<char> ipSpan, out IPAddress address) { }

	public static bool TryParse(string ipString, out IPAddress address) { }

	public bool TryWriteBytes(Span<byte> destination, out int bytesWritten) { }

	private void WriteIPv4Bytes(Span<byte> destination) { }

	private void WriteIPv6Bytes(Span<byte> destination) { }

}

