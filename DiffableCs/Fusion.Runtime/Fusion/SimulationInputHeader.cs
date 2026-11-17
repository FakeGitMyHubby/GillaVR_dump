namespace Fusion;

public struct SimulationInputHeader
{
	public const int SIZE = null; //Field offset: 0x0
	public const int WORD_COUNT = null; //Field offset: 0x0
	internal const int BYTE_OF_TICK = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF_TICK = null; //Field offset: 0x0
	internal const int BYTE_OF_INTERP_ALPHA = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF_INTERP_ALPHA = null; //Field offset: 0x0
	internal const int BYTE_OF_INTERP_FROM = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF_INTERP_FROM = null; //Field offset: 0x0
	internal const int BYTE_OF_INTERP_TO = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF_INTERP_TO = null; //Field offset: 0x0
	private const uint __STATIC_ASSERT_ENSURE_PERFECT_FIT = null; //Field offset: 0x0
	public Tick Tick; //Field offset: 0x0
	public float InterpAlpha; //Field offset: 0x4
	public Tick InterpFrom; //Field offset: 0x8
	public Tick InterpTo; //Field offset: 0xC

}

