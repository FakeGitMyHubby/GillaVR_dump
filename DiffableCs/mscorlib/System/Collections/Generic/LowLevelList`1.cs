namespace System.Collections.Generic;

internal class LowLevelList`1
{
	private static readonly K[] s_emptyArray; //Field offset: 0x0
	protected K[] _items; //Field offset: 0x0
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

	public K Item
	{
		 get { } //Length: 112
		 set { } //Length: 136
	}

	private static LowLevelList`1() { }

	public LowLevelList`1() { }

	public LowLevelList`1(int capacity) { }

	public void Add(K item) { }

	public void AddRange(IEnumerable<K> collection) { }

	public void Clear() { }

	public bool Contains(K item) { }

	public void CopyTo(K[] array, int arrayIndex) { }

	private void EnsureCapacity(int min) { }

	public int get_Capacity() { }

	public int get_Count() { }

	public K get_Item(int index) { }

	public int IndexOf(K item) { }

	public void Insert(int index, K item) { }

	public void InsertRange(int index, IEnumerable<K> collection) { }

	public bool Remove(K item) { }

	public int RemoveAll(Predicate<K> match) { }

	public void RemoveAt(int index) { }

	public void set_Capacity(int value) { }

	public void set_Item(int index, K value) { }

	public K[] ToArray() { }

}

