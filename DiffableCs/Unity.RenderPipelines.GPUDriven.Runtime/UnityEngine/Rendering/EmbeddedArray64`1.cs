namespace UnityEngine.Rendering;

[DefaultMember("Item")]
internal struct EmbeddedArray64`1 : T
{
	private FixedList64Bytes<T> m_FixedArray; //Field offset: 0x0
	private UnsafeList<T> m_List; //Field offset: 0x0
	private int m_Length; //Field offset: 0x0
	private bool m_Created; //Field offset: 0x0
	private bool m_IsEmbedded; //Field offset: 0x0

	public T Item
	{
		 get { } //Length: 208
		 set { } //Length: 224
	}

	public int Length
	{
		 get { } //Length: 8
	}

	public EmbeddedArray64`1(NativeArray<T> array, Allocator allocator) { }

	public void Dispose() { }

	public T get_Item(int index) { }

	public int get_Length() { }

	public void set_Item(int index, T value) { }

}

