namespace UnityEngine.Rendering;

internal struct IndirectBufferContextStorage : List<UxmlSerializedDataOverride>
{
	private const int kAllocatorCount = null; //Field offset: 0x0
	internal const int kInstanceInfoGpuOffsetMultiplier = null; //Field offset: 0x0
	private IndirectBufferLimits m_BufferLimits; //Field offset: 0x0
	private GraphicsBuffer m_InstanceBuffer; //Field offset: 0x8
	private GraphicsBuffer m_InstanceInfoBuffer; //Field offset: 0x10
	private NativeArray<IndirectInstanceInfo> m_InstanceInfoStaging; //Field offset: 0x18
	private GraphicsBuffer m_DispatchArgsBuffer; //Field offset: 0x28
	private GraphicsBuffer m_DrawArgsBuffer; //Field offset: 0x30
	private GraphicsBuffer m_DrawInfoBuffer; //Field offset: 0x38
	private NativeArray<IndirectDrawInfo> m_DrawInfoStaging; //Field offset: 0x40
	private int m_ContextAllocCounter; //Field offset: 0x50
	private NativeHashMap<EntityId, int> m_ContextIndexFromViewID; //Field offset: 0x58
	private NativeList<IndirectBufferContext> m_Contexts; //Field offset: 0x60
	private NativeArray<IndirectBufferAllocInfo> m_ContextAllocInfo; //Field offset: 0x68
	private NativeArray<int> m_AllocationCounters; //Field offset: 0x78

	public NativeArray<int> allocationCounters
	{
		 get { } //Length: 12
	}

	public GraphicsBuffer dispatchArgsBuffer
	{
		 get { } //Length: 8
	}

	public GraphicsBuffer drawArgsBuffer
	{
		 get { } //Length: 8
	}

	public GraphicsBuffer drawInfoBuffer
	{
		 get { } //Length: 8
	}

	public NativeArray<IndirectDrawInfo> drawInfoGlobalArray
	{
		 get { } //Length: 12
	}

	public GraphicsBufferHandle indirectDrawArgsBufferHandle
	{
		 get { } //Length: 24
	}

	public GraphicsBuffer instanceBuffer
	{
		 get { } //Length: 8
	}

	public GraphicsBuffer instanceInfoBuffer
	{
		 get { } //Length: 8
	}

	public NativeArray<IndirectInstanceInfo> instanceInfoGlobalArray
	{
		 get { } //Length: 12
	}

	public GraphicsBufferHandle visibleInstanceBufferHandle
	{
		 get { } //Length: 24
	}

	private void AllocateDrawBuffers(int maxDrawCount) { }

	private void AllocateInstanceBuffers(int maxInstanceCount) { }

	public void ClearContextsAndGrowBuffers() { }

	public void CopyFromStaging(CommandBuffer cmd, in IndirectBufferAllocInfo allocInfo) { }

	public void Dispose() { }

	private void FreeDrawBuffers() { }

	private void FreeInstanceBuffers() { }

	public NativeArray<int> get_allocationCounters() { }

	public GraphicsBuffer get_dispatchArgsBuffer() { }

	public GraphicsBuffer get_drawArgsBuffer() { }

	public GraphicsBuffer get_drawInfoBuffer() { }

	public NativeArray<IndirectDrawInfo> get_drawInfoGlobalArray() { }

	public GraphicsBufferHandle get_indirectDrawArgsBufferHandle() { }

	public GraphicsBuffer get_instanceBuffer() { }

	public GraphicsBuffer get_instanceInfoBuffer() { }

	public NativeArray<IndirectInstanceInfo> get_instanceInfoGlobalArray() { }

	public GraphicsBufferHandle get_visibleInstanceBufferHandle() { }

	public IndirectBufferAllocInfo GetAllocInfo(int contextIndex) { }

	public NativeArray<IndirectBufferAllocInfo> GetAllocInfoSubArray(int contextIndex) { }

	public IndirectBufferContext GetBufferContext(int contextIndex) { }

	public IndirectBufferLimits GetLimits(int contextIndex) { }

	private void GrowBuffers() { }

	public IndirectBufferContextHandles ImportBuffers(RenderGraph renderGraph) { }

	public void Init() { }

	private void ResetAllocators() { }

	public void SetBufferContext(int contextIndex, IndirectBufferContext ctx) { }

	private void SyncContexts() { }

	public int TryAllocateContext(EntityId viewID) { }

	public int TryGetContextIndex(EntityId viewID) { }

}

