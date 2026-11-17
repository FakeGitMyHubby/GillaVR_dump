namespace UnityEngine.UIElements.UIR;

internal class GpuUpdaterStaged`1
{
	private struct CopyInfo
	{
		public void* srcCpuBuffer; //Field offset: 0x0
		public GPUBuffer<T> dstGpuBuffer; //Field offset: 0x0
		public NativeSlice<GfxCopyBufferRange> pendingGpuCopies; //Field offset: 0x0

	}

	private struct CpuCopyJob : T
	{
		[ReadOnly]
		public NativeSlice<CpuCopyRange<T>> copyRanges; //Field offset: 0x0

		public void Execute(int index) { }

	}

	private struct CpuCopyRange
	{
		public byte* srcPtr; //Field offset: 0x0
		public byte* dstPtr; //Field offset: 0x0
		public int byteSize; //Field offset: 0x0

	}

	private struct PerFrameData
	{
		public int rangesToFree; //Field offset: 0x0

	}

	private struct PerFrameData
	{
		public int gpuCopyRangesToFree; //Field offset: 0x0
		public int gpuUpdateRangesToFree; //Field offset: 0x0
		public int cpuCopyRangesToFree; //Field offset: 0x0

	}

	private class StagingBufferInfo
	{
		public int frameUsed; //Field offset: 0x0
		public int usedCount; //Field offset: 0x0
		public int capacity; //Field offset: 0x0
		public NativeArray<T> cpuData; //Field offset: 0x0
		public GPUBuffer<T> gpuData; //Field offset: 0x0
		public List<CopyInfo<T>> pendingDataSets; //Field offset: 0x0

		public StagingBufferInfo() { }

	}

	private static readonly MemoryLabel k_MemoryLabel; //Field offset: 0x0
	private static readonly Comparison<DataSet<T>> k_DataSetSort; //Field offset: 0x0
	private static ProfilerMarker s_MarkerGpuMappingFence; //Field offset: 0x0
	private readonly GPUBufferType m_BufferType; //Field offset: 0x0
	private uint m_UpdateFence; //Field offset: 0x0
	private JobHandle m_PendingCpuCopyJob; //Field offset: 0x0
	private int m_TotalCpuCopyRanges; //Field offset: 0x0
	private int m_TotalDirtyCount; //Field offset: 0x0
	private int m_CurrentFrameIndex; //Field offset: 0x0
	private List<DataSet<T>> m_DirtyDataSets; //Field offset: 0x0
	private List<StagingBufferInfo<T>> m_AvailableStagingBuffers; //Field offset: 0x0
	private CircularRangeBuffer<CpuCopyRange<T>> m_CpuCopyRangesPool; //Field offset: 0x0
	private CircularRangeBuffer<GfxUpdateBufferRange> m_UpdateRangesPool; //Field offset: 0x0
	private CircularRangeBuffer<GfxCopyBufferRange> m_GpuCopyRangesPool; //Field offset: 0x0
	[CompilerGenerated]
	private readonly StagingMode <stagingMode>k__BackingField; //Field offset: 0x0
	private readonly uint[] m_SupportedBufferLengths; //Field offset: 0x0
	private readonly GpuBufferFlags m_StagingBufferFlags; //Field offset: 0x0
	private PerFrameData<T>[] m_FrameDataArray; //Field offset: 0x0
	private List<StagingBufferInfo<T>> m_StagingBuffers; //Field offset: 0x0

	private PerFrameData<T> currentFrameData
	{
		 get { } //Length: 56
	}

	public StagingMode stagingMode
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	private static GpuUpdaterStaged`1() { }

	public GpuUpdaterStaged`1(GPUBufferType bufferType, StagingMode stagingMode) { }

	public override void AdvanceFrame() { }

	private static void AlignIndexRange(ref uint start, ref uint count) { }

	private StagingBufferInfo<T> AllocateStagingBuffer(int requiredLength) { }

	public override void CompleteUpdate() { }

	protected override void Dispose(bool disposing) { }

	private StagingBufferInfo<T> FindOrAllocateBuffer(List<StagingBufferInfo<T>> availableBuffers, int requiredLength) { }

	private int FindSuitableBufferLength(int requiredLength) { }

	private void GatherAvailableStagingBuffers() { }

	private PerFrameData<T> get_currentFrameData() { }

	[CompilerGenerated]
	public StagingMode get_stagingMode() { }

	private void PrepareCopyRanges(DataSet<T> dataSet, StagingBufferInfo<T> stagingBuffer) { }

	public override void ProcessDataSet(DataSet<T> dataSet) { }

	private void PruneUnusedStagingBuffers() { }

	private void UpdateStagingBuffersCpuData(List<StagingBufferInfo<T>> stagingBuffers) { }

	private void UpdateStagingBuffersDirectly(List<StagingBufferInfo<T>> stagingBuffers) { }

	private void UpdateStagingBuffersGpuData(List<StagingBufferInfo<T>> stagingBuffers) { }

}

