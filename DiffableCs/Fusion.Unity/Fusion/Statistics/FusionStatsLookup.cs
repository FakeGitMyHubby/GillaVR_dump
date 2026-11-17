namespace Fusion.Statistics;

internal static class FusionStatsLookup
{
	private static readonly IFormatProvider _formatProvider; //Field offset: 0x0
	internal static readonly string[][] LOOKUP_TABLE_0; //Field offset: 0x8
	internal static readonly string[][] LOOKUP_TABLE_0_PERCENT; //Field offset: 0x10
	internal static readonly string[][] LOOKUP_TABLE_0ms; //Field offset: 0x18
	internal static readonly string[][] LOOKUP_TABLE_0_BYTES; //Field offset: 0x20
	internal static readonly string[][] LOOKUP_TABLE_0_00ms; //Field offset: 0x28

	private static FusionStatsLookup() { }

	internal static string GetValueText(float value, string[][] lookupTable, string fallbackFormat, float multiplierToMatchTable = null) { }

}

