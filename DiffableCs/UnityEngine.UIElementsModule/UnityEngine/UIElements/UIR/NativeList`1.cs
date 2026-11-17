namespace UnityEngine.UIElements.UIR;

internal class NativeList`1 : TValue
{
	private struct AllocToFree
	{
		public Alloc alloc; //Field offset: 0x0
		public Page page; //Field offset: 0x18
		public bool vertices; //Field offset: 0x20

	}

	private readonly MemoryLabel m_MemoryLabel; //Field offset: 0x0
	private readonly int m_MaxQueuedFrameCount; //Field offset: 0x0
	private NativeArray<T> m_NativeArray; //Field offset: 0x0
	private int m_Count; //Field offset: 0x0
	private List<DeferredArray<T>> m_DeferredArrays; //Field offset: 0x0
	[CompilerGenerated]
	private bool <disposed>k__BackingField; //Field offset: 0x0

	public int Count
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

	public NativeList`1(int initialCapacity, MemoryLabel allocLabel, int maxQueuedFrameCount = null) { }

	public void Add(ref T data) { }

	public void Add(NativeSlice<T> src) { }

	public void AdvanceFrame() { }

	public void Clear() { }

	public void Dispose() { }

	protected void Dispose(bool disposing) { }

	private void Expand(int newLength) { }

	public int get_Count() { }

	[CompilerGenerated]
	protected bool get_disposed() { }

	public NativeArray<T> GetBuffer() { }

	[CompilerGenerated]
	private void set_disposed(bool value) { }

}

