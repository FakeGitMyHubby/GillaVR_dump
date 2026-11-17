namespace UnityEngine.UIElements.UIR;

internal class DataSet`1 : TValue
{
	private class PageInfo
	{
		public NativeArray<T> array; //Field offset: 0x0
		public int count; //Field offset: 0x0

		public PageInfo() { }

	}

	private static readonly MemoryLabel s_CpuMemoryLabel; //Field offset: 0x0
	public GPUBuffer<T> gpuData; //Field offset: 0x0
	public NativeArray<T> cpuData; //Field offset: 0x0
	public GPUBufferAllocator allocator; //Field offset: 0x0
	public List<Range<T>> dirtyRanges; //Field offset: 0x0
	public readonly uint elemStride; //Field offset: 0x0
	private uint m_DirtyRangeMin; //Field offset: 0x0
	private uint m_DirtyRangeMax; //Field offset: 0x0
	private uint m_TotalDirtyCount; //Field offset: 0x0
	[CompilerGenerated]
	private bool <disposed>k__BackingField; //Field offset: 0x0

	public uint dirtyRangeMax
	{
		 get { } //Length: 8
	}

	public uint dirtyRangeMin
	{
		 get { } //Length: 8
	}

	protected bool disposed
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public uint totalDirtyCount
	{
		 get { } //Length: 8
	}

	private static DataSet`1() { }

	public DataSet`1(GPUBufferType bufferType, bool mapped, uint totalCount) { }

	public void AddDirtyRange(uint start, uint count) { }

	public void ConsolidateRanges(float threshold = null) { }

	public void Dispose() { }

	protected virtual void Dispose(bool disposing) { }

	public uint get_dirtyRangeMax() { }

	public uint get_dirtyRangeMin() { }

	[CompilerGenerated]
	protected bool get_disposed() { }

	public uint get_totalDirtyCount() { }

	public void ResetDirtyRanges() { }

	[CompilerGenerated]
	private void set_disposed(bool value) { }

}

