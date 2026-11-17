namespace UnityEngine.Rendering.Universal;

[BurstCompile(FloatMode = 3, DisableSafetyChecks = True, OptimizeFor = 1)]
internal struct TileRangeExpansionJob : AlignOfHelper<XrPosef>
{
	[ReadOnly]
	public NativeArray<InclusiveRange> tileRanges; //Field offset: 0x0
	[NativeDisableParallelForRestriction]
	public NativeArray<uint> tileMasks; //Field offset: 0x10
	public int rangesPerItem; //Field offset: 0x20
	public int itemsPerTile; //Field offset: 0x24
	public int wordsPerTile; //Field offset: 0x28
	public int2 tileResolution; //Field offset: 0x2C

	public void Execute(int jobIndex) { }

}

