namespace Fusion;

[NetworkStructWeaved(14)]
public struct NetworkTRSPData : Action<int>
{
	public const int WORDS = null; //Field offset: 0x0
	internal const int BYTE_OF_AREA_OF_INTEREST_OVERRIDE = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF_TELEPORT_KEY = null; //Field offset: 0x0
	internal const int BYTE_OF_TELEPORT_KEY = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF_SCALE = null; //Field offset: 0x0
	internal const int BYTE_OF_SCALE = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF_ROTATION = null; //Field offset: 0x0
	internal const int BYTE_OF_ROTATION = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF_POSITION = null; //Field offset: 0x0
	internal const int BYTE_OF_POSITION = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF_PARENT = null; //Field offset: 0x0
	internal const int BYTE_OF_PARENT = null; //Field offset: 0x0
	public const int WORD_COUNT = null; //Field offset: 0x0
	public const int SIZE = null; //Field offset: 0x0
	private const uint __STATIC_ASSERT_ENSURE_PERFECT_FIT = null; //Field offset: 0x0
	internal const int ROTATION_W = null; //Field offset: 0x0
	internal const int ROTATION_Z = null; //Field offset: 0x0
	internal const int ROTATION_Y = null; //Field offset: 0x0
	internal const int ROTATION_X = null; //Field offset: 0x0
	internal const int POSITION_Z = null; //Field offset: 0x0
	internal const int POSITION_Y = null; //Field offset: 0x0
	internal const int POSITION_X = null; //Field offset: 0x0
	public const int POSITION_OFFSET = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF_AREA_OF_INTEREST_OVERRIDE = null; //Field offset: 0x0
	public NetworkBehaviourId Parent; //Field offset: 0x0
	public Vector3 Position; //Field offset: 0x8
	public Quaternion Rotation; //Field offset: 0x14
	public Vector3Compressed Scale; //Field offset: 0x24
	public int TeleportKey; //Field offset: 0x30
	public NetworkId AreaOfInterestOverride; //Field offset: 0x34

	public static NetworkBehaviourId NonNetworkedParent
	{
		 get { } //Length: 8
	}

	public static NetworkBehaviourId get_NonNetworkedParent() { }

}

