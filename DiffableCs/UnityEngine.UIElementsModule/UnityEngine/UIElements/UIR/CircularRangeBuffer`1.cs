namespace UnityEngine.UIElements.UIR;

internal class CircularRangeBuffer`1 : T
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<GradientRemap> <>9__0_0; //Field offset: 0x8
		public static Action<GradientRemap> <>9__0_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal GradientRemap <.ctor>b__0_0() { }

		internal void <.ctor>b__0_1(GradientRemap gradientRemap) { }

	}

	private Queue<PageInfo<T>> m_PreviousPages; //Field offset: 0x0
	private NativeArray<T> m_CurrentPage; //Field offset: 0x0
	private int m_AllocHead; //Field offset: 0x0
	private int m_FreeHead; //Field offset: 0x0
	private int m_Count; //Field offset: 0x0
	private int m_Wasted; //Field offset: 0x0
	private int m_Capacity; //Field offset: 0x0
	[CompilerGenerated]
	private bool <disposed>k__BackingField; //Field offset: 0x0

	protected bool disposed
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public CircularRangeBuffer`1(int capacity) { }

	public NativeSlice<T> Allocate(int count) { }

	private NativeSlice<T> AllocateFromNewPage(int count) { }

	private void CreateNewPage(int capacity) { }

	public void Dispose() { }

	protected virtual void Dispose(bool disposing) { }

	public void Free(int count) { }

	[CompilerGenerated]
	protected bool get_disposed() { }

	[CompilerGenerated]
	private void set_disposed(bool value) { }

}

