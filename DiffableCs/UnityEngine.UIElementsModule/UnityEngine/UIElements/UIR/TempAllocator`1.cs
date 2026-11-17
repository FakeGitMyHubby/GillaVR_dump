namespace UnityEngine.UIElements.UIR;

internal class TempAllocator`1 : TValue
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal Color <.cctor>b__2_0(Color c) { }

	}

	private static readonly MemoryLabel k_MemoryLabel; //Field offset: 0x0
	private readonly int m_ExcessMinCapacity; //Field offset: 0x0
	private readonly int m_ExcessMaxCapacity; //Field offset: 0x0
	private Page<T> m_Pool; //Field offset: 0x0
	private List<Page<T>> m_Excess; //Field offset: 0x0
	private int m_NextExcessSize; //Field offset: 0x0
	[CompilerGenerated]
	private bool <disposed>k__BackingField; //Field offset: 0x0

	protected bool disposed
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	private static TempAllocator`1() { }

	public TempAllocator`1(int poolCapacity, int excessMinCapacity, int excessMaxCapacity) { }

	public NativeSlice<T> Alloc(int count) { }

	public void Dispose() { }

	protected void Dispose(bool disposing) { }

	private NativeSlice<T> DoAlloc(int count) { }

	[CompilerGenerated]
	protected bool get_disposed() { }

	private void ReleaseExcess() { }

	public void Reset() { }

	[CompilerGenerated]
	private void set_disposed(bool value) { }

}

