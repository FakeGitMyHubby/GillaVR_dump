namespace UnityEngine.Rendering;

[BurstCompile(DisableSafetyChecks = True, OptimizeFor = 1)]
internal struct DrawCommandOutputPerBatch : T
{
	[ReadOnly]
	public BinningConfig binningConfig; //Field offset: 0x0
	[ReadOnly]
	public NativeParallelHashMap<GPUArchetypeHandle, BatchID> batchIDs; //Field offset: 0x8
	[ReadOnly]
	public ReadOnly instanceDataBuffer; //Field offset: 0x18
	[ReadOnly]
	public NativeList<DrawBatch> drawBatches; //Field offset: 0x78
	[ReadOnly]
	public NativeArray<int> drawInstanceIndices; //Field offset: 0x80
	[ReadOnly]
	public RenderWorld renderWorld; //Field offset: 0x90
	[ReadOnly]
	public NativeArray<byte> rendererVisibilityMasks; //Field offset: 0x260
	[ReadOnly]
	public NativeArray<byte> rendererMeshLodSettings; //Field offset: 0x270
	[ReadOnly]
	public NativeArray<byte> rendererCrossFadeValues; //Field offset: 0x280
	[DeallocateOnJobCompletion]
	[ReadOnly]
	public NativeArray<int> batchBinAllocOffsets; //Field offset: 0x290
	[DeallocateOnJobCompletion]
	[ReadOnly]
	public NativeArray<int> batchBinCounts; //Field offset: 0x2A0
	[DeallocateOnJobCompletion]
	[ReadOnly]
	public NativeArray<int> batchDrawCommandOffsets; //Field offset: 0x2B0
	[DeallocateOnJobCompletion]
	[ReadOnly]
	public NativeArray<short> binConfigIndices; //Field offset: 0x2C0
	[DeallocateOnJobCompletion]
	[ReadOnly]
	public NativeArray<int> binVisibleInstanceOffsets; //Field offset: 0x2D0
	[DeallocateOnJobCompletion]
	[ReadOnly]
	public NativeArray<int> binVisibleInstanceCounts; //Field offset: 0x2E0
	[ReadOnly]
	public NativeArray<BatchCullingOutputDrawCommands> cullingOutput; //Field offset: 0x2F0
	[ReadOnly]
	public IndirectBufferLimits indirectBufferLimits; //Field offset: 0x300
	[ReadOnly]
	public GraphicsBufferHandle visibleInstancesBufferHandle; //Field offset: 0x308
	[ReadOnly]
	public GraphicsBufferHandle indirectArgsBufferHandle; //Field offset: 0x30C
	[NativeDisableContainerSafetyRestriction]
	[NoAlias]
	public NativeArray<IndirectBufferAllocInfo> indirectBufferAllocInfo; //Field offset: 0x310
	[NativeDisableContainerSafetyRestriction]
	[NoAlias]
	public NativeArray<IndirectDrawInfo> indirectDrawInfoGlobalArray; //Field offset: 0x320
	[NativeDisableContainerSafetyRestriction]
	[NoAlias]
	public NativeArray<IndirectInstanceInfo> indirectInstanceInfoGlobalArray; //Field offset: 0x330

	private int EncodeGPUInstanceIndexAndCrossFade(int rendererIndex, bool negateCrossFade) { }

	public void Execute(int batchIndex) { }

	private bool IsInstanceFlipped(int rendererIndex) { }

	private bool IsMeshLodVisible(int batchLodLevel, int rendererIndex, bool supportsCrossFade, ref bool negateCrossfade) { }

}

