namespace UnityEngine.Rendering;

[DefaultMember("Item")]
internal struct EmbeddedArray32`1 : IEnumerable<T>
{
	private FixedList32Bytes<T> m_FixedArray; //Field offset: 0x0
	private UnsafeList<T> m_List; //Field offset: 0x0
	private int m_Length; //Field offset: 0x0
	private bool m_Created; //Field offset: 0x0
	private bool m_IsEmbedded; //Field offset: 0x0

	public T Item
	{
		 get { } //Length: 204
		 set { } //Length: 208
	}

	public int Length
	{
		 get { } //Length: 8
	}

	public EmbeddedArray32`1(NativeArray<T> array, Allocator allocator) { }

	public void Dispose() { }

	public T get_Item(int index) { }

	public int get_Length() { }

	public void set_Item(int index, T value) { }

}

