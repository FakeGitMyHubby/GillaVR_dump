namespace UnityEngine.Rendering;

[BurstCompile(DisableSafetyChecks = True, OptimizeFor = 1)]
internal struct AllocateBinsPerBatch : T
{
	[ReadOnly]
	public BinningConfig binningConfig; //Field offset: 0x0
	[ReadOnly]
	public NativeList<DrawBatch> drawBatches; //Field offset: 0x8
	[ReadOnly]
	public NativeArray<int> drawInstanceIndices; //Field offset: 0x10
	[ReadOnly]
	public RenderWorld renderWorld; //Field offset: 0x20
	[ReadOnly]
	public NativeArray<byte> rendererVisibilityMasks; //Field offset: 0x1F0
	[ReadOnly]
	public NativeArray<byte> rendererMeshLodSettings; //Field offset: 0x200
	[NativeDisableContainerSafetyRestriction]
	[NoAlias]
	[WriteOnly]
	public NativeArray<int> batchBinAllocOffsets; //Field offset: 0x210
	[NativeDisableContainerSafetyRestriction]
	[NoAlias]
	[WriteOnly]
	public NativeArray<int> batchBinCounts; //Field offset: 0x220
	[DeallocateOnJobCompletion]
	[NativeDisableContainerSafetyRestriction]
	[NoAlias]
	public NativeArray<int> binAllocCounter; //Field offset: 0x230
	[NativeDisableContainerSafetyRestriction]
	[NoAlias]
	[WriteOnly]
	public NativeArray<short> binConfigIndices; //Field offset: 0x240
	[NativeDisableContainerSafetyRestriction]
	[NoAlias]
	[WriteOnly]
	public NativeArray<int> binVisibleInstanceCounts; //Field offset: 0x250
	[ReadOnly]
	public int debugCounterIndexBase; //Field offset: 0x260
	[NativeDisableContainerSafetyRestriction]
	[NoAlias]
	public NativeArray<int> splitDebugCounters; //Field offset: 0x268

	public void Execute(int batchIndex) { }

	private static int GetPrimitiveCount(int indexCount, MeshTopology topology, bool nativeQuads) { }

	private bool IsInstanceFlipped(int rendererIndex) { }

	private bool IsMeshLodVisible(int batchLodLevel, int rendererIndex, bool supportsCrossFade) { }

}

