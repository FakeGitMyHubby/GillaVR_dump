namespace UnityEngine.Rendering;

internal struct DrawCommandOutputPerBatch : List<Values>
{
	public BinningConfig binningConfig; //Field offset: 0x0
	public NativeParallelHashMap<GPUArchetypeHandle, BatchID> batchIDs; //Field offset: 0x8
	public ReadOnly instanceDataBuffer; //Field offset: 0x18
	public NativeList<DrawBatch> drawBatches; //Field offset: 0x78
	public NativeArray<int> drawInstanceIndices; //Field offset: 0x80
	public RenderWorld renderWorld; //Field offset: 0x90
	public NativeArray<byte> rendererVisibilityMasks; //Field offset: 0x260
	public NativeArray<byte> rendererMeshLodSettings; //Field offset: 0x270
	public NativeArray<byte> rendererCrossFadeValues; //Field offset: 0x280
	public NativeArray<int> batchBinAllocOffsets; //Field offset: 0x290
	public NativeArray<int> batchBinCounts; //Field offset: 0x2A0
	public NativeArray<int> batchDrawCommandOffsets; //Field offset: 0x2B0
	public NativeArray<short> binConfigIndices; //Field offset: 0x2C0
	public NativeArray<int> binVisibleInstanceOffsets; //Field offset: 0x2D0
	public NativeArray<int> binVisibleInstanceCounts; //Field offset: 0x2E0
	public NativeArray<BatchCullingOutputDrawCommands> cullingOutput; //Field offset: 0x2F0
	public IndirectBufferLimits indirectBufferLimits; //Field offset: 0x300
	public GraphicsBufferHandle visibleInstancesBufferHandle; //Field offset: 0x308
	public GraphicsBufferHandle indirectArgsBufferHandle; //Field offset: 0x30C
	public NativeArray<IndirectBufferAllocInfo> indirectBufferAllocInfo; //Field offset: 0x310
	public NativeArray<IndirectDrawInfo> indirectDrawInfoGlobalArray; //Field offset: 0x320
	public NativeArray<IndirectInstanceInfo> indirectInstanceInfoGlobalArray; //Field offset: 0x330

	private int EncodeGPUInstanceIndexAndCrossFade(int rendererIndex, bool negateCrossFade) { }

	public void Execute(int batchIndex) { }

	private bool IsInstanceFlipped(int rendererIndex) { }

	private bool IsMeshLodVisible(int batchLodLevel, int rendererIndex, bool supportsCrossFade, ref bool negateCrossfade) { }

}

