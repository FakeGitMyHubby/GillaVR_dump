namespace UnityEngine.UIElements;

internal class UIRAtlasAllocator : T
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal AreaNode <.cctor>b__9_0() { }

	}

	private class Row
	{
		[CompilerGenerated]
		private static class <>O
		{
			public static Action<IVisualElementReferenceHandler> <0>__ClearReferences; //Field offset: 0x0

		}

		private static ObjectPool<Row> s_Pool; //Field offset: 0x0
		[CompilerGenerated]
		private int <offsetX>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private int <offsetY>k__BackingField; //Field offset: 0x14
		[CompilerGenerated]
		private int <width>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		private int <height>k__BackingField; //Field offset: 0x1C
		public int Cursor; //Field offset: 0x20

		private int height
		{
			[CompilerGenerated]
			 set { } //Length: 8
		}

		public int offsetX
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 8
		}

		public int offsetY
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 8
		}

		public int width
		{
			[CompilerGenerated]
			 get { } //Length: 8
			[CompilerGenerated]
			private set { } //Length: 8
		}

		private static Row() { }

		public Row() { }

		public static Row Acquire(int offsetX, int offsetY, int width, int height) { }

		[CompilerGenerated]
		public int get_offsetX() { }

		[CompilerGenerated]
		public int get_offsetY() { }

		[CompilerGenerated]
		public int get_width() { }

		public void Release() { }

		[CompilerGenerated]
		private void set_height(int value) { }

		[CompilerGenerated]
		private void set_offsetX(int value) { }

		[CompilerGenerated]
		private void set_offsetY(int value) { }

		[CompilerGenerated]
		private void set_width(int value) { }

	}

	private static ProfilerMarker s_MarkerTryAllocate; //Field offset: 0x0
	[CompilerGenerated]
	private readonly int <maxAtlasSize>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <maxImageWidth>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly int <maxImageHeight>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private int <virtualWidth>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private int <virtualHeight>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private int <physicalWidth>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private int <physicalHeight>k__BackingField; //Field offset: 0x28
	private AreaNode m_FirstUnpartitionedArea; //Field offset: 0x30
	private Row[] m_OpenRows; //Field offset: 0x38
	private int m_1SidePadding; //Field offset: 0x40
	private int m_2SidePadding; //Field offset: 0x44
	[CompilerGenerated]
	private bool <disposed>k__BackingField; //Field offset: 0x48

	protected bool disposed
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public int maxAtlasSize
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int maxImageHeight
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int maxImageWidth
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int physicalHeight
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public int physicalWidth
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public int virtualHeight
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public int virtualWidth
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	private static UIRAtlasAllocator() { }

	public UIRAtlasAllocator(int initialAtlasSize, int maxAtlasSize, int sidePadding = null) { }

	private void BuildAreas() { }

	protected virtual void Dispose(bool disposing) { }

	public void Dispose() { }

	[CompilerGenerated]
	protected bool get_disposed() { }

	[CompilerGenerated]
	public int get_maxAtlasSize() { }

	[CompilerGenerated]
	public int get_maxImageHeight() { }

	[CompilerGenerated]
	public int get_maxImageWidth() { }

	[CompilerGenerated]
	public int get_physicalHeight() { }

	[CompilerGenerated]
	public int get_physicalWidth() { }

	[CompilerGenerated]
	public int get_virtualHeight() { }

	[CompilerGenerated]
	public int get_virtualWidth() { }

	private static int GetLog2OfNextPower(int n) { }

	[CompilerGenerated]
	private void set_disposed(bool value) { }

	[CompilerGenerated]
	private void set_physicalHeight(int value) { }

	[CompilerGenerated]
	private void set_physicalWidth(int value) { }

	[CompilerGenerated]
	private void set_virtualHeight(int value) { }

	[CompilerGenerated]
	private void set_virtualWidth(int value) { }

	public bool TryAllocate(int width, int height, out RectInt location) { }

	private bool TryPartitionArea(AreaNode areaNode, int rowIndex, int rowHeight, int minWidth) { }

}

