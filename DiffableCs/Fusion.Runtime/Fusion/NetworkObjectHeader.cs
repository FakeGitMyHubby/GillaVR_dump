namespace Fusion;

[InlineHelp]
[NetworkStructWeaved(20)]
public struct NetworkObjectHeader : T, Action<RestoreIOSPurchasesResult>
{
	[CompilerGenerated]
	[UnsafeValueType]
	public struct <RawGuidValue>e__FixedBuffer
	{
		public long FixedElementField; //Field offset: 0x0

	}

	public const int WORDS = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF_BEHAVIOUR_COUNT = null; //Field offset: 0x0
	internal const int BYTE_OF_TYPE = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF_TYPE = null; //Field offset: 0x0
	internal const int BYTE_OF_NESTING_ROOT = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF_NESTING_ROOT = null; //Field offset: 0x0
	internal const int BYTE_OF_NESTING_KEY = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF_NESTING_KEY = null; //Field offset: 0x0
	internal const int BYTE_OF_FLAGS = null; //Field offset: 0x0
	internal const int BYTE_OF_BEHAVIOUR_COUNT = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF_FLAGS = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF_INPUT_AUTHORITY = null; //Field offset: 0x0
	internal const int BYTE_OF_STATE_AUTHORITY = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF_STATE_AUTHORITY = null; //Field offset: 0x0
	internal const int BYTE_OF_PLAYER_FLAGS = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF_PLAYER_FLAGS = null; //Field offset: 0x0
	internal const int BYTE_OF_PLUGIN_VERSION = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF_PLUGIN_VERSION = null; //Field offset: 0x0
	internal const int BYTE_OF__PADDING = null; //Field offset: 0x0
	internal const int BYTE_OF_INPUT_AUTHORITY = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF_WORD_COUNT = null; //Field offset: 0x0
	internal const int BYTE_OF_WORD_COUNT = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF_ID = null; //Field offset: 0x0
	public const int PLAYER_FLAGS_WORD = null; //Field offset: 0x0
	public const int STATE_AUTHORITY_WORD = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF__PADDING = null; //Field offset: 0x0
	public const int PLUGIN_VERSION_WORD = null; //Field offset: 0x0
	internal const int READ_ONLY_WORD_COUNT = null; //Field offset: 0x0
	public const int SIZE = null; //Field offset: 0x0
	public const int WORD_COUNT = null; //Field offset: 0x0
	internal const int BYTE_OF_ID = null; //Field offset: 0x0
	private const uint __STATIC_ASSERT_ENSURE_PERFECT_FIT = null; //Field offset: 0x0
	public NetworkId Id; //Field offset: 0x0
	public readonly short WordCount; //Field offset: 0x4
	public readonly short BehaviourCount; //Field offset: 0x6
	public readonly NetworkObjectTypeId Type; //Field offset: 0x8
	public readonly NetworkId NestingRoot; //Field offset: 0x10
	public readonly NetworkObjectNestingKey NestingKey; //Field offset: 0x14
	public readonly NetworkObjectHeaderFlags Flags; //Field offset: 0x18
	public PlayerRef InputAuthority; //Field offset: 0x1C
	public PlayerRef StateAuthority; //Field offset: 0x20
	internal NetworkObjectHeaderPlayerDataFlags PlayerFlags; //Field offset: 0x24
	internal uint PluginVersion; //Field offset: 0x28
	[FixedBuffer(typeof(int), 9)]
	private <_padding>e__FixedBuffer _padding; //Field offset: 0x2C

	public int ByteCount
	{
		[IsReadOnly]
		 get { } //Length: 12
	}

	public NetworkObjectHeader(NetworkId id, short wordCount, short behaviourCount, NetworkObjectTypeId type, NetworkId nestingRoot = null, NetworkObjectNestingKey nestingKey = null, NetworkObjectHeaderFlags flags = null) { }

	[IsReadOnly]
	public bool Equals(NetworkObjectHeader other) { }

	[IsReadOnly]
	public override bool Equals(object obj) { }

	[IsReadOnly]
	public int get_ByteCount() { }

	[IsReadOnly]
	public override int GetHashCode() { }

	public static bool op_Equality(NetworkObjectHeader left, NetworkObjectHeader right) { }

	public static bool op_Inequality(NetworkObjectHeader left, NetworkObjectHeader right) { }

	[IsReadOnly]
	public override string ToString() { }

}

