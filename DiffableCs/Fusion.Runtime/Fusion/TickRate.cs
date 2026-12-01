namespace Fusion;

public struct TickRate
{
	public sealed class EqualityComparer : IReadOnlyList<ParameterExpression>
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
			 get { } //Length: 32
		}

		public double ClientTickDelta
		{
			 get { } //Length: 32
		}

		public int ClientTickStride
		{
			 get { } //Length: 8
		}

		public double ServerSendDelta
		{
			 get { } //Length: 32
		}

		public double ServerTickDelta
		{
			 get { } //Length: 32
		}

		public int ServerTickStride
		{
			 get { } //Length: 16
		}

		internal Resolved(int client, int clientSend, int server, int serverSend) { }

		public double get_ClientSendDelta() { }

		public double get_ClientTickDelta() { }

		public int get_ClientTickStride() { }

		public double get_ServerSendDelta() { }

		public double get_ServerTickDelta() { }

		public int get_ServerTickStride() { }

		private static double Inverse(int rate) { }

		public override string ToString() { }

	}

	public struct Selection
	{
		public int Client; //Field offset: 0x0
		public int ServerTickInterval; //Field offset: 0x4
		public int ServerIndex; //Field offset: 0x4
		public int ClientSendInterval; //Field offset: 0x8
		public int ClientSendIndex; //Field offset: 0x8
		public int ServerSendInterval; //Field offset: 0xC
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

	public int Client
	{
		 get { } //Length: 8
	}

	public int Count
	{
		 get { } //Length: 8
	}

	internal static Selection Default
	{
		 get { } //Length: 16
	}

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

	public static TickRate Get(int rate) { }

	public int get_Client() { }

	public int get_Count() { }

	internal static Selection get_Default() { }

	public int get_Item(int index) { }

	internal static Selection get_SharedDefault() { }

	internal static Selection get_Zero() { }

	internal static Selection GetDefault(GameMode forMode) { }

	public int GetDivisor(int index) { }

	public int GetTickRate(int index) { }

	public static bool IsValid(TickRate rate) { }

	public static bool IsValid(int rate) { }

	public static Resolved Resolve(Selection selection) { }

	public int[] ToArray() { }

	public ValidateResult ValidateSelection(Selection selected) { }

}

