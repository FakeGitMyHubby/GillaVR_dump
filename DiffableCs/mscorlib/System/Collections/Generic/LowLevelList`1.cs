namespace System.Collections.Generic;

[DebuggerDisplay("Count = {Count}")]
[DefaultMember("Item")]
internal class LowLevelList`1
{
	private static readonly T[] s_emptyArray; //Field offset: 0x0
	protected T[] _items; //Field offset: 0x0
	protected int _size; //Field offset: 0x0
	protected int _version; //Field offset: 0x0

	public int Capacity
	{
		 get { } //Length: 24
		 set { } //Length: 252
	}

	public int Count
	{
		 get { } //Length: 8
	}

	public T Item
	{
		 get { } //Length: 112
		 set { } //Length: 136
	}

	private static LowLevelList`1() { }

	public LowLevelList`1() { }

	public LowLevelList`1(int capacity) { }

	public void Add(T item) { }

	public void AddRange(IEnumerable<T> collection) { }

	public void Clear() { }

	public bool Contains(T item) { }

	public void CopyTo(T[] array, int arrayIndex) { }

	private void EnsureCapacity(int min) { }

	public int get_Capacity() { }

	public int get_Count() { }

	public T get_Item(int index) { }

	public int IndexOf(T item) { }

	public void Insert(int index, T item) { }

	public void InsertRange(int index, IEnumerable<T> collection) { }

	public bool Remove(T item) { }

	public int RemoveAll(Predicate<T> match) { }

	public void RemoveAt(int index) { }

	public void set_Capacity(int value) { }

	public void set_Item(int index, T value) { }

	public T[] ToArray() { }

}

