namespace UnityEngine.Rendering;

[DefaultMember("Item")]
internal struct JaggedSpan`1 : IEnumerable<T>
{
	private UnsafeList<UnsafeList<T>> m_Sections; //Field offset: 0x0
	private int m_TotalLength; //Field offset: 0x0

	public bool isCreated
	{
		 get { } //Length: 52
	}

	public bool isEmpty
	{
		 get { } //Length: 52
	}

	public NativeArray<T> Item
	{
		 get { } //Length: 136
		 set { } //Length: 188
	}

	public int sectionCount
	{
		 get { } //Length: 92
	}

	public NativeArray<UnsafeList<T>> sections
	{
		 get { } //Length: 144
	}

	public int totalLength
	{
		 get { } //Length: 8
	}

	public NativeArray<UntypedUnsafeList> untypedSections
	{
		 get { } //Length: 216
	}

	public JaggedSpan`1(int initialCapacity, Allocator allocator) { }

	public void Add(in NativeArray<T> section) { }

	public void Dispose() { }

	public JobHandle Dispose(JobHandle jobHandle) { }

	public bool get_isCreated() { }

	public bool get_isEmpty() { }

	public NativeArray<T> get_Item(int index) { }

	public int get_sectionCount() { }

	public NativeArray<UnsafeList<T>> get_sections() { }

	public int get_totalLength() { }

	public NativeArray<UntypedUnsafeList> get_untypedSections() { }

	public bool HasSameLayout(in JaggedSpan<U> other) { }

	private static NativeArray<T> SectionAsArray(in UnsafeList<T> section) { }

	private static UnsafeList<T> SectionAsUnsafeList(in NativeArray<T> section) { }

	public void set_Item(int index, NativeArray<T> value) { }

}

