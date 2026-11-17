namespace Fusion;

internal struct SimulationMessageHeader
{
	internal const int BYTE_OF_PAYLOAD_NUM_BYTES = null; //Field offset: 0x0
	internal const int BYTE_OF_RELIABLE_KEY = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF_TARGET_OBJECT = null; //Field offset: 0x0
	internal const int BYTE_OF_TARGET_OBJECT = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF_MESSAGE_TYPE = null; //Field offset: 0x0
	internal const int BYTE_OF_MESSAGE_TYPE = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF_TARGET_PLAYER = null; //Field offset: 0x0
	internal const int BYTE_OF_TARGET_PLAYER = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF_SOURCE_PLAYER = null; //Field offset: 0x0
	internal const int BYTE_OF_SOURCE_PLAYER = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF_PAYLOAD_NUM_BYTES = null; //Field offset: 0x0
	private const uint __STATIC_ASSERT_ENSURE_PERFECT_FIT = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF_FLAGS = null; //Field offset: 0x0
	internal const int BYTE_OF_FLAGS = null; //Field offset: 0x0
	public const int WORD_COUNT = null; //Field offset: 0x0
	public const int SIZE = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF_RELIABLE_KEY = null; //Field offset: 0x0
	public SimulationMessageHeaderFlags Flags; //Field offset: 0x0
	public int PayloadNumBytes; //Field offset: 0x4
	public PlayerRef SourcePlayer; //Field offset: 0x8
	public PlayerRef TargetPlayer; //Field offset: 0xC
	public ReliableKey ReliableKey; //Field offset: 0x10
	public uint MessageType; //Field offset: 0x10
	public NetworkBehaviourId TargetObject; //Field offset: 0x14

	[IsReadOnly]
	public override string ToString() { }

	public static bool TryRead(ReadBuffer buffer, out SimulationMessageHeader header) { }

	public static void Write(WriteBuffer buffer, in SimulationMessageHeader header) { }

}

