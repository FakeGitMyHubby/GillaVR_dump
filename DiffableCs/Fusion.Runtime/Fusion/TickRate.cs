namespace Fusion;

[DefaultMember("Item")]
public struct TickRate
{
	public sealed class EqualityComparer : T
	{

		public EqualityComparer() { }

		public bool Equals(Tick x, Tick y) { }

		public int GetHashCode(Tick obj) { }

	}

	public struct Resolved
	{
		public const int WORDS = null; //Field offset: 0x0
		public const int SIZE = null; //Field offset: 0x0
		public const int WORD_COUNT = null; //Field offset: 0x0
		internal const int BYTE_OF_CLIENT = null; //Field offset: 0x0
		internal const int BYTE_COUNT_OF_CLIENT = null; //Field offset: 0x0
		internal const int BYTE_OF_CLIENT_SEND = null; //Field offset: 0x0
		internal const int BYTE_COUNT_OF_CLIENT_SEND = null; //Field offset: 0x0
		internal const int BYTE_OF_SERVER = null; //Field offset: 0x0
		internal const int BYTE_COUNT_OF_SERVER = null; //Field offset: 0x0
		internal const int BYTE_OF_SERVER_SEND = null; //Field offset: 0x0
		internal const int BYTE_COUNT_OF_SERVER_SEND = null; //Field offset: 0x0
		private const uint __STATIC_ASSERT_ENSURE_PERFECT_FIT = null; //Field offset: 0x0
		public int Client; //Field offset: 0x0
		public int ClientSend; //Field offset: 0x4
		public int Server; //Field offset: 0x8
		public int ServerSend; //Field offset: 0xC

		public double ClientSendDelta
		{
			[IsReadOnly]
			 get { } //Length: 32
		}

		public double ClientTickDelta
		{
			[IsReadOnly]
			 get { } //Length: 32
		}

		public int ClientTickStride
		{
			[IsReadOnly]
			 get { } //Length: 8
		}

		public double ServerSendDelta
		{
			[IsReadOnly]
			 get { } //Length: 32
		}

		public double ServerTickDelta
		{
			[IsReadOnly]
			 get { } //Length: 32
		}

		public int ServerTickStride
		{
			[IsReadOnly]
			 get { } //Length: 16
		}

		internal Resolved(int client, int clientSend, int server, int serverSend) { }

		[IsReadOnly]
		public double get_ClientSendDelta() { }

		[IsReadOnly]
		public double get_ClientTickDelta() { }

		[IsReadOnly]
		public int get_ClientTickStride() { }

		[IsReadOnly]
		public double get_ServerSendDelta() { }

		[IsReadOnly]
		public double get_ServerTickDelta() { }

		[IsReadOnly]
		public int get_ServerTickStride() { }

		private static double Inverse(int rate) { }

		[IsReadOnly]
		public override string ToString() { }

	}

	public struct Selection
	{
		[DisplayName("Client & Server Tick Rate")]
		[InlineHelp]
		[RangeEx(8, 256)]
		public int Client; //Field offset: 0x0
		[DisplayName("Server Tick Rate")]
		[InlineHelp]
		[TickRateDivisor("Client", "ServerIndex", True)]
		public int ServerTickInterval; //Field offset: 0x4
		[LastSupportedVersion("2.0")]
		[Obsolete("Use ServerTickInterval instead.")]
		public int ServerIndex; //Field offset: 0x4
		[DisplayName("Client Send Rate")]
		[InlineHelp]
		[TickRateDivisor("Client", "ClientSendIndex", False)]
		public int ClientSendInterval; //Field offset: 0x8
		[LastSupportedVersion("2.0")]
		[Obsolete("Use ClientSendInterval instead.")]
		public int ClientSendIndex; //Field offset: 0x8
		[DisplayName("Server Send Rate")]
		[InlineHelp]
		[TickRateDivisor("Client", "ServerSendIndex", False)]
		public int ServerSendInterval; //Field offset: 0xC
		[LastSupportedVersion("2.0")]
		[Obsolete("Use ServerSendInterval instead.")]
		public int ServerSendIndex; //Field offset: 0xC

		internal void Clamp() { }

		internal int ClampToValidInterval(int interval, int minResultingRate = null) { }

		internal static int ClampToValidInterval(int tickRate, int interval, int minResultingRate = null) { }

		public bool ConvertObsoleteIndicesToIntervals() { }

		internal bool IsValidForShared(out string invalidReason) { }

		internal bool IsValidInterval(int interval, int minResultingRate = null) { }

		internal static bool IsValidInterval(int tickRate, int interval, int minResultingRate = null) { }

		public ValidateResult Validate() { }

	}

	internal const int SharedMax = null; //Field offset: 0x0
	internal const int Min = null; //Field offset: 0x0
	internal const int Max = null; //Field offset: 0x0
	private const int MinSend = null; //Field offset: 0x0
	internal const int MinInterval = null; //Field offset: 0x0
	internal const int MaxInterval = null; //Field offset: 0x0

	[LastSupportedVersion("2.0")]
	[Obsolete("Use TickRate.Selection.Client or TickRate.Resolved.Client instead.", True)]
	public int Client
	{
		[IsReadOnly]
		 get { } //Length: 8
	}

	[LastSupportedVersion("2.0")]
	[Obsolete("TickRate no longer stores rate values, use TickRate.Selection instead.", True)]
	public int Count
	{
		[IsReadOnly]
		 get { } //Length: 8
	}

	internal static Selection Default
	{
		 get { } //Length: 16
	}

	[LastSupportedVersion("2.0")]
	[Obsolete("TickRate no longer stores rate values, use TickRate.Selection instead.", True)]
	public int Item
	{
		 get { } //Length: 8
	}

	internal static Selection SharedDefault
	{
		 get { } //Length: 16
	}

	internal static Selection Zero
	{
		 get { } //Length: 12
	}

	public Selection ClampSelection(Selection selection) { }

	[LastSupportedVersion("2.0")]
	[Obsolete("TickRate no longer stores rate values, use TickRate.Selection instead.", True)]
	public static TickRate Get(int rate) { }

	[IsReadOnly]
	public int get_Client() { }

	[IsReadOnly]
	public int get_Count() { }

	internal static Selection get_Default() { }

	public int get_Item(int index) { }

	internal static Selection get_SharedDefault() { }

	internal static Selection get_Zero() { }

	internal static Selection GetDefault(GameMode forMode) { }

	[LastSupportedVersion("2.0")]
	[Obsolete("TickRate no longer stores rate values, use TickRate.Selection instead.", True)]
	public int GetDivisor(int index) { }

	[LastSupportedVersion("2.0")]
	[Obsolete("TickRate no longer stores rate values, use TickRate.Selection instead.", True)]
	public int GetTickRate(int index) { }

	[LastSupportedVersion("2.0")]
	[Obsolete("TickRate no longer stores rate values.", True)]
	public static bool IsValid(TickRate rate) { }

	public static bool IsValid(int rate) { }

	public static Resolved Resolve(Selection selection) { }

	[LastSupportedVersion("2.0")]
	[Obsolete("TickRate no longer stores rate values, use TickRate.Selection instead.", True)]
	public int[] ToArray() { }

	[LastSupportedVersion("2.0")]
	[Obsolete("Use TickRate.Selection.Validate instead.")]
	public ValidateResult ValidateSelection(Selection selected) { }

}

