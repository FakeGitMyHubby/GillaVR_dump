namespace Fusion;

[NetworkStructWeaved(4)]
public struct NetworkRNG : Action<long>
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
		[IsReadOnly]
		 get { } //Length: 12
	}

	public NetworkRNG(int seed) { }

	[IsReadOnly]
	public NetworkRNG get_Peek() { }

	[IsReadOnly]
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

	[Obsolete("Prefer using Next")]
	public int RangeExclusive(int minExclusive, int maxExclusive) { }

	[Obsolete("Prefer using Next")]
	public uint RangeExclusive(uint minExclusive, uint maxExclusive) { }

	[Obsolete("Prefer using NextInclusive")]
	public double RangeInclusive(double minInclusive, double maxInclusive) { }

	[Obsolete("Prefer using NextInclusive")]
	public float RangeInclusive(float minInclusive, float maxInclusive) { }

	[Obsolete("Prefer using NextInclusive")]
	public int RangeInclusive(int minInclusive, int maxInclusive) { }

	[Obsolete("Prefer using NextInclusive")]
	public uint RangeInclusive(uint minInclusive, uint maxInclusive) { }

}

