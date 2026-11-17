namespace UnityEngine.UIElements.UIR;

internal class NativePagedList`1 : T
{
	private struct DeferredArray
	{
		public NativeArray<T> array; //Field offset: 0x0
		public int framesRemaining; //Field offset: 0x0

	}

	private struct NativeArrayAllocator
	{
		private Allocator m_Allocator; //Field offset: 0x0
		private MemoryLabel m_MemoryLabel; //Field offset: 0x0

		public NativeArrayAllocator(string profilerName, Allocator allocator) { }

		public NativeArray<T> CreateArray(int length, NativeArrayOptions options = null) { }

	}

	private readonly int k_PoolCapacity; //Field offset: 0x0
	private List<NativeArray<T>> m_Pages; //Field offset: 0x0
	private NativeArray<T> m_LastPage; //Field offset: 0x0
	private int m_CountInLastPage; //Field offset: 0x0
	private readonly NativeArrayAllocator<T> m_FirstPageAllocator; //Field offset: 0x0
	private readonly NativeArrayAllocator<T> m_OtherPagesAllocator; //Field offset: 0x0
	private List<NativeSlice<T>> m_Enumerator; //Field offset: 0x0
	[CompilerGenerated]
	private bool <disposed>k__BackingField; //Field offset: 0x0

	protected bool disposed
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public NativePagedList`1(int poolCapacity, string profilerName, Allocator firstPageAllocator = null, Allocator otherPagesAllocator = null) { }

	public void Add(ref T data) { }

	public void Add(T data) { }

	public void Dispose() { }

	protected void Dispose(bool disposing) { }

	[CompilerGenerated]
	protected bool get_disposed() { }

	public int GetCount() { }

	public List<NativeSlice<T>> GetPages() { }

	public void Reset() { }

	[CompilerGenerated]
	private void set_disposed(bool value) { }

}

