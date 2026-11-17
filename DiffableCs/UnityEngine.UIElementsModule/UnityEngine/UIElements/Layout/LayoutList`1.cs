namespace UnityEngine.UIElements.Layout;

[DefaultMember("Item")]
internal struct LayoutList`1 : T
{
	[Flags]
	internal enum FlexStatus : int
	{
		IsDirty = null,
		HasNewLayout = null,
		DependsOnParentSize = null,
		UsesMeasure = null,
		UsesBaseline = null,
		Fixed = null,
		MinViolation = null,
		MaxViolation = null,
	}

	private static readonly MemoryLabel s_Label; //Field offset: 0x0
	private Data<T>* m_Data; //Field offset: 0x0

	public int Count
	{
		 get { } //Length: 24
	}

	public bool IsCreated
	{
		 get { } //Length: 16
	}

	public T Item
	{
		 get { } //Length: 100
	}

	private static LayoutList`1() { }

	public LayoutList`1(int initialCapacity) { }

	public void Dispose() { }

	private void EnsureCapacity(int capacity) { }

	public int get_Count() { }

	public bool get_IsCreated() { }

	public T get_Item(int index) { }

	private void IncreaseCapacity() { }

	public void Insert(int index, T value) { }

	public void RemoveAt(int index) { }

	private static void* ResizeArray(void* fromPtr, long fromCount, long toCount, long size, int align) { }

	private void ResizeCapacity(int capacity) { }

}

