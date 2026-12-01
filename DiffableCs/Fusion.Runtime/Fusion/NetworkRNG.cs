namespace Fusion;

public struct NetworkRNG : T
{
	public const int SIZE = null; //Field offset: 0x0
	public const uint MAX = null; //Field offset: 0x0
	internal const double FP_32_32_ToUnitDoubleInclusive = null; //Field offset: 0x0
	internal const double FP_32_32_ToUnitDoubleExclusive = null; //Field offset: 0x0
	internal const float FP_8_24_ToUnitSingleInclusive = null; //Field offset: 0x0
	internal const float FP_8_24_ToUnitSingleExclusive = null; //Field offset: 0x0
	private ulong state; //Field offset: 0x0
	private ulong inc; //Field offset: 0x8

	public NetworkRNG Peek
	{
		 get { } //Length: 12
	}

	public NetworkRNG(int seed) { }

	public NetworkRNG get_Peek() { }

	public override int GetHashCode() { }

	public ulong Next(ulong minInclusive, ulong maxExclusive) { }

	public long Next(long minInclusive, long maxExclusive) { }

	public uint Next(uint minInclusive, uint maxExclusive) { }

	public int Next(int minInclusive, int maxExclusive) { }

	public float Next() { }

	public uint Next(uint maxExclusive) { }

	public ulong Next(ulong maxExclusive) { }

	public double NextDouble() { }

	public double NextDoubleExclusive() { }

	public uint NextInclusive(uint minInclusive, uint maxInclusive) { }

	public double NextInclusive(double minInclusive, double maxInclusive) { }

	public float NextInclusive(float minInclusive, float maxInclusive) { }

	public ulong NextInclusive(ulong minInclusive, ulong maxInclusive) { }

	public long NextInclusive(long minInclusive, long maxInclusive) { }

	public uint NextInclusive(uint maxInclusive) { }

	public ulong NextInclusive(ulong maxInclusive) { }

	public int NextInclusive(int minInclusive, int maxInclusive) { }

	public int NextInt32() { }

	public long NextInt64() { }

	public float NextSingle() { }

	public float NextSingleExclusive() { }

	private static ulong NextSplitMix64(ref ulong x) { }

	public uint NextUInt32() { }

	public ulong NextUInt64() { }

	public int RangeExclusive(int minExclusive, int maxExclusive) { }

	public uint RangeExclusive(uint minExclusive, uint maxExclusive) { }

	public double RangeInclusive(double minInclusive, double maxInclusive) { }

	public float RangeInclusive(float minInclusive, float maxInclusive) { }

	public int RangeInclusive(int minInclusive, int maxInclusive) { }

	public uint RangeInclusive(uint minInclusive, uint maxInclusive) { }

}

