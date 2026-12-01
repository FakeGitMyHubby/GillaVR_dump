namespace UnityEngine.Rendering;

internal struct AllocateBinsPerBatch : List<StunServer>
{
	public BinningConfig binningConfig; //Field offset: 0x0
	public NativeList<DrawBatch> drawBatches; //Field offset: 0x8
	public NativeArray<int> drawInstanceIndices; //Field offset: 0x10
	public RenderWorld renderWorld; //Field offset: 0x20
	public NativeArray<byte> rendererVisibilityMasks; //Field offset: 0x1F0
	public NativeArray<byte> rendererMeshLodSettings; //Field offset: 0x200
	public NativeArray<int> batchBinAllocOffsets; //Field offset: 0x210
	public NativeArray<int> batchBinCounts; //Field offset: 0x220
	public NativeArray<int> binAllocCounter; //Field offset: 0x230
	public NativeArray<short> binConfigIndices; //Field offset: 0x240
	public NativeArray<int> binVisibleInstanceCounts; //Field offset: 0x250
	public int debugCounterIndexBase; //Field offset: 0x260
	public NativeArray<int> splitDebugCounters; //Field offset: 0x268

	public void Execute(int batchIndex) { }

	private static int GetPrimitiveCount(int indexCount, MeshTopology topology, bool nativeQuads) { }

	private bool IsInstanceFlipped(int rendererIndex) { }

	private bool IsMeshLodVisible(int batchLodLevel, int rendererIndex, bool supportsCrossFade) { }

}

