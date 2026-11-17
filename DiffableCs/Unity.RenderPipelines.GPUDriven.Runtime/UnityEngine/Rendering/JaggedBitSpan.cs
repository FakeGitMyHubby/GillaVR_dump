namespace UnityEngine.Rendering;

[DefaultMember("Item")]
internal struct JaggedBitSpan
{
	private UnsafeList<UnsafeBitArray> m_Sections; //Field offset: 0x0
	private int m_TotalLength; //Field offset: 0x18

	public bool isCreated
	{
		 get { } //Length: 68
	}

	public bool isEmpty
	{
		 get { } //Length: 16
	}

	public UnsafeBitArray Item
	{
		 get { } //Length: 104
		 set { } //Length: 128
	}

	public int sectionCount
	{
		 get { } //Length: 88
	}

	public NativeArray<UnsafeBitArray> sections
	{
		 get { } //Length: 132
	}

	public int totalLength
	{
		 get { } //Length: 8
	}

	public JaggedBitSpan(int initialCapacity, Allocator allocator) { }

	public void Add(in NativeBitArray section) { }

	public void Dispose() { }

	public JobHandle Dispose(JobHandle jobHandle) { }

	public bool get_isCreated() { }

	public bool get_isEmpty() { }

	public UnsafeBitArray get_Item(int index) { }

	public int get_sectionCount() { }

	public NativeArray<UnsafeBitArray> get_sections() { }

	public int get_totalLength() { }

	public bool HasSameLayout(in JaggedSpan<U> other) { }

	public void set_Item(int index, UnsafeBitArray value) { }

}

