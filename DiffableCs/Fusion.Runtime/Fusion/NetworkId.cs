namespace Fusion;

public struct NetworkId : IStyleValue<FontDefinition>, T, IStyleDataGroup<TransformData>, T
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal int <.cctor>b__39_0(double a, double b) { }

	}

	public const int BLOCK_SIZE = null; //Field offset: 0x0
	public const int ALIGNMENT = null; //Field offset: 0x0
	private static readonly EqualityComparer <Comparer>k__BackingField; //Field offset: 0x0
	internal const int MAX_RESERVED_ID = null; //Field offset: 0x0
	private const uint RAW_RUNTIME_CONFIG = null; //Field offset: 0x0
	private const uint RAW_PLAYER_REF_DATA_ARRAY = null; //Field offset: 0x0
	private const uint RAW_SCENE_INFO = null; //Field offset: 0x0
	private const uint RAW_PHYSICS_INFO = null; //Field offset: 0x0
	public const int SIZE = null; //Field offset: 0x0
	public const int WORD_COUNT = null; //Field offset: 0x0
	internal const int BYTE_OF_RAW = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF_RAW = null; //Field offset: 0x0
	private const uint __STATIC_ASSERT_ENSURE_PERFECT_FIT = null; //Field offset: 0x0
	public uint Raw; //Field offset: 0x0

	public static EqualityComparer Comparer
	{
		 get { } //Length: 88
	}

	public bool IsReserved
	{
		 get { } //Length: 20
	}

	public bool IsValid
	{
		 get { } //Length: 16
	}

	public static NetworkId None
	{
		 get { } //Length: 8
	}

	internal static NetworkId PhysicsInfo
	{
		 get { } //Length: 8
	}

	internal static NetworkId RuntimeConfig
	{
		 get { } //Length: 8
	}

	internal static NetworkId SceneInfo
	{
		 get { } //Length: 8
	}

	private static NetworkId() { }

	internal NetworkId(uint raw) { }

	public int CompareTo(NetworkId other) { }

	public override bool Equals(object obj) { }

	public bool Equals(NetworkId other) { }

	public static NetworkId FromRaw(uint value) { }

	public static EqualityComparer get_Comparer() { }

	public bool get_IsReserved() { }

	public bool get_IsValid() { }

	public static NetworkId get_None() { }

	internal static NetworkId get_PhysicsInfo() { }

	internal static NetworkId get_RuntimeConfig() { }

	internal static NetworkId get_SceneInfo() { }

	public override int GetHashCode() { }

	public static bool op_Equality(NetworkId a, NetworkId b) { }

	public static bool op_Implicit(NetworkId id) { }

	public static bool op_Inequality(NetworkId a, NetworkId b) { }

	public static NetworkId Read(NetBitBuffer* buffer) { }

	private int System.IComparable.CompareTo(object obj) { }

	public string ToNamePrefixString() { }

	public override string ToString() { }

	internal static Nullable<NetworkId> TryRead(NetBitBuffer* buffer) { }

	internal static Nullable<NetworkId> TryRead(ref NetBitBufferManaged buffer) { }

	public static void Write(NetBitBuffer* buffer, NetworkId id) { }

	public void Write(NetBitBuffer* buffer) { }

	internal static void Write(ref NetBitBufferManaged buffer, NetworkId id) { }

	internal void Write(ref NetBitBufferManaged buffer) { }

}

