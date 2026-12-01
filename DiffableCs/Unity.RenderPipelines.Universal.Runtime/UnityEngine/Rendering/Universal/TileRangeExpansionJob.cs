namespace UnityEngine.Rendering.Universal;

internal struct TileRangeExpansionJob : T
{
	public NativeArray<InclusiveRange> tileRanges; //Field offset: 0x0
	public NativeArray<uint> tileMasks; //Field offset: 0x10
	public int rangesPerItem; //Field offset: 0x20
	public int itemsPerTile; //Field offset: 0x24
	public int wordsPerTile; //Field offset: 0x28
	public int2 tileResolution; //Field offset: 0x2C

	public void Execute(int jobIndex) { }

}

